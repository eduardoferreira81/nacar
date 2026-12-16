using System;
using System.IO;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarRegionalArenaPreview
{
    public static void RenderReferenceFormationFromCommandLine()
    {
        var target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
        var pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
        try
        {
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","Travel"));
            Directory.CreateDirectory(output);
            RenderRegion(1,"vigilia-reference-formation",new[]{0,1,2},target,pixels,output,0,1,true);
            Debug.Log("NACAR_REFERENCE_FORMATION_RENDERED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally { UnityEngine.Object.DestroyImmediate(pixels); target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        EditorApplication.Exit(0);
    }
    public static void RenderBattleCameraFromCommandLine()
    {
        var target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
        var pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
        try
        {
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            RenderRegion(1,"battle-camera-current",new[]{14,0,1},target,pixels,output,0,1);
            Debug.Log("NACAR_BATTLE_CAMERA_RENDERED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally { UnityEngine.Object.DestroyImmediate(pixels); target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        EditorApplication.Exit(0);
    }
    public static void RenderOrunDetailFromCommandLine()
    {
        var target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
        var pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
        try
        {
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","Travel"));
            Directory.CreateDirectory(output);
            RenderRegion(1,"orun-dorsal",new[]{1,0,15},target,pixels,output,0,2);
            Debug.Log("NACAR_ORUN_DETAIL_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally { UnityEngine.Object.DestroyImmediate(pixels); target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        EditorApplication.Exit(0);
    }

    public static void RenderTravelProofFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","Travel"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            string[] names={"vigilia","agulhas","tormentas","espiral"};
            for(int region=0;region<names.Length;region++)
                for(int wave=1;wave<=3;wave++)
                    RenderRegion(1+region*7,names[region]+"-wave-"+wave,new[]{14,0,1},target,pixels,output,0,wave);
            Debug.Log("NACAR_TRAVEL_PROOFS_READY "+output);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }

    public static void RenderHorizonFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var project=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(project,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            string[] regions={"vigilia","agulhas","tormentas","espiral"};
            for(int i=0;i<regions.Length;i++)
                RenderRegion(1+i*7,regions[i]+"-horizon",new[]{14,0,1},target,pixels,output,0,1);
            Debug.Log("NACAR_HORIZON_PREVIEWS_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }
    public static void RenderHubCrewFromCommandLine()
    {
        GameObject host=null;
        RenderTexture target=null;
        Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            host=new GameObject("Bastion crew preview");
            var cameraObject=new GameObject("Preview camera",typeof(Camera));
            cameraObject.transform.SetParent(host.transform,false);
            var camera=cameraObject.GetComponent<Camera>();
            target=new RenderTexture(1440,810,24);
            pixels=new Texture2D(1440,810,TextureFormat.RGB24,false);
            camera.targetTexture=target;
            var bootstrap=host.AddComponent<NacarGameBootstrap>();
            SetField(bootstrap,"gameCamera",camera);
            SetField(bootstrap,"armoryPreviewMode",true);
            Invoke(bootstrap,"LoadGame");
            var crew=(System.Collections.Generic.List<int>)GetField(bootstrap,"crew");
            crew.Clear(); crew.AddRange(new[]{14,15,16});
            Invoke(bootstrap,"CreateWorld");
            var hub=(GameObject)GetField(bootstrap,"hubWorld");
            var arena=(GameObject)GetField(bootstrap,"arenaWorld");
            hub.transform.SetParent(host.transform,true);
            arena.transform.SetParent(host.transform,true);
            foreach(var light in UnityEngine.Object.FindObjectsOfType<Light>())
                if(light.gameObject.name.StartsWith("Sun -")) light.transform.SetParent(host.transform,true);
            Invoke(bootstrap,"SetWorldMode",false,true);
            var root=(Transform)GetField(bootstrap,"hubCrewRoot");
            var models=root.GetComponentsInChildren<Animator>(true);
            if(models.Length!=3 || models.Any(a=>a.runtimeAnimatorController==null))
                throw new InvalidOperationException("O Bastião precisa exibir três navegantes rigados.");
            camera.transform.position=new Vector3(5f,4.4f,-8.5f);
            camera.transform.LookAt(new Vector3(0f,1.25f,-.15f));
            camera.fieldOfView=38f;
            camera.Render();
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,1440,810),0,0);
            pixels.Apply();
            string project=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(project,"..","..","work","ArtProof","Characters"));
            Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,"nacar-bastion-crew-3d.png"),pixels.EncodeToPNG());
            Debug.Log("NACAR_HUB_CREW_3D_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }

    public static void RenderIonMantaFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            RenderRegion(15,"ion-manta-3d",new[]{0,1,2},target,pixels,output,0,3);
            Debug.Log("NACAR_MANTA_PROOF_READY");
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1); return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }
    public static void RenderSupportFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            RenderRegion(1,"support-effects",new[]{8,5,0},target,pixels,output,0,1);
            Debug.Log("NACAR_SUPPORT_PROOF_READY");
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1); return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }

    public static void RenderAmaruFromCommandLine()
    {
        RenderCharacterProof(9,"amaru-3d");
    }

    public static void RenderVaelariqFromCommandLine()
    {
        RenderCharacterProof(13,"vaelariq-3d");
    }

    public static void RenderSovelFromCommandLine()
    {
        RenderCharacterProof(12,"sovel-3d");
    }

    public static void RenderIaraFromCommandLine()
    {
        RenderCharacterProof(11,"iara-3d");
    }

    public static void RenderRuunFromCommandLine()
    {
        RenderCharacterProof(10,"ruun-3d");
    }

    public static void RenderYoriFromCommandLine()
    {
        RenderCharacterProof(8,"yori-3d");
    }

    public static void RenderMaelaFromCommandLine()
    {
        RenderCharacterProof(7,"maela-3d");
    }

    public static void RenderSaeluFromCommandLine()
    {
        RenderCharacterProof(6,"saelu-3d");
    }

    private static void RenderCharacterProof(int hero,string key)
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            RenderRegion(1,key,new[]{hero,0,1},target,pixels,output,0,1);
            Debug.Log("NACAR_CHARACTER_PROOF_READY "+key);
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1); return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }

    public static void RenderKallunFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            RenderRegion(1,"kallun-3d",new[]{5,0,1},target,pixels,output,0,1);
            Debug.Log("NACAR_KALLUN_PREVIEW_READY");
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1); return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }

    public static void RenderVeyraEloaFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            RenderRegion(1,"veyra-eloa-3d",new[]{4,3,0},target,pixels,output,0,1);
            Debug.Log("NACAR_VEYRA_ELOA_PREVIEW_READY");
        }
        catch(Exception exception){Debug.LogException(exception);EditorApplication.Exit(1);return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }
    public static void RenderWaveProfilesFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            for(int region=0;region<4;region++)
                for(int wave=1;wave<=3;wave++)
                    RenderRegion(1+region*7,"wave-profile-"+region+"-"+wave,new[]{0,1,2},target,pixels,output,0,wave);
            Debug.Log("NACAR_WAVE_PROFILES_PREVIEW_READY");
        }
        catch(Exception exception){Debug.LogException(exception);EditorApplication.Exit(1);return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }
    public static void RenderFromCommandLine()
    {
        Render(true);
    }

    public static void RenderOrunAndLioraFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            RenderRegion(1,"orun-and-liora-rigged",new[]{1,15,0},target,pixels,output);
            Debug.Log("NACAR_ORUN_LIORA_PREVIEW_READY");
        }
        catch(Exception exception){Debug.LogException(exception);EditorApplication.Exit(1);return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }

    public static void RenderStarterCrewFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            RenderRegion(1,"starter-crew-3d",new[]{0,1,2},target,pixels,output,0,1);
            Debug.Log("NACAR_STARTER_CREW_PREVIEW_READY");
        }
        catch(Exception exception){Debug.LogException(exception);EditorApplication.Exit(1);return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }

    public static void RenderForPipeline()
    {
        Render(false);
    }

    public static void RenderVigiliaBattleFromCommandLine()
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
            for(int wave=1;wave<=3;wave++)
                RenderRegion(1,"vigilia-wave-"+wave,new[]{14,0,1},target,pixels,outputDirectory,0,wave);
            Debug.Log("VIGILIA_BATTLE_PREVIEWS_WRITTEN");
        }
        catch(Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
            return;
        }
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }

    public static void RenderAgulhasBattleFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            for(int wave=1;wave<=3;wave++)
                RenderRegion(8,"agulhas-wave-"+wave,new[]{14,0,1},target,pixels,output,0,wave);
            Debug.Log("AGULHAS_BATTLE_PREVIEWS_WRITTEN");
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1); return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }

    public static void RenderRemainingBattleFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            var root=Directory.GetParent(Application.dataPath).FullName;
            var output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(output);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            for(int stage=3;stage<=4;stage++)
                for(int wave=1;wave<=3;wave++)
                    RenderRegion(1+(stage-1)*7,(stage==3?"tormentas":"espiral")+"-wave-"+wave,new[]{14,0,1},target,pixels,output,0,wave);
            Debug.Log("NACAR_REMAINING_BATTLE_PREVIEWS_WRITTEN");
        }
        catch(Exception e){Debug.LogException(e); EditorApplication.Exit(1); return;}
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
        EditorApplication.Exit(0);
    }

    public static void RenderVigiliaOnlyFromCommandLine()
    {
        RenderTexture target=null;
        Texture2D pixels=null;
        GameObject root=null, cameraObject=null, lightObject=null;
        try
        {
            var projectRoot=Directory.GetParent(Application.dataPath).FullName;
            var outputDirectory=Path.GetFullPath(Path.Combine(projectRoot,"..","..","work","ArtProof","RegionalArenas"));
            Directory.CreateDirectory(outputDirectory);
            GameObject prefab=Resources.Load<GameObject>("Campaign/Arenas/VigiliaArena3D");
            if(prefab==null) throw new InvalidOperationException("Prefab 3D dos Terraços da Vigília não foi carregado.");
            root=UnityEngine.Object.Instantiate(prefab);
            cameraObject=new GameObject("Vigilia isolated proof camera");
            var camera=cameraObject.AddComponent<Camera>();
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.backgroundColor=new Color(.10f,.17f,.21f);
            camera.fieldOfView=36f;
            camera.nearClipPlane=.1f;
            camera.farClipPlane=120f;
            camera.aspect=16f/9f;
            camera.transform.position=new Vector3(2.2f,7.1f,-12.6f);
            camera.transform.LookAt(new Vector3(0f,1.35f,1.15f));
            lightObject=new GameObject("Vigilia isolated proof sun");
            var sun=lightObject.AddComponent<Light>();
            sun.type=LightType.Directional;
            sun.intensity=1.1f;
            lightObject.transform.rotation=Quaternion.Euler(42f,-28f,0f);
            target=new RenderTexture(1440,810,24,RenderTextureFormat.ARGB32);
            pixels=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
            camera.targetTexture=target;
            camera.Render();
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            File.WriteAllBytes(Path.Combine(outputDirectory,"nacar-vigilia-arena-isolated-preview.png"),pixels.EncodeToPNG());
            foreach(Renderer renderer in root.GetComponentsInChildren<Renderer>(true))
                Debug.Log("VIGILIA_RENDERER "+renderer.name+" bounds="+renderer.bounds+" materials="+renderer.sharedMaterials.Length);
            Debug.Log("VIGILIA_ISOLATED_PREVIEW_WRITTEN");
        }
        catch(Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
            return;
        }
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
            if(root!=null) UnityEngine.Object.DestroyImmediate(root);
            if(cameraObject!=null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if(lightObject!=null) UnityEngine.Object.DestroyImmediate(lightObject);
        }
        EditorApplication.Exit(0);
    }

    private static void Render(bool exitAfterRender)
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
                RenderRegion(stages[i],names[i],new[]{0,1,2},target,pixels,outputDirectory);
            RenderRegion(1,"eshira-rigged",new[]{14,0,1},target,pixels,outputDirectory);
            RenderRegion(1,"nemi-rigged",new[]{0,14,1},target,pixels,outputDirectory);
            RenderRegion(1,"enemy-3d",new[]{0,14,1},target,pixels,outputDirectory);
            RenderRegion(1,"camera-raid-candidate",new[]{14,0,1},target,pixels,outputDirectory,1);
            RenderRegion(1,"camera-raid-diagonal",new[]{14,0,1},target,pixels,outputDirectory,2);
            RenderRegion(1,"camera-raid-closer",new[]{14,0,1},target,pixels,outputDirectory,3);
            RenderRegion(1,"camera-raid-opposite-diagonal",new[]{14,0,1},target,pixels,outputDirectory,4);
            RenderRegion(1,"camera-raid-balanced",new[]{14,0,1},target,pixels,outputDirectory,5);
            RenderRegion(1,"camera-raid-low",new[]{14,0,1},target,pixels,outputDirectory,6);
            RenderRegion(1,"camera-raid-left",new[]{14,0,1},target,pixels,outputDirectory,7);
            RenderRegion(1,"camera-raid-raised-target",new[]{14,0,1},target,pixels,outputDirectory,8);
            if(exitAfterRender)
            {
                RenderRegion(1,"vigilia-wave-1",new[]{14,0,1},target,pixels,outputDirectory,0,1);
                RenderRegion(1,"vigilia-wave-2",new[]{14,0,1},target,pixels,outputDirectory,0,2);
                RenderRegion(1,"vigilia-wave-3",new[]{14,0,1},target,pixels,outputDirectory,0,3);
            }
            Debug.Log("Regional 3D arena previews written to "+outputDirectory);
            if(exitAfterRender) EditorApplication.Exit(0);
        }
        catch(Exception exception)
        {
            Debug.LogException(exception);
            if(exitAfterRender) EditorApplication.Exit(1);
            else throw;
        }
        finally
        {
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) target.Release();
        }
    }

    private static void RenderRegion(int stage,string key,int[] heroIds,RenderTexture target,Texture2D pixels,string outputDirectory,int cameraVariant=0,int wave=3,bool referenceFormation=false)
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
            SetField(bootstrap,"useReferenceActorsForVisualReview",referenceFormation);
            SetField(bootstrap,"gameCamera",camera);
            SetField(bootstrap,"armoryPreviewMode",true);
            SetField(bootstrap,"page",Enum.Parse(GetFieldInfo("page").FieldType,"Expedition"));
            SetField(bootstrap,"stage",stage);
            Invoke(bootstrap,"LoadGame");
            SetField(bootstrap,"stage",stage);
            var crew=(System.Collections.Generic.List<int>)GetField(bootstrap,"crew");
            crew.Clear(); crew.AddRange(heroIds);
            var owned=(System.Collections.Generic.List<int>)GetField(bootstrap,"owned");
            owned.Clear(); owned.AddRange(new[]{0,1,2});
            SetField(bootstrap,"campaignWave",wave);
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
            float pathOffset=(float)typeof(NacarGameBootstrap)
                .GetMethod("CampaignPathOffset",BindingFlags.Instance|BindingFlags.NonPublic)
                .Invoke(bootstrap,null);
            if(cameraVariant==1)
            {
                camera.fieldOfView=35f;
                camera.transform.position=new Vector3(2.5f,8.8f,-18f+pathOffset);
                camera.transform.LookAt(new Vector3(0f,.7f,1.15f+pathOffset));
            }
            else if(cameraVariant==2)
            {
                camera.fieldOfView=34f;
                camera.transform.position=new Vector3(-10f,10f,-17.5f+pathOffset);
                camera.transform.LookAt(new Vector3(0f,.7f,1.15f+pathOffset));
            }
            else if(cameraVariant==3)
            {
                camera.fieldOfView=28f;
                camera.transform.position=new Vector3(-9f,11f,-15.5f+pathOffset);
                camera.transform.LookAt(new Vector3(0f,.7f,1.15f+pathOffset));
            }
            else if(cameraVariant==4)
            {
                camera.fieldOfView=28f;
                camera.transform.position=new Vector3(6.75f,6.5f,-11.34f+pathOffset);
                camera.transform.LookAt(new Vector3(0f,.7f,1.15f+pathOffset));
            }
            else if(cameraVariant==5)
            {
                camera.fieldOfView=36f;
                camera.transform.position=new Vector3(2.2f,7.1f,-12.6f+pathOffset);
                camera.transform.LookAt(new Vector3(0f,.7f,1.15f+pathOffset));
            }
            else if(cameraVariant==6)
            {
                camera.fieldOfView=38f;
                camera.transform.position=new Vector3(1.2f,6.0f,-11.0f+pathOffset);
                camera.transform.LookAt(new Vector3(0f,.7f,1.15f+pathOffset));
            }
            else if(cameraVariant==7)
            {
                camera.fieldOfView=36f;
                camera.transform.position=new Vector3(-2.2f,7.1f,-12.6f+pathOffset);
                camera.transform.LookAt(new Vector3(0f,.7f,1.15f+pathOffset));
            }
            else if(cameraVariant==8)
            {
                camera.fieldOfView=36f;
                camera.transform.position=new Vector3(2.2f,7.1f,-12.6f+pathOffset);
                camera.transform.LookAt(new Vector3(0f,1.35f,1.15f+pathOffset));
            }
            camera.aspect=16f/9f;
            camera.targetTexture=target;
            if(key=="support-effects")
            {
                var ward=(System.Collections.Generic.Dictionary<int,int>)GetField(bootstrap,"wardPoints");
                ward[5]=30;
                Invoke(bootstrap,"SyncWardVisual",5);
                var actors=(System.Collections.IList)GetField(bootstrap,"actors");
                object actor=actors[0];
                var root=(Transform)actor.GetType().GetField("root").GetValue(actor);
                var spiral=(GameObject)typeof(NacarGameBootstrap).GetMethod("SpawnHealingSpiral",BindingFlags.Instance|BindingFlags.NonPublic)
                    .Invoke(bootstrap,new object[]{root.position+Vector3.up*.95f,false});
                spiral.transform.SetParent(host.transform,true);
                var motes=spiral.GetComponentsInChildren<Transform>().Where(t=>t.name=="Healing pearl").ToArray();
                typeof(NacarGameBootstrap).GetMethod("ApplyHealingSpiralPose",BindingFlags.Static|BindingFlags.NonPublic)
                    .Invoke(null,new object[]{motes,.68f});
            }
            var grade=camera.GetComponent<NacarBattleGrade>();
            bool gradeEnabled=grade!=null && grade.enabled;
            if(gradeEnabled) grade.enabled=false;
            try { camera.Render(); }
            finally { if(gradeEnabled) grade.enabled=true; }
            if(grade!=null)
            {
                var graded=RenderTexture.GetTemporary(target.descriptor);
                try
                {
                    grade.Apply(target,graded);
                    Graphics.Blit(graded,target);
                }
                finally { RenderTexture.ReleaseTemporary(graded); }
            }
            RenderTexture.active=target;
            pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
            pixels.Apply();
            File.WriteAllBytes(Path.Combine(outputDirectory,"nacar-arena-"+key+"-preview.png"),pixels.EncodeToPNG());
            if(key=="eshira-rigged" || key=="nemi-rigged")
            {
                string logPrefix=key=="nemi-rigged"?"NEMI":"ESHIRA";
                var animator=host.GetComponentInChildren<Animator>(true);
                if(animator==null || animator.runtimeAnimatorController==null) throw new InvalidOperationException("Animator/controller 3D não encontrado na prévia "+key+".");
                string expectedMesh=key=="nemi-rigged"?"Nemi_SkinnedMesh":"Eshira_SkinnedMesh";
                var riggedRenderer=host.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(renderer=>renderer.name==expectedMesh);
                if(riggedRenderer==null) throw new InvalidOperationException("SkinnedMeshRenderer não encontrado: "+expectedMesh);
                Debug.Log(logPrefix+"_AVATAR "+animator.name+" animatorPath="+HierarchyPath(animator.transform,host.transform)+" avatar="+(animator.avatar==null?"none":animator.avatar.name)+" valid="+(animator.avatar!=null && animator.avatar.isValid)+" human="+(animator.avatar!=null && animator.avatar.isHuman));
                animator.Play("Base Layer.Cast",0,.56f);
                animator.Update(.56f);
                Debug.Log(logPrefix+"_CAST_STATE "+animator.GetCurrentAnimatorStateInfo(0).IsName("Base Layer.Cast")+" "+animator.GetCurrentAnimatorStateInfo(0).normalizedTime);
                var baked=new Mesh();
                riggedRenderer.BakeMesh(baked);
                var sourceVertices=riggedRenderer.sharedMesh.vertices;
                var bakedVertices=baked.vertices;
                float deformation=0f;
                for(int i=0;i<Mathf.Min(sourceVertices.Length,bakedVertices.Length);i++) deformation+=Vector3.Distance(sourceVertices[i],bakedVertices[i]);
                Debug.Log(logPrefix+"_CAST_BAKE deformationMean="+(deformation/Mathf.Max(1,sourceVertices.Length)));
                riggedRenderer.enabled=false;
                var castPose=new GameObject(key+" cast pose - preview only");
                castPose.transform.SetParent(host.transform,false);
                castPose.transform.position=riggedRenderer.transform.position;
                castPose.transform.rotation=riggedRenderer.transform.rotation;
                castPose.transform.localScale=Vector3.one;
                castPose.AddComponent<MeshFilter>().sharedMesh=baked;
                castPose.AddComponent<MeshRenderer>().sharedMaterials=riggedRenderer.sharedMaterials;
                camera.Render();
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                pixels.Apply();
                File.WriteAllBytes(Path.Combine(outputDirectory,"nacar-"+key+"-cast-pose-preview.png"),pixels.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(castPose);
                UnityEngine.Object.DestroyImmediate(baked);
                riggedRenderer.enabled=true;
            }
            if(key=="enemy-3d")
            {
                var animator=host.GetComponentsInChildren<Animator>(true)
                    .FirstOrDefault(item=>item.GetComponentsInParent<Transform>(true)
                        .Any(t=>t.name.StartsWith("Inimigo 3D - ")));
                if(animator==null || animator.runtimeAnimatorController==null) throw new InvalidOperationException("Animator 3D do inimigo não encontrado.");
                var renderer=animator.GetComponentInChildren<SkinnedMeshRenderer>(true);
                if(renderer==null) throw new InvalidOperationException("SkinnedMeshRenderer do Guardião de Sal não encontrado.");
                animator.SetTrigger("Attack");
                animator.Update(.26f);
                bool attackState=animator.GetCurrentAnimatorStateInfo(0).shortNameHash==Animator.StringToHash("Attack");
                var baked=new Mesh();
                renderer.BakeMesh(baked);
                var sourceVertices=renderer.sharedMesh.vertices;
                var bakedVertices=baked.vertices;
                float deformation=0f;
                for(int i=0;i<Mathf.Min(sourceVertices.Length,bakedVertices.Length);i++) deformation+=Vector3.Distance(sourceVertices[i],bakedVertices[i]);
                float deformationMean=deformation/Mathf.Max(1,sourceVertices.Length);
                bool attackExecuted=attackState || deformationMean>.0001f;
                Debug.Log("SALINE_GUARDIAN_ATTACK_STATE "+attackExecuted+" state="+attackState+" deformationMean="+deformationMean);
                if(!attackExecuted) throw new InvalidOperationException("Animação de ataque do Guardião de Sal não deformou a malha.");
                renderer.enabled=false;
                var pose=new GameObject("saline guardian attack pose - preview only");
                pose.transform.SetParent(host.transform,false);
                pose.transform.position=renderer.transform.position;
                pose.transform.rotation=renderer.transform.rotation;
                pose.AddComponent<MeshFilter>().sharedMesh=baked;
                pose.AddComponent<MeshRenderer>().sharedMaterials=renderer.sharedMaterials;
                camera.Render();
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,target.width,target.height),0,0);
                pixels.Apply();
                File.WriteAllBytes(Path.Combine(outputDirectory,"nacar-enemy-3d-attack-preview.png"),pixels.EncodeToPNG());
                UnityEngine.Object.DestroyImmediate(pose);
                UnityEngine.Object.DestroyImmediate(baked);
                renderer.enabled=true;
            }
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

    private static string HierarchyPath(Transform node,Transform root)
    {
        string path=node.name;
        while(node.parent!=null && node.parent!=root){node=node.parent;path=node.name+"/"+path;}
        return path;
    }
}
