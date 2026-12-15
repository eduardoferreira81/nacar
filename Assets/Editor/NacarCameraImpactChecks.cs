using System;
using UnityEditor;
using UnityEngine;

public static class NacarCameraImpactChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(NacarCameraImpact.Offset(0,.1f)!=Vector3.zero ||
               NacarCameraImpact.Offset(1,-.1f)!=Vector3.zero ||
               NacarCameraImpact.Offset(1,NacarCameraImpact.Duration)!=Vector3.zero)
                throw new Exception("Impacto fora do intervalo.");
            float max=0;
            for(int i=0;i<100;i++)
            {
                float t=NacarCameraImpact.Duration*i/100f;
                Vector3 offset=NacarCameraImpact.Offset(.14f,t);
                if(offset.z!=0 || offset.magnitude>.14f || offset!=NacarCameraImpact.Offset(.14f,t))
                    throw new Exception("Impacto inválido.");
                max=Mathf.Max(max,offset.magnitude);
            }
            if(max<.02f) throw new Exception("Impacto sem movimento.");
            Vector3 start=new Vector3(2,7,-12), displacement=new Vector3(2,0,8);
            if(NacarTravelCamera.ReducedPosition(start,displacement,1,0)!=start ||
               Vector3.Distance(NacarTravelCamera.ReducedPosition(start,displacement,1,1),start+displacement)>.001f)
                throw new Exception("Percurso reduzido não preservou os extremos.");
            Debug.Log("NACAR_CAMERA_IMPACT_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
