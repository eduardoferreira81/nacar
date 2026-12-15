using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class NacarRemainingArenaAssetSetup
{
    public static void BuildFromCommandLine()
    {
        try
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            Build("Tormentas","nacar-tormentas-arena-v01","TormentasRoute3D");
            Build("Espiral","nacar-espiral-arena-v01","EspiralArena3D");
            AssetDatabase.SaveAssets();
            Debug.Log("NACAR_REMAINING_PREFABS_READY");
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    static void Build(string region,string stem,string prefab)
    {
        string folder="Assets/Art/Environments/"+region;
        string fbx=folder+"/"+stem+".fbx";
        var importer=AssetImporter.GetAtPath(fbx) as ModelImporter;
        if(importer==null) throw new InvalidOperationException("FBX ausente: "+fbx);
        importer.importAnimation=false; importer.importCameras=false; importer.importLights=false;
        importer.meshCompression=ModelImporterMeshCompression.Medium; importer.SaveAndReimport();
        string materialFolder=folder+"/Materials";
        if(!AssetDatabase.IsValidFolder(materialFolder)) AssetDatabase.CreateFolder(folder,"Materials");
        string[] keys={"Rock","Stone","Metal","Energy","Glass","Cloth","Paving"};
        Color[] colors={new Color(.20f,.24f,.34f),new Color(.46f,.48f,.58f),new Color(.66f,.47f,.25f),new Color(.30f,.68f,.90f),new Color(.48f,.69f,.65f),new Color(.40f,.39f,.61f),Color.white};
        if(region=="Espiral"){colors[0]=new Color(.25f,.29f,.31f); colors[1]=new Color(.67f,.63f,.53f); colors[3]=new Color(.37f,.84f,.73f);}
        var materials=keys.Select((key,i)=>{
            string path=materialFolder+"/"+region.ToLowerInvariant()+"-"+key.ToLowerInvariant()+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(m==null){m=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(m,path);}
            m.color=colors[i]; m.SetFloat("_Metallic",key=="Metal"?.72f:.12f);
            m.SetFloat("_Glossiness",key=="Energy"?.75f:.36f);
            if(key=="Paving")
                NacarPavingMaterials.Configure(m,region.ToLowerInvariant());
            if(key=="Energy"){m.EnableKeyword("_EMISSION"); m.SetColor("_EmissionColor",colors[i]*.3f);}
            if(key=="Metal") NacarSurfaceMaterials.Configure(m,"brass",.35f);
            if(key=="Cloth") NacarSurfaceMaterials.Configure(m,"cloth",.48f);
            if(key=="Glass") NacarSurfaceMaterials.Configure(m,"enamel",.18f);
            if(key=="Rock") NacarSurfaceMaterials.Configure(m,"basalt",.70f);
            EditorUtility.SetDirty(m); return m;
        }).ToArray();
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(fbx);
        if(source==null) throw new InvalidOperationException("Modelo ausente: "+fbx);
        var root=new GameObject(region+" • ambiente 3D");
        var model=(GameObject)PrefabUtility.InstantiatePrefab(source);
        model.transform.SetParent(root.transform,false); model.transform.localRotation=Quaternion.Euler(0,180,0);
        model.transform.localScale=Vector3.one*.5f;
        var renderers=root.GetComponentsInChildren<Renderer>(true);
        foreach(var renderer in renderers)
        {
            int i=Array.FindIndex(keys,key=>renderer.name.IndexOf("_"+key,StringComparison.OrdinalIgnoreCase)>=0);
            if(i<0) throw new InvalidOperationException("Material desconhecido: "+renderer.name);
            renderer.sharedMaterials=new[]{materials[i]};
        }
        if(renderers.Length<3) throw new InvalidOperationException("Geometria incompleta: "+region);
        PrefabUtility.SaveAsPrefabAsset(root,"Assets/Resources/Campaign/Arenas/"+prefab+".prefab");
        UnityEngine.Object.DestroyImmediate(root);
        Debug.Log("NACAR_ARENA_READY "+region+" renderers="+renderers.Length);
    }
}
