using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarCodexPreview
{
    private const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    private static void Invoke(object target,string method)
    {
        target.GetType().GetMethod(method,Flags).Invoke(target,null);
    }
    private static void Set(object target,string field,object value)
    {
        target.GetType().GetField(field,Flags).SetValue(target,value);
    }
    public static void RenderFromCommandLine()
    {
        Render();
    }
    private static void Render()
    {
        GameObject cameraObject=null,host=null,canvasObject=null;
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            cameraObject=new GameObject("Codex proof camera");
            cameraObject.tag="MainCamera";
            Camera camera=cameraObject.AddComponent<Camera>();
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.08f,.19f,.22f);
            host=new GameObject("Codex proof host");
            var bootstrap=host.AddComponent<NacarGameBootstrap>();
            Set(bootstrap,"gameCamera",camera);
            Set(bootstrap,"armoryPreviewMode",true);
            Invoke(bootstrap,"LoadGame");
            Invoke(bootstrap,"CreateWorld");
            foreach(string field in new[]{"arenaWorld","hubWorld"})
                ((GameObject)typeof(NacarGameBootstrap).GetField(field,Flags).GetValue(bootstrap)).transform.SetParent(host.transform,true);
            foreach(Light light in UnityEngine.Object.FindObjectsOfType<Light>())
                if(light.gameObject.name.StartsWith("Sun -")) light.transform.SetParent(host.transform,true);
            Invoke(bootstrap,"CreateInterface");
            canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=1f;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags);
            page.SetValue(bootstrap,Enum.Parse(page.FieldType,"Codex"));
            Invoke(bootstrap,"RenderMenuBackdrop");
            Invoke(bootstrap,"RenderCodex");
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            camera.targetTexture=target; camera.aspect=16f/9f;
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI"));
            Directory.CreateDirectory(output);
            for(int view=0;view<4;view++)
            {
                if(view==1)
                {
                    Set(bootstrap,"codexSelected",0);
                    Invoke(bootstrap,"RenderPage");
                }
                if(view==2 || view==3)
                {
                    page.SetValue(bootstrap,Enum.Parse(page.FieldType,"Crew"));
                    Set(bootstrap,"codexSelected",-1);
                    Set(bootstrap,"crewSearch",view==3?"bruma":"");
                    Set(bootstrap,"codexSort",1);
                    Invoke(bootstrap,"RenderPage");
                }
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture old=RenderTexture.active;
                RenderTexture.active=target;
                if(pixels==null) pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
                pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                pixels.Apply(); RenderTexture.active=old;
                string[] names={"nacar-codex-grid.png","nacar-codex-detail.png","nacar-crew-search.png","nacar-crew-filtered.png"};
                File.WriteAllBytes(Path.Combine(output,names[view]),pixels.EncodeToPNG());
            }
            Debug.Log("NACAR_CODEX_PREVIEWS_READY");
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1); return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
        }
        EditorApplication.Exit(0);
    }
}
