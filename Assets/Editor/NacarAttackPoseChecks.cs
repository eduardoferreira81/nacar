using System;
using System.Collections;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarAttackPoseChecks
{
    const BindingFlags Instance=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
    const BindingFlags Static=BindingFlags.Static|BindingFlags.NonPublic;

    public static void RenderFromCommandLine()
    {
        GameObject root=null;
        RenderTexture target=null;
        Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            root=new GameObject("Attack pose preview");
            var character=UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Characters/Models/BrannRigged"),root.transform);
            var bounds=new Bounds(character.transform.position,Vector3.zero);
            foreach(var renderer in character.GetComponentsInChildren<Renderer>()) bounds.Encapsulate(renderer.bounds);
            var cameraObject=new GameObject("Camera",typeof(Camera)); cameraObject.transform.SetParent(root.transform);
            var camera=cameraObject.GetComponent<Camera>();
            camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=new Color(.08f,.13f,.16f);
            camera.transform.position=bounds.center+new Vector3(2.7f,1.2f,-4.5f); camera.transform.LookAt(bounds.center);
            camera.fieldOfView=34;
            var lightObject=new GameObject("Key",typeof(Light)); lightObject.transform.SetParent(root.transform);
            var light=lightObject.GetComponent<Light>(); light.type=LightType.Directional; light.intensity=1.3f;
            light.color=new Color(1f,.88f,.74f); lightObject.transform.rotation=Quaternion.Euler(38,145,0);
            var fillObject=new GameObject("Fill",typeof(Light)); fillObject.transform.SetParent(root.transform);
            fillObject.transform.position=bounds.center+new Vector3(0,2,-3);
            var fill=fillObject.GetComponent<Light>(); fill.type=LightType.Point; fill.intensity=4f; fill.range=15f;
            fill.color=new Color(.85f,.92f,1f);
            target=new RenderTexture(800,800,24); pixels=new Texture2D(800,800,TextureFormat.RGB24,false);
            camera.targetTexture=target;
            var type=typeof(NacarGameBootstrap); var actorType=type.GetNestedType("VisualActor",BindingFlags.NonPublic);
            object actor=Activator.CreateInstance(actorType);
            void Set(string key,object value) { actorType.GetField(key,Instance).SetValue(actor,value); }
            Set("root",character.transform); Set("attackDirection",Vector3.forward);
            var list=(IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(actorType)); list.Add(actor);
            string project=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(project,"..","..","work","ArtProof","Attack")); Directory.CreateDirectory(output);
            foreach(var style in new[]{NacarAttackPose.Style.Strike,NacarAttackPose.Style.Sweep,NacarAttackPose.Style.Bow,NacarAttackPose.Style.Cast})
            foreach(float time in new[]{0f,NacarStrikeMotion.ImpactDelay*.55f/NacarAttackPose.Duration,
                NacarStrikeMotion.ImpactDelay/NacarAttackPose.Duration,.70f})
            {
                Set("attackStyle",style);
                Set("attackWeight",NacarAttackPose.Weight(time));
                type.GetMethod("ApplyAttackPose",Static).Invoke(null,new object[]{list});
                camera.Render(); RenderTexture.active=target;
                pixels.ReadPixels(new Rect(0,0,800,800),0,0); pixels.Apply();
                File.WriteAllBytes(Path.Combine(output,"brann-"+style+"-"+time.ToString("0.00",System.Globalization.CultureInfo.InvariantCulture)+".png"),pixels.EncodeToPNG());
                type.GetMethod("RestoreAttackPose",Static).Invoke(null,new object[]{list});
            }
            Debug.Log("NACAR_ATTACK_PREVIEWS_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(root!=null) UnityEngine.Object.DestroyImmediate(root);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }

    public static void RunFromCommandLine()
    {
        GameObject root=null;
        try
        {
            if(Mathf.Abs(NacarAttackPose.Weight(0))>.001f || Mathf.Abs(NacarAttackPose.Weight(1))>.001f ||
               NacarAttackPose.Weight(NacarStrikeMotion.ImpactDelay*.55f/NacarAttackPose.Duration)>=0 ||
               NacarAttackPose.Weight(NacarStrikeMotion.ImpactDelay/NacarAttackPose.Duration)<.99f ||
               Mathf.Abs(Vector3.Dot(NacarAttackPose.Axis(Vector3.forward),Vector3.forward))>.001f)
                throw new Exception("Curva de ataque inválida.");
            Vector3 direction=Vector3.forward;
            if(Vector3.Distance(NacarAttackPose.Motion(0,Vector3.zero,direction),Vector3.zero)>.001f ||
               Vector3.Distance(NacarAttackPose.Motion(NacarStrikeMotion.ImpactDelay,Vector3.zero,direction),direction*.68f)>.001f ||
               Vector3.Distance(NacarAttackPose.Motion(NacarAttackPose.Duration,Vector3.zero,direction),Vector3.zero)>.001f)
                throw new Exception("O avanço precisa coincidir com o impacto e retornar à posição inicial.");
            if(NacarAttackPose.ForProfile("sweep")!=NacarAttackPose.Style.Sweep ||
               NacarAttackPose.ForProfile("double-strike")!=NacarAttackPose.Style.Bow ||
               NacarAttackPose.ForProfile("mark-strike")!=NacarAttackPose.Style.Cast ||
               NacarAttackPose.ForProfile(null)!=NacarAttackPose.Style.Strike ||
               NacarAttackPose.Twist(NacarAttackPose.Style.Sweep,1)<=NacarAttackPose.Twist(NacarAttackPose.Style.Strike,1) ||
               NacarAttackPose.ArmDegrees(NacarAttackPose.Style.Bow,true)<=NacarAttackPose.ArmDegrees(NacarAttackPose.Style.Strike,true))
                throw new Exception("Estilos de ataque inválidos.");
            root=UnityEngine.Object.Instantiate(Resources.Load<GameObject>("Characters/Models/BrannRigged"));
            var type=typeof(NacarGameBootstrap);
            var actorType=type.GetNestedType("VisualActor",BindingFlags.NonPublic);
            object actor=Activator.CreateInstance(actorType);
            void Set(string key,object value) { actorType.GetField(key,Instance).SetValue(actor,value); }
            Set("root",root.transform); Set("attackDirection",Vector3.forward); Set("attackWeight",1f);
            var list=(IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(actorType));
            list.Add(actor);
            type.GetMethod("ApplyAttackPose",Static).Invoke(null,new object[]{list});
            var chest=(Transform)actorType.GetField("attackChest",Instance).GetValue(actor);
            var arm=(Transform)actorType.GetField("attackArm",Instance).GetValue(actor);
            if(chest==null || arm==null) throw new Exception("Rig sem ossos de ataque.");
            Quaternion original=((Quaternion[])actorType.GetField("savedAttackRotations",Instance).GetValue(actor))[1];
            if(Quaternion.Angle(original,chest.localRotation)<5) throw new Exception("Ataque não move o peito.");
            type.GetMethod("RestoreAttackPose",Static).Invoke(null,new object[]{list});
            if(Quaternion.Angle(original,chest.localRotation)>.05f) throw new Exception("Pose não restaurada.");
            Debug.Log("NACAR_ATTACK_POSE_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(root!=null) UnityEngine.Object.DestroyImmediate(root); }
    }
}
