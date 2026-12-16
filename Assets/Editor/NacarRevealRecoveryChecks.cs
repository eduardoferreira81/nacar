using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class NacarRevealRecoveryChecks
{
    public static void RunFromCommandLine()
    {
        GameObject host=null;
        const string key="nacar_pending_reveal";
        bool existed=PlayerPrefs.HasKey(key);
        string previous=PlayerPrefs.GetString(key,"");
        try
        {
            host=new GameObject("Reveal recovery check");
            var game=host.AddComponent<NacarGameBootstrap>();
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var type=typeof(NacarGameBootstrap);
            var restore=type.GetMethod("RestoreReveal",flags);
            object Get(string field)=>type.GetField(field,flags).GetValue(game);
            PlayerPrefs.SetString(key,"{\"hero\":0,\"relic\":-1,\"batch\":[0,1,0],\"duplicates\":[false,false,true]}");
            restore.Invoke(game,null);
            var ids=(List<int>)Get("revealBatchIds");
            var duplicates=(List<bool>)Get("revealBatchDuplicates");
            if(ids.Count!=3 || ids[1]!=1 || duplicates.Count!=3 || !duplicates[2] || (int)Get("revealHeroId")!=0)
                throw new Exception("Lote não recuperado.");
            PlayerPrefs.SetString(key,"{\"hero\":1,\"relic\":-1,\"exchange\":true,\"direct\":true,\"fragments\":true}");
            restore.Invoke(game,null);
            if((int)Get("revealHeroId")!=1 || !(bool)Get("revealFromPearlExchange") ||
               !(bool)Get("revealDirectRecruit") || !(bool)Get("revealFromFragments"))
                throw new Exception("Origem da revelação não recuperada.");
            Debug.Log("NACAR_REVEAL_RECOVERY_CHECKS_PASSED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            if(existed) PlayerPrefs.SetString(key,previous); else PlayerPrefs.DeleteKey(key);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
        }
        EditorApplication.Exit(0);
    }
}
