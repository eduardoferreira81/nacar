using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class NacarAgulhasArenaAssetSetup
{
    const string Folder="Assets/Art/Environments/Agulhas";
    const string Prefab="Assets/Resources/Campaign/Arenas/AgulhasRoute3D.prefab";
    static readonly string[] Keys={"Basalt","Slate","Path","Brass","Crystal","Rope","Cloth","Moss"};
    static readonly Color[] Colors={new Color(.19f,.25f,.29f),new Color(.31f,.38f,.42f),new Color(.54f,.60f,.59f),new Color(.66f,.43f,.20f),new Color(.27f,.73f,.78f),new Color(.43f,.32f,.22f),new Color(.38f,.58f,.61f),new Color(.28f,.44f,.37f)};

    public static void BuildFromCommandLine()
    {
        try
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            string fbx=Folder+"/nacar-agulhas-route-v01.fbx";
            var importer=AssetImporter.GetAtPath(fbx) as ModelImporter;
            if(importer==null) throw new InvalidOperationException("FBX das Agulhas ausente.");
            importer.importAnimation=false; importer.importCameras=false; importer.importLights=false;
            importer.meshCompression=ModelImporterMeshCompression.Medium;
            importer.SaveAndReimport();
            string materialsFolder=Folder+"/Materials";
            if(!AssetDatabase.IsValidFolder(materialsFolder)) AssetDatabase.CreateFolder(Folder,"Materials");
            var materials=Keys.Select((key,i)=>{
                string path=materialsFolder+"/agulhas-"+key.ToLowerInvariant()+".mat";
                var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(mat==null){mat=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(mat,path);}
                mat.color=Colors[i]; mat.SetFloat("_Metallic",key=="Brass"?.7f:.08f);
                mat.SetFloat("_Glossiness",key=="Crystal"?.72f:.32f);
                if(key=="Crystal"){mat.EnableKeyword("_EMISSION"); mat.SetColor("_EmissionColor",new Color(.05f,.28f,.31f));}
                if(key=="Brass") NacarSurfaceMaterials.Configure(mat,"brass",.35f);
                if(key=="Cloth") NacarSurfaceMaterials.Configure(mat,"cloth",.48f);
                if(key=="Crystal") NacarSurfaceMaterials.Configure(mat,"enamel",.18f);
                if(key=="Basalt") NacarSurfaceMaterials.Configure(mat,"basalt",.70f);
                if(key=="Path")
                {
                    NacarPavingMaterials.Configure(mat,"agulhas");
                }
                EditorUtility.SetDirty(mat); return mat;
            }).ToArray();
            var source=AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
            if(source==null) throw new InvalidOperationException("Falha ao importar a rota das Agulhas.");
            var root=new GameObject("Arquipélago das Agulhas • percurso 3D");
            var model=(GameObject)PrefabUtility.InstantiatePrefab(source);
            model.transform.SetParent(root.transform,false);
            model.transform.localRotation=Quaternion.Euler(0,180,0);
            model.transform.localScale=Vector3.one*.5f;
            var renderers=root.GetComponentsInChildren<Renderer>(true);
            foreach(var renderer in renderers)
            {
                int i=Array.FindIndex(Keys,key=>renderer.name.IndexOf("_"+key,StringComparison.OrdinalIgnoreCase)>=0);
                if(i<0) throw new InvalidOperationException("Grupo de material desconhecido: "+renderer.name);
                renderer.sharedMaterials=new[]{materials[i]};
            }
            if(renderers.Length<6) throw new InvalidOperationException("Geometria incompleta na rota das Agulhas.");
            PrefabUtility.SaveAsPrefabAsset(root,Prefab);
            UnityEngine.Object.DestroyImmediate(root);
            AssetDatabase.SaveAssets();
            Debug.Log("AGULHAS_ROUTE_PREFAB_READY renderers="+renderers.Length);
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }
}
