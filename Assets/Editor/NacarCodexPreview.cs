using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarCodexPreview
{
    public static void RenderBatchDetailFromCommandLine()
    {
        GameObject cameraObject=null,host=null,canvasObject=null;
        RenderTexture target=null; Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            cameraObject=new GameObject("Batch detail preview camera",typeof(Camera)); cameraObject.tag="MainCamera";
            var camera=cameraObject.GetComponent<Camera>();
            host=new GameObject("Batch detail preview"); var game=host.AddComponent<NacarGameBootstrap>();
            void Invoke(string method) { typeof(NacarGameBootstrap).GetMethod(method,Flags).Invoke(game,null); }
            Set(game,"gameCamera",camera); Set(game,"armoryPreviewMode",true); Invoke("LoadGame");
            Invoke("CreateWorld"); Invoke("CreateInterface"); canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=camera; canvas.planeDistance=1;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags);
            page.SetValue(game,Enum.Parse(page.FieldType,"Summon"));
            var ids=(System.Collections.Generic.List<int>)typeof(NacarGameBootstrap).GetField("revealBatchIds",Flags).GetValue(game);
            var duplicates=(System.Collections.Generic.List<bool>)typeof(NacarGameBootstrap).GetField("revealBatchDuplicates",Flags).GetValue(game);
            ids.AddRange(new[]{0,1,2,3,4,5,6,7,8,9});
            for(int i=0;i<10;i++) duplicates.Add(i%3==0);
            Set(game,"revealHeroId",0); Set(game,"revealBatchSelected",1);
            Set(game,"revealBatchAnimated",true); Set(game,"revealBatchDetail",true);
            Invoke("RenderPage"); Invoke("UpdateFooterSelection");

            target=new RenderTexture(1440,810,24); camera.targetTexture=target; camera.aspect=16f/9f;
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1440,810),0,0); pixels.Apply();
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI")); Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,"nacar-batch-detail.png"),pixels.EncodeToPNG());
            Debug.Log("NACAR_BATCH_DETAIL_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }
    public static void RenderVictoryPerformanceFromCommandLine()
    {
        GameObject cameraObject=null,host=null,canvasObject=null;
        RenderTexture target=null; Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            cameraObject=new GameObject("Victory performance preview camera",typeof(Camera)); cameraObject.tag="MainCamera";
            var camera=cameraObject.GetComponent<Camera>();
            host=new GameObject("Victory performance preview"); var game=host.AddComponent<NacarGameBootstrap>();
            void Invoke(string method) { typeof(NacarGameBootstrap).GetMethod(method,Flags).Invoke(game,null); }
            Set(game,"gameCamera",camera); Set(game,"armoryPreviewMode",true); Invoke("LoadGame");
            Invoke("CreateWorld"); Invoke("CreateInterface"); canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=camera; canvas.planeDistance=1;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags);
            page.SetValue(game,Enum.Parse(page.FieldType,"Expedition"));
            Set(game,"victoryPending",true); Set(game,"victoryRounds",6); Set(game,"victoryStars",3);
            var perf=(NacarBattlePerformance)typeof(NacarGameBootstrap).GetField("performance",Flags).GetValue(game);
            perf.Damage(0,318); perf.Heal(0,90); perf.Damage(1,450); perf.Protect(1,32); perf.Damage(2,120); perf.Protect(2,180);
            Invoke("RenderPage"); Invoke("UpdateFooterSelection");
            target=new RenderTexture(1440,810,24); camera.targetTexture=target; camera.aspect=16f/9f;
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1440,810),0,0); pixels.Apply();
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI")); Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,"nacar-victory-performance.png"),pixels.EncodeToPNG());
            Debug.Log("NACAR_VICTORY_PERFORMANCE_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }
    public static void RenderCrewShowcaseFromCommandLine()
    {
        GameObject cameraObject=null,host=null,canvasObject=null;
        RenderTexture target=null; Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            cameraObject=new GameObject("Crew showcase preview camera",typeof(Camera)); cameraObject.tag="MainCamera";
            var camera=cameraObject.GetComponent<Camera>();
            host=new GameObject("Crew showcase preview"); var game=host.AddComponent<NacarGameBootstrap>();
            void Invoke(string method) { typeof(NacarGameBootstrap).GetMethod(method,Flags).Invoke(game,null); }
            Set(game,"gameCamera",camera); Set(game,"armoryPreviewMode",true); Invoke("LoadGame");
            Invoke("CreateWorld"); Invoke("CreateInterface"); canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=camera; canvas.planeDistance=1;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags);
            page.SetValue(game,Enum.Parse(page.FieldType,"Crew"));
            Invoke("RenderPage"); Invoke("UpdateFooterSelection");
            var studio=typeof(NacarGameBootstrap).GetField("showcaseCamera",Flags).GetValue(game) as Camera;
            if(studio==null || studio.targetTexture==null || studio.cullingMask!=(1<<31))
                throw new InvalidOperationException("A coleção precisa de uma câmera isolada para o modelo 3D.");
            var orbit=studio.GetComponent<NacarShowcaseOrbit>();
            Vector3 initial=studio.transform.position;
            orbit.Rotate(new Vector2(80,20));
            if(Vector3.Distance(initial,studio.transform.position)<.1f)
                throw new InvalidOperationException("O arraste precisa girar a câmera da coleção.");
            orbit.Rotate(new Vector2(-80,-20)); studio.Render();
            target=new RenderTexture(1440,810,24); camera.targetTexture=target; camera.aspect=16f/9f;
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1440,810),0,0); pixels.Apply();
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI")); Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,"nacar-crew-showcase.png"),pixels.EncodeToPNG());
            var tabField=typeof(NacarGameBootstrap).GetField("crewDetailTab",Flags);
            for(int tab=1;tab<=2;tab++)
            {
                tabField.SetValue(game,tab); Invoke("RenderPage");
                Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,1440,810),0,0); pixels.Apply();
                File.WriteAllBytes(Path.Combine(output,"nacar-crew-tab-"+tab+".png"),pixels.EncodeToPNG());
            }
            Debug.Log("NACAR_CREW_SHOWCASE_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }
    public static void RenderHarborFromCommandLine()
    {
        GameObject cameraObject=null,host=null,canvasObject=null;
        RenderTexture target=null; Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            cameraObject=new GameObject("Harbor preview camera",typeof(Camera)); cameraObject.tag="MainCamera";
            var camera=cameraObject.GetComponent<Camera>();
            host=new GameObject("Harbor preview"); var game=host.AddComponent<NacarGameBootstrap>();
            void Invoke(string method) { typeof(NacarGameBootstrap).GetMethod(method,Flags).Invoke(game,null); }
            Set(game,"gameCamera",camera); Set(game,"armoryPreviewMode",true); Invoke("LoadGame");
            Invoke("CreateWorld"); Invoke("CreateInterface"); canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=camera; canvas.planeDistance=1;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags);
            page.SetValue(game,Enum.Parse(page.FieldType,"Bastion"));
            Invoke("RenderPage");
            target=new RenderTexture(1440,810,24); camera.targetTexture=target; camera.aspect=16f/9f;
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1440,810),0,0); pixels.Apply();
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI")); Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,"nacar-harbor-navigation.png"),pixels.EncodeToPNG());
            Debug.Log("NACAR_HARBOR_NAVIGATION_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }
    public static void RenderCampaignStoryFromCommandLine()
    {
        GameObject cameraObject=null,host=null,canvasObject=null;
        RenderTexture target=null; Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            cameraObject=new GameObject("Atlas preview camera",typeof(Camera)); cameraObject.tag="MainCamera";
            var camera=cameraObject.GetComponent<Camera>();
            host=new GameObject("Atlas preview"); var game=host.AddComponent<NacarGameBootstrap>();
            void Invoke(string method) { typeof(NacarGameBootstrap).GetMethod(method,Flags).Invoke(game,null); }
            Set(game,"gameCamera",camera); Set(game,"armoryPreviewMode",true); Invoke("LoadGame");
            Invoke("CreateWorld"); Invoke("CreateInterface"); canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=camera; canvas.planeDistance=1;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags);
            page.SetValue(game,Enum.Parse(page.FieldType,"Campaign"));
            Set(game,"highestUnlockedStage",8); Set(game,"previewDifficulty",0); Set(game,"previewRoute",8); Set(game,"campaignStoryOpen",true);
            Invoke("RenderPage");
            target=new RenderTexture(1440,810,24); camera.targetTexture=target; camera.aspect=16f/9f;
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1440,810),0,0); pixels.Apply();
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI")); Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,"nacar-campaign-story.png"),pixels.EncodeToPNG());
            Debug.Log("NACAR_CAMPAIGN_STORY_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }
    public static void RenderArmoryFiltersFromCommandLine()
    {
        GameObject cam=null,host=null,canvasObject=null;
        RenderTexture target=null; Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            cam=new GameObject("Armory camera",typeof(Camera)); cam.tag="MainCamera";
            var camera=cam.GetComponent<Camera>(); host=new GameObject("Armory preview");
            var game=host.AddComponent<NacarGameBootstrap>();
            void Invoke(string method) { typeof(NacarGameBootstrap).GetMethod(method,Flags).Invoke(game,null); }
            Set(game,"gameCamera",camera); Set(game,"armoryPreviewMode",true); Invoke("LoadGame");
            var relics=typeof(NacarGameBootstrap).GetField("relics",Flags).GetValue(game) as System.Collections.IList;
            var type=typeof(NacarGameBootstrap).GetNestedType("Relic",BindingFlags.NonPublic);
            relics.Clear();
            for(int i=0;i<12;i++)
            {
                object r=Activator.CreateInstance(type);
                void Field(string name,object value) { type.GetField(name).SetValue(r,value); }
                Field("id",i); Field("name","Relíquia da corrente "+(i+1)); Field("rarity",i%2==0?"Maré":"Aurora");
                Field("slot",i%2==0?"Lente":"Selo"); Field("equippedHero",-1); Field("attack",8); Field("detail","ATQ +8");
                relics.Add(r);
            }
            Invoke("CreateWorld"); Invoke("CreateInterface"); canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=1;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags); page.SetValue(game,Enum.Parse(page.FieldType,"Armory"));
            Set(game,"relicFilter",1); Set(game,"relicOrder",1); Invoke("RenderPage");
            target=new RenderTexture(1440,810,24); camera.targetTexture=target; camera.aspect=16f/9f;
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false); Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1440,810),0,0); pixels.Apply();
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI")); Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,"nacar-armory-filters.png"),pixels.EncodeToPNG());
            Debug.Log("NACAR_ARMORY_FILTERS_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cam!=null) UnityEngine.Object.DestroyImmediate(cam);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }
    public static void RenderTrainingFromCommandLine()
    {
        GameObject cameraObject=null,host=null,canvasObject=null;
        RenderTexture target=null; Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            cameraObject=new GameObject("Training preview camera",typeof(Camera)); cameraObject.tag="MainCamera";
            var camera=cameraObject.GetComponent<Camera>();
            host=new GameObject("Training preview"); var game=host.AddComponent<NacarGameBootstrap>();
            void Invoke(string method) { typeof(NacarGameBootstrap).GetMethod(method,Flags).Invoke(game,null); }
            Set(game,"gameCamera",camera); Set(game,"armoryPreviewMode",true); Invoke("LoadGame");
            Invoke("CreateWorld"); Invoke("CreateInterface"); canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=camera; canvas.planeDistance=1;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags);
            page.SetValue(game,Enum.Parse(page.FieldType,"Crew"));
            Set(game,"selectedHero",0); Set(game,"pendingTraining",0); Set(game,"trainingCount",2); Set(game,"shells",500);
            Invoke("RenderPage");
            target=new RenderTexture(1440,810,24); camera.targetTexture=target; camera.aspect=16f/9f;
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1440,810),0,0); pixels.Apply();
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI")); Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,"nacar-training.png"),pixels.EncodeToPNG());
            Debug.Log("NACAR_TRAINING_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }
    public static void RenderFormationComparisonFromCommandLine()
    {
        GameObject cameraObject=null,host=null,canvasObject=null;
        RenderTexture target=null; Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            cameraObject=new GameObject("Formation preview camera",typeof(Camera));
            cameraObject.tag="MainCamera";
            var camera=cameraObject.GetComponent<Camera>();
            host=new GameObject("Formation preview");
            var game=host.AddComponent<NacarGameBootstrap>();
            void Invoke(string method) { typeof(NacarGameBootstrap).GetMethod(method,Flags).Invoke(game,null); }
            Set(game,"gameCamera",camera); Set(game,"armoryPreviewMode",true); Invoke("LoadGame");
            var owned=(System.Collections.Generic.List<int>)typeof(NacarGameBootstrap).GetField("owned",Flags).GetValue(game);
            if(!owned.Contains(3)) owned.Add(3);
            var crew=(System.Collections.Generic.List<int>)typeof(NacarGameBootstrap).GetField("crew",Flags).GetValue(game);
            crew.Clear(); crew.AddRange(new[]{0,1,2});
            Invoke("CreateWorld"); Invoke("CreateInterface");
            canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera;
            canvas.worldCamera=camera; canvas.planeDistance=1;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags);
            page.SetValue(game,Enum.Parse(page.FieldType,"Crew"));
            Set(game,"selectedHero",3); Set(game,"comparisonCandidate",3); Set(game,"comparisonSlot",1);
            Invoke("RenderPage");
            target=new RenderTexture(1440,810,24); camera.targetTexture=target; camera.aspect=16f/9f;
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            Canvas.ForceUpdateCanvases(); camera.Render(); RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1440,810),0,0); pixels.Apply();
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI"));
            Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,"nacar-formation-comparison.png"),pixels.EncodeToPNG());
            Debug.Log("NACAR_FORMATION_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }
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
            for(int view=0;view<5;view++)
            {
                if(view==1)
                {
                    Set(bootstrap,"codexSelected",0);
                    Invoke(bootstrap,"RenderPage");
                    var studio=typeof(NacarGameBootstrap).GetField("showcaseCamera",Flags).GetValue(bootstrap) as Camera;
                    if(studio==null || studio.targetTexture==null)
                        throw new InvalidOperationException("O códice precisa exibir a Nemi em 3D.");
                    studio.Render();
                }
                if(view==2 || view==3)
                {
                    page.SetValue(bootstrap,Enum.Parse(page.FieldType,"Crew"));
                    Set(bootstrap,"codexSelected",-1);
                    Set(bootstrap,"crewSearch",view==3?"bruma":"");
                    Set(bootstrap,"codexSort",1);
                    Invoke(bootstrap,"RenderPage");
                }
                if(view==4)
                {
                    page.SetValue(bootstrap,Enum.Parse(page.FieldType,"Codex"));
                    Set(bootstrap,"codexSelected",3);
                    Set(bootstrap,"fragmentTarget",3);
                    var counts=(System.Collections.Generic.Dictionary<int,int>)typeof(NacarGameBootstrap).GetField("fragmentCounts",Flags).GetValue(bootstrap);
                    counts[3]=7;
                    Invoke(bootstrap,"RenderPage");
                    var studio=typeof(NacarGameBootstrap).GetField("showcaseCamera",Flags).GetValue(bootstrap) as Camera;
                    if(studio==null || studio.targetTexture==null)
                        throw new InvalidOperationException("O códice precisa exibir o modelo ainda não recrutado.");
                    studio.Render();
                }
                Canvas.ForceUpdateCanvases();
                camera.Render();
                RenderTexture old=RenderTexture.active;
                RenderTexture.active=target;
                if(pixels==null) pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
                pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                pixels.Apply(); RenderTexture.active=old;
                string[] names={"nacar-codex-grid.png","nacar-codex-detail.png","nacar-crew-search.png","nacar-crew-filtered.png","nacar-fragment-tracking.png"};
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
