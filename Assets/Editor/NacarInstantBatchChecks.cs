using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarInstantBatchChecks
{
    public static void RunFromCommandLine()
    {
        GameObject host=null;
        const string stars="nacar_stage_stars_0001", checkpoint="nacar_battle_checkpoint";
        bool hadStars=PlayerPrefs.HasKey(stars), hadCheckpoint=PlayerPrefs.HasKey(checkpoint);
        int oldStars=PlayerPrefs.GetInt(stars);
        string oldCheckpoint=PlayerPrefs.GetString(checkpoint,"");
        try
        {
            host=new GameObject("Batch reward check");
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap);
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
            object Get(string name)=>type.GetField(name,flags).GetValue(game);
            void Set(string name,object value)=>type.GetField(name,flags).SetValue(game,value);
            void Call(string name)=>type.GetMethod(name,flags).Invoke(game,null);
            Set("armoryPreviewMode",true);
            Call("LoadGame");
            var camera=new GameObject("Batch camera",typeof(Camera));
            camera.transform.SetParent(host.transform); camera.tag="MainCamera";
            Set("gameCamera",camera.GetComponent<Camera>());
            Call("CreateWorld"); Call("CreateInterface");
            PlayerPrefs.SetInt(stars,3);
            Set("previewRoute",1); Set("previewDifficulty",0); Set("sweepCount",3); Set("sweepConfirmation",true);
            Set("energy",20); Set("shells",100); Set("echoCores",0); Set("tideMist",0); Set("skillSeals",0);
            Set("journeyContractClaimedDay",0);
            Call("CompleteStageInstantly");
            if((int)Get("energy")!=11 || (int)Get("shells")!=430 || (int)Get("echoCores")!=3 ||
               (int)Get("tideMist")!=3 || (int)Get("skillSeals")!=4 || (int)Get("victoryBatchCount")!=3 ||
               !(bool)Get("victoryPending") || (int)Get("victoryStarPearls")!=0)
                throw new Exception("Recompensas do lote divergentes.");
            var xp=(Dictionary<int,int>)Get("victoryExperience");
            if(xp.Count!=3) throw new Exception("XP do lote ausente.");
            foreach(int value in xp.Values) if(value!=165) throw new Exception("XP do lote incorreta.");
            Call("CompleteStageInstantly");
            if((int)Get("shells")!=430 || (int)Get("energy")!=11) throw new Exception("Lote duplicado.");
            Debug.Log("NACAR_INSTANT_BATCH_CHECKS_PASSED");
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
