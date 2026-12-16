using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarLifecycleChecks
{
    public static void RunFromCommandLine()
    {
        GameObject host=null;
        try
        {
            host=new GameObject("Lifecycle check");
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap);
            const BindingFlags flags=BindingFlags.NonPublic|BindingFlags.Instance;
            void Set(string field,object value)=>type.GetField(field,flags).SetValue(game,value);
            T Get<T>(string field)=>(T)type.GetField(field,flags).GetValue(game);
            void Pause(bool value)=>type.GetMethod("OnApplicationPause",flags).Invoke(game,new object[]{value});
            Set("armoryPreviewMode",true);
            Pause(true);
            if(Get<bool>("suspensionSaved")) throw new Exception("Inicialização não deve salvar.");
            Set("gameInitialized",true); Pause(true);
            if(Get<bool>("suspensionSaved")) throw new Exception("Prévia não deve gravar progresso.");
            Set("energy",4); Set("energyLastRechargeUnix",DateTimeOffset.UtcNow.ToUnixTimeSeconds()-1201);
            Set("suspensionSaved",true); Pause(false);
            if(Get<bool>("suspensionSaved") || Get<int>("energy")<=4)
                throw new Exception("Recarga ao retornar do segundo plano ausente.");
            type.GetMethod("OnApplicationQuit",flags).Invoke(game,null);
            Debug.Log("NACAR_LIFECYCLE_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(host!=null) UnityEngine.Object.DestroyImmediate(host); }
    }
}
