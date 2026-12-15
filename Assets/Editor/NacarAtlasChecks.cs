using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarAtlasChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            var catalog=Resources.Load<TextAsset>("Campaign/regions");
            var type=typeof(NacarGameBootstrap).GetNestedType("CampaignRegionCatalog",BindingFlags.NonPublic);
            var regions=(Array)type.GetField("regions").GetValue(JsonUtility.FromJson(catalog.text,type));
            foreach(object region in regions)
            {
                string key=(string)region.GetType().GetField("key").GetValue(region);
                var art=Resources.Load<Texture2D>("Campaign/Atlas/"+key);
                if(art==null || art.width!=640 || art.height!=320)
                    throw new Exception("Imagem do Atlas ausente ou inválida: "+key);
            }
            Debug.Log("NACAR_ATLAS_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
