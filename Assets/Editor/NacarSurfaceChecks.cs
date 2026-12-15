using System;
using UnityEditor;
using UnityEngine;

public static class NacarSurfaceChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            foreach(string surface in new[]{"brass","enamel","cloth","basalt"})
            {
                var color=Resources.Load<Texture2D>("Environments/Surfaces/"+surface+"-color");
                var normal=AssetImporter.GetAtPath("Assets/Resources/Environments/Surfaces/"+surface+"-normal.png") as TextureImporter;
                if(color==null || normal==null || normal.textureType!=TextureImporterType.NormalMap || !normal.mipmapEnabled)
                    throw new Exception("Mapas de superfície inválidos: "+surface);
            }
            string[] paths={
                "Vigilia/Materials/vigilia-agedbrass","Vigilia/Materials/vigilia-sailcloth",
                "Vigilia/Materials/vigilia-glazednacre","Vigilia/Materials/vigilia-basalt",
                "Agulhas/Materials/agulhas-brass","Agulhas/Materials/agulhas-cloth",
                "Agulhas/Materials/agulhas-crystal","Agulhas/Materials/agulhas-basalt",
                "Tormentas/Materials/tormentas-metal","Tormentas/Materials/tormentas-cloth",
                "Tormentas/Materials/tormentas-glass","Tormentas/Materials/tormentas-rock",
                "Espiral/Materials/espiral-metal","Espiral/Materials/espiral-cloth",
                "Espiral/Materials/espiral-glass","Espiral/Materials/espiral-rock"};
            foreach(string path in paths)
            {
                var material=AssetDatabase.LoadAssetAtPath<Material>("Assets/Art/Environments/"+path+".mat");
                if(material==null || material.GetTexture("_MainTex")==null || material.GetTexture("_BumpMap")==null ||
                   !material.IsKeywordEnabled("_NORMALMAP")) throw new Exception("Material sem mapas: "+path);
            }
            foreach(string arena in new[]{"VigiliaArena3D","AgulhasRoute3D","TormentasRoute3D","EspiralArena3D"})
            {
                var prefab=Resources.Load<GameObject>("Campaign/Arenas/"+arena);
                if(prefab==null) throw new Exception("Arena ausente: "+arena);
                int mapped=0;
                foreach(var renderer in prefab.GetComponentsInChildren<Renderer>(true))
                    foreach(var material in renderer.sharedMaterials)
                        if(material!=null && material.GetTexture("_BumpMap")!=null) mapped++;
                if(mapped<2) throw new Exception("Arena sem superfícies mapeadas: "+arena);
            }
            if(NacarCharacterSurfaces.Surface("Nemi skin")!=null ||
               NacarCharacterSurfaces.Surface("Nemi satchel - weathered leather")!="leather" ||
               NacarCharacterSurfaces.Surface("Bronze - aged meridian brass")!="brass")
                throw new Exception("Classificação de materiais de personagens inválida.");
            foreach(string guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Resources/Characters/Models"}))
            {
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(AssetDatabase.GUIDToAssetPath(guid));
                foreach(var renderer in prefab.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                {
                    var mesh=renderer.sharedMesh;
                    if(mesh==null || mesh.uv.Length!=mesh.vertexCount) throw new Exception("UVs ausentes: "+prefab.name);
                    var uv=mesh.uv; bool spread=false;
                    foreach(var point in uv) if((point-uv[0]).sqrMagnitude>.001f) { spread=true; break; }
                    if(!spread) throw new Exception("UVs degeneradas: "+prefab.name);
                }
            }
            var source=Resources.Load<GameObject>("Characters/Models/NemiRigged");
            var instance=UnityEngine.Object.Instantiate(source);
            try
            {
                NacarCharacterSurfaces.Apply(instance.transform);
                int mapped=0;
                foreach(var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    foreach(var material in renderer.sharedMaterials)
                        if(material!=null && material.HasProperty("_BumpMap") && material.GetTexture("_BumpMap")!=null) mapped++;
                if(mapped<3) throw new Exception("Personagem sem materiais mapeados.");
            }
            finally { UnityEngine.Object.DestroyImmediate(instance); }
            Debug.Log("NACAR_SURFACE_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
