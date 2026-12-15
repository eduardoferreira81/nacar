using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarImpactChecks
{
    public static void RenderFromCommandLine()
    {
        GameObject root=null;
        RenderTexture target=null;
        Texture2D pixels=null;
        try
        {
            string project=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(project,"..","..","work","ArtProof","Impact"));
            Directory.CreateDirectory(output);
            root=new GameObject("Impact preview");
            var prefab=Resources.Load<GameObject>("Characters/Models/NemiRigged");
            var character=UnityEngine.Object.Instantiate(prefab,root.transform);
            var bounds=new Bounds(character.transform.position,Vector3.zero);
            foreach(var renderer in character.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
            var lightObject=new GameObject("Key",typeof(Light));
            lightObject.transform.SetParent(root.transform);
            var light=lightObject.GetComponent<Light>();
            light.type=LightType.Directional; light.intensity=1.2f;
            lightObject.transform.rotation=Quaternion.Euler(38,145,0);
            var fillObject=new GameObject("Fill",typeof(Light));
            fillObject.transform.SetParent(root.transform);
            fillObject.transform.position=bounds.center+new Vector3(0,2,-3);
            var fill=fillObject.GetComponent<Light>();
            fill.type=LightType.Point; fill.intensity=3f; fill.range=15f;
            fill.color=new Color(1f,.88f,.74f);
            var cameraObject=new GameObject("Camera",typeof(Camera));
            cameraObject.transform.SetParent(root.transform);
            var camera=cameraObject.GetComponent<Camera>();
            camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.08f,.13f,.16f);
            camera.transform.position=bounds.center+new Vector3(1.3f,1.2f,-4.5f);
            camera.transform.LookAt(bounds.center);
            camera.fieldOfView=34;
            target=new RenderTexture(800,800,24);
            pixels=new Texture2D(800,800,TextureFormat.RGB24,false);
            camera.targetTexture=target;
            var type=typeof(NacarGameBootstrap);
            var actorType=type.GetNestedType("VisualActor",BindingFlags.NonPublic);
            object actor=Activator.CreateInstance(actorType);
            actorType.GetField("root").SetValue(actor,character.transform);
            var list=(IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(actorType));
            list.Add(actor);
            var flags=BindingFlags.NonPublic|BindingFlags.Static;
            foreach(float weight in new[]{0f,.5f,1f})
            {
                actorType.GetField("impactWeight").SetValue(actor,weight);
                actorType.GetField("heavyImpact").SetValue(actor,true);
                type.GetMethod("ApplyImpactPose",flags).Invoke(null,new object[]{list});
                camera.Render();
                type.GetMethod("RestoreImpactPose",flags).Invoke(null,new object[]{list});
                RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,800,800),0,0); pixels.Apply();
                File.WriteAllBytes(Path.Combine(output,"nemi-impact-"+weight.ToString("0.0",System.Globalization.CultureInfo.InvariantCulture)+".png"),pixels.EncodeToPNG());
            }
            Debug.Log("NACAR_IMPACT_PREVIEWS_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=null;
            if(root!=null) UnityEngine.Object.DestroyImmediate(root);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
        }
        EditorApplication.Exit(0);
    }

    public static void RunFromCommandLine()
    {
        GameObject instance=null;
        try
        {
            if(Mathf.Abs(NacarImpactPose.Weight(0))>.001f ||
               Mathf.Abs(NacarImpactPose.Weight(1))>.001f ||
               NacarImpactPose.Weight(.22f)<.99f || NacarImpactPose.Weight(.72f)>=0 ||
               NacarImpactPose.Degrees(1,true)<=NacarImpactPose.Degrees(1,false))
                throw new Exception("Curva de impacto inválida.");
            foreach(Vector3 source in new[]{Vector3.forward,Vector3.back,Vector3.right,Vector3.left,new Vector3(1,0,1).normalized})
            {
                var axis=NacarImpactPose.RecoilAxis(source);
                var tilted=Quaternion.AngleAxis(NacarImpactPose.RecoilDegrees(1,true),axis)*Vector3.up;
                if(Vector3.Dot(tilted,source)>=-.2f || Mathf.Abs(Vector3.Dot(axis,source))>.001f)
                    throw new Exception("A reação deve afastar o tronco da origem do golpe.");
            }
            var prefab=Resources.Load<GameObject>("Characters/Models/NemiRigged");
            if(prefab==null) throw new Exception("Prefab de Nemi ausente.");
            instance=UnityEngine.Object.Instantiate(prefab);
            var bootstrap=typeof(NacarGameBootstrap);
            var actorType=bootstrap.GetNestedType("VisualActor",BindingFlags.NonPublic);
            object actor=Activator.CreateInstance(actorType);
            void Set(string name,object value) { actorType.GetField(name).SetValue(actor,value); }
            Set("root",instance.transform); Set("impactWeight",1f); Set("heavyImpact",true); Set("impactDirection",Vector3.forward);
            var list=(IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(actorType));
            list.Add(actor);
            var flags=BindingFlags.NonPublic|BindingFlags.Static;
            bootstrap.GetMethod("ApplyImpactPose",flags).Invoke(null,new object[]{list});
            var chest=(Transform)actorType.GetField("impactChest").GetValue(actor);
            if(chest==null) throw new Exception("O rig não possui peito para reação.");
            Quaternion changed=chest.localRotation;
            bootstrap.GetMethod("RestoreImpactPose",flags).Invoke(null,new object[]{list});
            if(Quaternion.Angle(changed,chest.localRotation)<1f)
                throw new Exception("A reação não foi restaurada.");
            Debug.Log("NACAR_IMPACT_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(instance!=null) UnityEngine.Object.DestroyImmediate(instance); }
    }
}
