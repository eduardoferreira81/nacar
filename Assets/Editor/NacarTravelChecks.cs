using System;
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarTravelChecks
{
    public static void RunFromCommandLine()
    {
        GameObject root=null;
        try
        {
            Vector3 start=new Vector3(2,7,-12), cameraRight=Vector3.right;
            if(Vector3.Distance(NacarTravelCamera.Position(start,cameraRight,8,0),start)>.001f ||
               Vector3.Distance(NacarTravelCamera.Position(start,cameraRight,8,1),start+Vector3.forward*8)>.001f ||
               NacarTravelCamera.Position(start,cameraRight,8,.5f).y<=start.y ||
               NacarTravelCamera.Duration(8)<=NacarTravelCamera.Duration(2))
                throw new Exception("A trajetória da câmera não preservou os pontos de encontro.");
            foreach(string path in new[]{"Campaign/Scenery/BalizaVigilia","Campaign/Scenery/CondutorTormentas"})
                if(Resources.Load<GameObject>(path)==null) throw new Exception("Marco de percurso ausente: "+path);
            var flags=BindingFlags.NonPublic|BindingFlags.Static;
            var type=typeof(NacarGameBootstrap);
            var blend=type.GetMethod("TravelBlend",flags);
            foreach(float endpoint in new[]{0f,1f})
                if((float)blend.Invoke(null,new object[]{endpoint})!=0f)
                    throw new Exception("A caminhada precisa terminar na pose de combate.");
            if((float)blend.Invoke(null,new object[]{.5f})<.99f)
                throw new Exception("A caminhada não atingiu a intensidade esperada.");

            var actorType=type.GetNestedType("VisualActor",BindingFlags.NonPublic);
            object actor=Activator.CreateInstance(actorType);
            var list=(IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(actorType));
            root=new GameObject("Travel check");
            void Set(string field,object value) { actorType.GetField(field).SetValue(actor,value); }
            Transform Bone(string name,Transform parent)
            {
                var bone=new GameObject(name).transform;
                bone.SetParent(parent,false);
                return bone;
            }
            foreach(string side in new[]{"L","R"})
            {
                var thigh=Bone("thigh."+side,root.transform);
                var shin=Bone("shin."+side,thigh);
                Bone("foot."+side,shin);
            }
            Set("root",root.transform);
            Set("travelStride",.5f);
            Set("home",new Vector3(0,0,.3f));
            list.Add(actor);
            type.GetMethod("ApplyTravelLegs",flags).Invoke(null,new object[]{list});
            var left=(Transform)actorType.GetField("thighLeft").GetValue(actor);
            var right=(Transform)actorType.GetField("thighRight").GetValue(actor);
            if(Quaternion.Angle(left.localRotation,Quaternion.identity)<1f ||
               Quaternion.Angle(right.localRotation,Quaternion.identity)<1f)
                throw new Exception("As pernas não receberam o passo alternado.");
            type.GetMethod("RestoreTravelLegs",flags).Invoke(null,new object[]{list});
            if(Quaternion.Angle(left.localRotation,Quaternion.identity)>.01f ||
               Quaternion.Angle(right.localRotation,Quaternion.identity)>.01f)
                throw new Exception("A pose original não foi restaurada.");
            Debug.Log("NACAR_TRAVEL_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(root!=null) UnityEngine.Object.DestroyImmediate(root); }
    }
}
