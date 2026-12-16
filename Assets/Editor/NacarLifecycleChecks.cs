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
            bool CanDispatch()=>(bool)type.GetMethod("CanDispatchAutomaticAction",flags).Invoke(game,null);
            Set("autoBattle",true); Set("battleStarted",true); Set("page",Enum.Parse(type.GetNestedType("Page",BindingFlags.NonPublic),"Expedition"));
            Set("enemiesAlive",1); Set("playerResolving",false); Set("enemyPhase",false);
            if(!CanDispatch()) throw new Exception("Ação automática válida bloqueada.");
            Set("playerResolving",true);
            if(CanDispatch()) throw new Exception("Ação automática durante resolução.");
            Set("playerResolving",false); Set("enemyPhase",true);
            if(CanDispatch()) throw new Exception("Ação automática no turno inimigo.");
            Set("enemyPhase",false); Set("victoryPending",true);
            if(CanDispatch()) throw new Exception("Ação automática após vitória.");
            Set("victoryPending",false); Set("battleStarted",false); Set("autoBattle",false);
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
