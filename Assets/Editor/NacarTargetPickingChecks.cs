using System;
using UnityEditor;
using UnityEngine;

public static class NacarTargetPickingChecks
{
    public static void RunFromCommandLine()
    {
        GameObject obj=null;
        try
        {
            float minimum=NacarTargetPicking.MinimumSize(1080,400);
            if(minimum<112 || NacarTargetPicking.MinimumSize(720,0)<32) throw new Exception("Área de toque insuficiente.");
            Rect body=new Rect(100,100,20,40);
            Rect expanded=NacarTargetPicking.Expand(body,minimum);
            if(expanded.width<minimum || expanded.height<minimum || expanded.center!=body.center) throw new Exception("Expansão inválida.");
            float inside=NacarTargetPicking.Score(body.center,body,minimum);
            float outside=NacarTargetPicking.Score(new Vector2(145,120),body,minimum);
            if(inside!=0 || outside<=inside || !float.IsInfinity(NacarTargetPicking.Score(Vector2.zero,body,minimum)))
                throw new Exception("Prioridade de toque inválida.");
            obj=new GameObject("Target projection test",typeof(Camera));
            var camera=obj.GetComponent<Camera>();
            camera.transform.position=new Vector3(0,0,-10);
            if(!NacarTargetPicking.Project(camera,new Bounds(Vector3.zero,new Vector3(2,3,2)),out Rect rect) ||
               rect.width<=0 || rect.height<=rect.width ||
               NacarTargetPicking.Project(camera,new Bounds(new Vector3(0,0,-20),Vector3.one),out _))
                throw new Exception("Projeção do alvo inválida.");
            Debug.Log("NACAR_TARGET_PICKING_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(obj!=null) UnityEngine.Object.DestroyImmediate(obj); }
    }
}
