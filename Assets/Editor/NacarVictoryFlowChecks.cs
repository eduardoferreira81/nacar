using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

// Exercise the actual victory handler, including repeat protection and
// progression state. Preview mode prevents writes to the player's save file.
public static class NacarVictoryFlowChecks
{
    public static void Run()
    {
        const string stars="nacar_stage_stars_0001", checkpoint="nacar_battle_checkpoint";
        bool hadStars=PlayerPrefs.HasKey(stars), hadCheckpoint=PlayerPrefs.HasKey(checkpoint);
        int oldStars=PlayerPrefs.GetInt(stars);
        string oldCheckpoint=PlayerPrefs.GetString(checkpoint,"");
        GameObject host=null;
        try
        {
            host=new GameObject("Victory flow validation");
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap);
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
            object Get(string key)=>type.GetField(key,flags).GetValue(game);
            void Set(string key,object value)=>type.GetField(key,flags).SetValue(game,value);
            void Call(string key,params object[] args)=>type.GetMethod(key,flags).Invoke(game,args);
            Set("armoryPreviewMode",true);
            Call("LoadGame");
            var camera=new GameObject("Victory camera",typeof(Camera));
            camera.transform.SetParent(host.transform);
            Set("gameCamera",camera.GetComponent<Camera>());
            Call("CreateWorld");
            Call("CreateInterface");
            PlayerPrefs.DeleteKey(stars);
            Set("stage",1); Set("campaignDifficulty",0); Set("energy",20);
            Set("huntActive",false); Set("fragmentTarget",-1);
            Set("journeyContractClaimedDay",0);
            Call("StartBattle");
            if(!(bool)Get("battleStarted")) throw new Exception("Batalha não iniciou.");
            var crew=(List<int>)Get("crew");
            var hp=(Dictionary<int,int>)Get("heroHp");
            foreach(int id in crew) hp[id]=Mathf.Max(1,hp[id]);
            int shells=(int)Get("shells"), pearls=(int)Get("pearls");
            Call("WinBattle",false,1);
            int paid=(int)Get("shells"), paidPearls=(int)Get("pearls");
            if(!(bool)Get("victoryPending") || (int)Get("victoryStars")!=3 ||
               paid<=shells || paidPearls!=pearls+NacarCampaignRewards.NewStarPearls(3,0) ||
               PlayerPrefs.GetInt(stars)!=3 || (int)Get("highestUnlockedStage")<2)
                throw new Exception("Vitória não concedeu a progressão esperada.");
            Call("WinBattle",false,1);
            if((int)Get("shells")!=paid || (int)Get("pearls")!=paidPearls)
                throw new Exception("Recompensa duplicada.");
            Set("energy",0);
            Call("ContinueVictory",true);
            if(!(bool)Get("victoryPending") || (int)Get("stage")!=1)
                throw new Exception("Avanço sem energia deveria preservar a vitória.");
            Set("energy",20);
            Call("ContinueVictory",true);
            if((bool)Get("victoryPending") || !(bool)Get("battleStarted") ||
               (int)Get("stage")!=2 || (int)Get("energy")!=17 || (int)Get("campaignWave")!=1)
                throw new Exception("Próxima fase não iniciou com o custo esperado.");
            Debug.Log("NACAR_VICTORY_FLOW_PASSED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            if(hadStars) PlayerPrefs.SetInt(stars,oldStars); else PlayerPrefs.DeleteKey(stars);
            if(hadCheckpoint) PlayerPrefs.SetString(checkpoint,oldCheckpoint); else PlayerPrefs.DeleteKey(checkpoint);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
        }
        EditorApplication.Exit(0);
    }
}
