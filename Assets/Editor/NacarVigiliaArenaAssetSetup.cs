using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class NacarVigiliaArenaAssetSetup
{
    private const string FbxPath="Assets/Art/Environments/Vigilia/nacar-vigilia-arena-v01.fbx";
    private const string PrefabPath="Assets/Resources/Campaign/Arenas/VigiliaArena3D.prefab";
    private const string MaterialFolder="Assets/Art/Environments/Vigilia/Materials";

    private sealed class Style
    {
        public string key;
        public string sourceName;
        public Color color;
        public float metallic;
        public float smoothness;
        public Color emission;
    }

    private static readonly Style[] Styles=
    {
        new Style{key="CourtyardWarm",sourceName="courtyard pearlstone warm",color=new Color(.97f,.92f,.84f),metallic=.10f,smoothness=.44f},
        new Style{key="CourtyardCool",sourceName="courtyard pearlstone cool",color=new Color(.88f,.95f,1f),metallic=.10f,smoothness=.44f},
        new Style{key="CourtyardRose",sourceName="courtyard pearlstone rose",color=new Color(1f,.91f,.90f),metallic=.10f,smoothness=.44f},
        new Style{key="Courtyard",sourceName="courtyard pearlstone",color=Color.white,metallic=.12f,smoothness=.48f},
        new Style{key="PearlStone",sourceName="limestone pearl",color=new Color(.73f,.69f,.60f),metallic=.04f,smoothness=.34f},
        new Style{key="GlazedNacre",sourceName="glazed nacre",color=new Color(.46f,.70f,.67f),metallic=.22f,smoothness=.66f},
        new Style{key="AgedBrass",sourceName="weathered meridian brass",color=new Color(.63f,.41f,.20f),metallic=.72f,smoothness=.72f},
        new Style{key="SeaGlass",sourceName="sea glass",color=new Color(.22f,.74f,.68f),metallic=.12f,smoothness=.72f,emission=new Color(.08f,.36f,.30f)},
        new Style{key="SailCloth",sourceName="wind-washed sailcloth",color=new Color(.79f,.78f,.69f),metallic=0f,smoothness=.12f},
        new Style{key="Basalt",sourceName="island basalt",color=new Color(.19f,.25f,.27f),metallic=.03f,smoothness=.08f},
        new Style{key="BasaltLight",sourceName="exposed basalt",color=new Color(.28f,.34f,.34f),metallic=.04f,smoothness=.12f},
        new Style{key="Cloudstone",sourceName="cloudstone",color=new Color(.65f,.76f,.78f),metallic=0f,smoothness=.05f},
        new Style{key="CoralVine",sourceName="saltvine",color=new Color(.34f,.52f,.39f),metallic=0f,smoothness=.08f}
    };

    public static void BuildVigiliaArenaPrefabFromCommandLine()
    {
        try
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            if(!File.Exists(FbxPath)) throw new FileNotFoundException("Fonte FBX da arena Terraços da Vigília ausente.",FbxPath);
            ConfigureModelImport();
            EnsureMaterialFolder();
            Material[] materials=Styles.Select(EnsureMaterial).ToArray();
            ConfigureSurfaceAndSky(materials);
            GameObject source=AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
            if(source==null) throw new InvalidOperationException("FBX da arena não importou um prefab de modelo.");

            GameObject root=new GameObject("Ambiente 3D • Terraços da Vigília");
            GameObject model=(GameObject)PrefabUtility.InstantiatePrefab(source);
            model.name="Geometria 3D • arena e horizonte suspenso";
            model.transform.SetParent(root.transform,false);
            model.transform.localPosition=Vector3.zero;
            // Blender's authored horizon points along +Y. FBX's Unity axis
            // conversion maps it to -Z, so turn the prefab toward the battle
            // camera, which looks from -Z into +Z.
            model.transform.localRotation=Quaternion.Euler(0f,180f,0f);
            model.transform.localScale=Vector3.one*.5f;

            int rendererCount=0;
            int materialSlots=0;
            Bounds bounds=new Bounds(Vector3.zero,Vector3.zero);
            bool hasBounds=false;
            foreach(Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
            {
                string objectName=renderer.gameObject.name;
                Material[] sourceMaterials=renderer.sharedMaterials;
                Material[] remapped=new Material[Math.Max(1,sourceMaterials.Length)];
                for(int i=0;i<remapped.Length;i++)
                {
                    string sourceName=sourceMaterials.Length>i && sourceMaterials[i]!=null?sourceMaterials[i].name:string.Empty;
                    Style style=FindStyle(objectName,sourceName);
                    if(style==null) throw new InvalidOperationException("Material Blender sem mapeamento: objeto="+objectName+", slot="+sourceName+".");
                    remapped[i]=materials.First(material=>material.name=="Vigilia • "+style.key);
                }
                renderer.sharedMaterials=remapped;
                renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.On;
                renderer.receiveShadows=true;
                rendererCount++;
                materialSlots+=remapped.Length;
                if(!hasBounds){bounds=renderer.bounds;hasBounds=true;}else bounds.Encapsulate(renderer.bounds);
            }
            if(rendererCount<7) throw new InvalidOperationException("A arena precisa manter seus grupos de malha por material; renderers encontrados: "+rendererCount+".");
            if(!hasBounds || bounds.size.x<30f || bounds.size.z<50f || bounds.size.y<9f)
                throw new InvalidOperationException("Dimensões do ambiente 3D inesperadas: "+(hasBounds?bounds.size.ToString():"sem renderers")+".");

            EnsurePrefabFolder();
            PrefabUtility.SaveAsPrefabAsset(root,PrefabPath);
            UnityEngine.Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);

            GameObject prefab=AssetDatabase.LoadAssetAtPath<GameObject>(PrefabPath);
            if(prefab==null || prefab.GetComponentsInChildren<Renderer>(true).Length<6)
                throw new InvalidOperationException("Prefab da arena não persistiu com a geometria 3D.");

            Debug.Log("VIGILIA_ARENA_PREFAB_READY renderers="+rendererCount+" materialSlots="+materialSlots+" bounds="+bounds.size+" path=Resources/Campaign/Arenas/VigiliaArena3D");
        }
        catch(Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
            return;
        }
        EditorApplication.Exit(0);
    }

    private static void ConfigureModelImport()
    {
        ModelImporter importer=AssetImporter.GetAtPath(FbxPath) as ModelImporter;
        if(importer==null) throw new InvalidOperationException("ModelImporter ausente para "+FbxPath+".");
        importer.importAnimation=false;
        importer.importCameras=false;
        importer.importLights=false;
        importer.meshCompression=ModelImporterMeshCompression.Off;
        importer.isReadable=false;
        importer.optimizeMeshPolygons=true;
        importer.optimizeMeshVertices=true;
        importer.weldVertices=true;
        importer.materialImportMode=ModelImporterMaterialImportMode.ImportStandard;
        importer.SaveAndReimport();
    }

    private static void EnsureMaterialFolder()
    {
        if(!AssetDatabase.IsValidFolder("Assets/Art/Environments/Vigilia/Materials"))
            AssetDatabase.CreateFolder("Assets/Art/Environments/Vigilia","Materials");
    }

    private static void EnsurePrefabFolder()
    {
        if(!AssetDatabase.IsValidFolder("Assets/Resources/Campaign/Arenas"))
        {
            if(!AssetDatabase.IsValidFolder("Assets/Resources/Campaign"))
                AssetDatabase.CreateFolder("Assets/Resources","Campaign");
            AssetDatabase.CreateFolder("Assets/Resources/Campaign","Arenas");
        }
    }

    private static Material EnsureMaterial(Style style)
    {
        string path=MaterialFolder+"/vigilia-"+style.key.ToLowerInvariant()+".mat";
        Material material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(material==null)
        {
            Shader shader=Shader.Find("Standard");
            if(shader==null) throw new InvalidOperationException("Shader Standard não encontrado no pipeline Built-in.");
            material=new Material(shader);
            AssetDatabase.CreateAsset(material,path);
        }
        material.name="Vigilia • "+style.key;
        material.shader=Shader.Find("Standard");
        material.color=style.color;
        material.SetFloat("_Metallic",style.metallic);
        material.SetFloat("_Glossiness",style.smoothness);
        if(style.emission.maxColorComponent>0f)
        {
            material.EnableKeyword("_EMISSION");
            material.SetColor("_EmissionColor",style.emission);
        }
        else material.DisableKeyword("_EMISSION");
        EditorUtility.SetDirty(material);
        return material;
    }

    private static void ConfigureSurfaceAndSky(Material[] materials)
    {
        void Surface(string key,string surface,float strength) => NacarSurfaceMaterials.Configure(
            materials.First(material=>material.name=="Vigilia • "+key),surface,strength);
        Surface("AgedBrass","brass",.35f);
        Surface("GlazedNacre","enamel",.32f);
        Surface("SeaGlass","enamel",.18f);
        Surface("SailCloth","cloth",.48f);
        Surface("Basalt","basalt",.70f);
        Surface("BasaltLight","basalt",.58f);
        const string folder="Assets/Resources/Environments/Vigilia/";
        Texture2D color=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"vigilia-pearlstone-color.png");
        Texture2D normal=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"vigilia-pearlstone-normal.png");
        Texture2D sky=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"vigilia-sky-panorama.png");
        if(color==null || normal==null || sky==null) throw new InvalidOperationException("Texturas dos Terraços da Vigília ausentes.");
        var importer=AssetImporter.GetAtPath(folder+"vigilia-pearlstone-normal.png") as TextureImporter;
        if(importer!=null && importer.textureType!=TextureImporterType.NormalMap)
        {
            importer.textureType=TextureImporterType.NormalMap;
            importer.SaveAndReimport();
            normal=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"vigilia-pearlstone-normal.png");
        }
        Material architecture=materials.First(material=>material.name=="Vigilia • PearlStone");
        Texture2D limestone=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"vigilia-limestone-color.png");
        Texture2D limestoneNormal=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"vigilia-limestone-normal.png");
        if(limestone==null || limestoneNormal==null) throw new InvalidOperationException("Mapas do calcário da Vigília ausentes.");
        var limestoneImporter=AssetImporter.GetAtPath(folder+"vigilia-limestone-normal.png") as TextureImporter;
        if(limestoneImporter!=null && limestoneImporter.textureType!=TextureImporterType.NormalMap)
        {
            limestoneImporter.textureType=TextureImporterType.NormalMap;
            limestoneImporter.SaveAndReimport();
            limestoneNormal=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"vigilia-limestone-normal.png");
        }
        architecture.color=Color.white;
        architecture.SetTexture("_MainTex",limestone);
        architecture.SetTexture("_BumpMap",limestoneNormal);
        architecture.SetFloat("_BumpScale",.65f);
        architecture.EnableKeyword("_NORMALMAP");
        EditorUtility.SetDirty(architecture);
        foreach(Material stone in materials.Where(material=>material.name.StartsWith("Vigilia • Courtyard",StringComparison.Ordinal)))
        {
            // Thin bevels otherwise produce bright, unstable specular pixels at battle distance.
            stone.SetFloat("_SpecularHighlights",0f);
            stone.EnableKeyword("_SPECULARHIGHLIGHTS_OFF");
            if(stone.name=="Vigilia • Courtyard") stone.color=Color.white;
            stone.SetTexture("_MainTex",color);
            stone.SetTexture("_BumpMap",normal);
            stone.SetFloat("_BumpScale",.55f);
            stone.EnableKeyword("_NORMALMAP");
            EditorUtility.SetDirty(stone);
        }
        string path=folder+"VigiliaSky.mat";
        Material skyMaterial=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(skyMaterial==null)
        {
            Shader shader=Shader.Find("Skybox/Panoramic");
            if(shader==null) throw new InvalidOperationException("Shader de céu panorâmico ausente.");
            skyMaterial=new Material(shader);
            AssetDatabase.CreateAsset(skyMaterial,path);
        }
        skyMaterial.SetTexture("_MainTex",sky);
        skyMaterial.SetFloat("_Rotation",110f);
        skyMaterial.SetFloat("_Exposure",1f);
        EditorUtility.SetDirty(skyMaterial);
    }

    private static Style FindStyle(string objectName,string sourceName)
    {
        foreach(Style style in Styles)
            if(objectName.IndexOf("_"+style.key,StringComparison.OrdinalIgnoreCase)>=0 || sourceName.IndexOf(style.sourceName,StringComparison.OrdinalIgnoreCase)>=0)
                return style;
        return null;
    }
}
