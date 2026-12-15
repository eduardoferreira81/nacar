using System;
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Render original campaign prefabs for the atlas cards in a clean editor scene.
public static class NacarAtlasArtSetup
{
    const string Output="Assets/Resources/Campaign/Atlas";
    public static void BuildFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        GameObject cameraObject=null,lightObject=null,instance=null;
        try
        {
            EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
            Directory.CreateDirectory(Output);
            cameraObject=new GameObject("Atlas camera",typeof(Camera));
            var camera=cameraObject.GetComponent<Camera>();
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.15f,.25f,.30f);
            camera.fieldOfView=38f; camera.aspect=2f; camera.farClipPlane=150f;
            lightObject=new GameObject("Atlas sunlight",typeof(Light));
            var light=lightObject.GetComponent<Light>();
            light.type=LightType.Directional; light.intensity=1.15f;
            lightObject.transform.rotation=Quaternion.Euler(42,-28,0);
            RenderSettings.ambientMode=UnityEngine.Rendering.AmbientMode.Trilight;
            RenderSettings.ambientSkyColor=new Color(.62f,.72f,.78f);
            RenderSettings.ambientEquatorColor=new Color(.38f,.45f,.48f);
            RenderSettings.ambientGroundColor=new Color(.24f,.26f,.28f);
            target=new RenderTexture(640,320,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(640,320,TextureFormat.RGB24,false);
            camera.targetTexture=target;
            string[] keys={"vigilia","agulhas","tormentas","espiral"};
            string[] prefabs={"VigiliaArena3D","AgulhasRoute3D","TormentasRoute3D","EspiralArena3D"};
            string[] skies={"Environments/Vigilia/vigilia-sky-panorama","Environments/Skies/agulhas","Environments/Skies/tormentas","Environments/Skies/espiral"};
            for(int i=0;i<keys.Length;i++)
            {
                var prefab=Resources.Load<GameObject>("Campaign/Arenas/"+prefabs[i]);
                if(prefab==null) throw new InvalidOperationException("Arena ausente: "+prefabs[i]);
                instance=UnityEngine.Object.Instantiate(prefab);
                var sky=NacarRegionalSky.Create(Resources.Load<Texture2D>(skies[i]));
                NacarRegionalSky.Apply(camera,sky);
                camera.transform.position=i==3?new Vector3(9,7.5f,-11):new Vector3(10,9,-13);
                camera.transform.LookAt(i==3?new Vector3(0,1.6f,1):new Vector3(0,1.1f,3.5f));
                camera.Render();
                var previous=RenderTexture.active;
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,640,320),0,0); pixels.Apply();
                RenderTexture.active=previous;
                File.WriteAllBytes(Output+"/"+keys[i]+".png",pixels.EncodeToPNG());
                NacarRegionalSky.Apply(camera,null);
                if(sky!=null) UnityEngine.Object.DestroyImmediate(sky);
                UnityEngine.Object.DestroyImmediate(instance); instance=null;
            }
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach(string key in keys)
            {
                var importer=AssetImporter.GetAtPath(Output+"/"+key+".png") as TextureImporter;
                if(importer==null) throw new InvalidOperationException("Importador de imagem ausente: "+key);
                importer.npotScale=TextureImporterNPOTScale.None;
                importer.mipmapEnabled=false;
                importer.textureCompression=TextureImporterCompression.Compressed;
                importer.SaveAndReimport();
            }
            Debug.Log("NACAR_ATLAS_ART_READY"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally
        {
            if(instance!=null) UnityEngine.Object.DestroyImmediate(instance);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(lightObject!=null) UnityEngine.Object.DestroyImmediate(lightObject);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
    }
}
