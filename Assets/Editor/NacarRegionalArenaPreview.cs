using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarRegionalArenaPreview
{
    public static void RenderFromCommandLine()
    {
        EditorApplication.delayCall += Render;
    }

    private static void Render()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var projectRoot=Directory.GetParent(Application.dataPath).FullName;
            var outputDirectory=Path.GetFullPath(Path.Combine(projectRoot,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(outputDirectory);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            int[] stages={1,2,3,4};
            string[] names={"vigilia","agulhas","tormentas","espiral"};
            for(int i=0;i<stages.Length;i++)
                RenderRegion(stages[i],names[i],target,pixels,outputDirectory);
            Debug.Log("Regional 3D arena previews written to "+outputDirectory);
            EditorApplication.Exit(0);
        }
        catch(Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
    }

    private static void RenderRegion(int stage,string key,RenderTexture target,Texture2D pixels,string outputDirectory)
    {
        GameObject host=null;
        GameObject cameraObject=null;
        RenderTexture oldTarget=RenderTexture.active;
        try
        {
            cameraObject=new GameObject("Regional arena preview camera");
            cameraObject.tag="MainCamera";
            var camera=cameraObject.AddComponent<Camera>();
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.04f,.08f,.12f);
            camera.fieldOfView=40f;
            camera.nearClipPlane=.1f;
            camera.farClipPlane=120f;
            camera.targetTexture=target;

            host=new GameObject("Regional arena preview host - "+key);
            var bootstrap=host.AddComponent<NacarGameBootstrap>();
            SetField(bootstrap,"gameCamera",camera);
            SetField(bootstrap,"armoryPreviewMode",true);
            SetField(bootstrap,"page",Enum.Parse(GetFieldInfo("page").FieldType,"Expedition"));
            SetField(bootstrap,"stage",stage);
            Invoke(bootstrap,"LoadGame");
            var crew=(System.Collections.Generic.List<int>)GetField(bootstrap,"crew");
            crew.Clear(); crew.AddRange(new[]{0,1,2});
            var owned=(System.Collections.Generic.List<int>)GetField(bootstrap,"owned");
            owned.Clear(); owned.AddRange(new[]{0,1,2});
            SetField(bootstrap,"campaignWave",3);
            SetField(bootstrap,"enemyHp",new[]{145,220});
            Invoke(bootstrap,"CreateWorld");

            var arenaWorld=(GameObject)GetField(bootstrap,"arenaWorld");
            var hubWorld=(GameObject)GetField(bootstrap,"hubWorld");
            arenaWorld.transform.SetParent(host.transform,true);
            hubWorld.transform.SetParent(host.transform,true);
            cameraObject.transform.SetParent(host.transform,true);
            foreach(var light in UnityEngine.Object.FindObjectsOfType<Light>())
                if(light.gameObject.name.StartsWith("Sun -")) light.transform.SetParent(host.transform,true);

            Invoke(bootstrap,"SetWorldMode",true,false);
            Invoke(bootstrap,"CreateBattleActors");
            camera.aspect=16f/9f;
            camera.targetTexture=target;
            camera.Render();
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            File.WriteAllBytes(Path.Combine(outputDirectory,"nacar-arena-"+key+"-preview.png"),pixels.EncodeToPNG());
        }
        finally
        {
            RenderTexture.active=oldTarget;
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
        }
    }

    private static object GetField(object target,string name)
    {
        return GetFieldInfo(name).GetValue(target);
    }

    private static void SetField(object target,string name,object value)
    {
        GetFieldInfo(name).SetValue(target,value);
    }

    private static FieldInfo GetFieldInfo(string name)
    {
        return typeof(NacarGameBootstrap).GetField(name,BindingFlags.Instance|BindingFlags.NonPublic);
    }

    private static void Invoke(object target,string name,params object[] arguments)
    {
        typeof(NacarGameBootstrap).GetMethod(name,BindingFlags.Instance|BindingFlags.NonPublic).Invoke(target,arguments);
    }
}
