using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;

public static class NacarRegionalLightingChecks
{
    public static void RunFromCommandLine()
    {
        var go=new GameObject("Lighting check",typeof(Light));
        try
        {
            var sun=go.GetComponent<Light>();
            foreach(string region in new[]{"vigilia","agulhas","tormentas","espiral"})
            {
                NacarRegionalLighting.Apply(sun,true,region);
                if(!RenderSettings.fog || RenderSettings.fogMode!=FogMode.Linear ||
                    RenderSettings.fogEndDistance<=RenderSettings.fogStartDistance || sun.intensity<=0f)
                    throw new Exception("Iluminação regional inválida: "+region);
            }
            NacarRegionalLighting.Apply(sun,true,"tormentas");
            Color cool=sun.color;
            NacarRegionalLighting.Apply(sun,true,"vigilia");
            if(Vector3.Distance(new Vector3(cool.r,cool.g,cool.b),new Vector3(sun.color.r,sun.color.g,sun.color.b))<.1f)
                throw new Exception("A luz regional não mudou.");
            NacarRegionalLighting.Apply(sun,false,null);
            if(RenderSettings.fog || RenderSettings.ambientMode!=AmbientMode.Flat ||
                !Mathf.Approximately(sun.intensity,1.2f)) throw new Exception("Iluminação do Bastião não restaurada.");
            Debug.Log("NACAR_REGIONAL_LIGHTING_CHECKS_PASSED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally { UnityEngine.Object.DestroyImmediate(go); }
        EditorApplication.Exit(0);
    }
}
