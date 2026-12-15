using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class NacarCheckpointChecks
{
    public static void RunFromCommandLine()
    {
        GameObject host=null;
        try
        {
            host=new GameObject("Checkpoint validation");
            var game=host.AddComponent<NacarGameBootstrap>();
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var type=typeof(NacarGameBootstrap);
            var owned=(List<int>)type.GetField("owned",flags).GetValue(game);
            owned.AddRange(new[]{0,1,2});
            var checkpoint=type.GetNestedType("BattleCheckpoint",BindingFlags.NonPublic);
            var valid=type.GetMethod("ValidCheckpoint",flags);
            string json="{\"version\":1,\"stage\":1,\"wave\":2,\"round\":4,\"active\":0,\"crew\":[0,1,2],"+
                "\"heroHealth\":[80,0,100],\"wards\":[5,0,0],\"wardOwners\":[0,0,0],\"skills\":[2,0,1],\"tactics\":[0,0,1],"+
                "\"enemies\":[50,0],\"enemySkills\":[1,0],\"drag\":[0,0],\"fracture\":[1,0],\"actorsDone\":[-1],"+
                "\"chargeNeeded\":[],\"meterIds\":[0,2,-1],\"meters\":[0,20,10]}";
            object Read(string text)=>JsonUtility.FromJson(text,checkpoint);
            bool Valid(object data)=>(bool)valid.Invoke(game,new[]{data});
            object saved=Read(json);
            if(!Valid(saved) || !Valid(Read(JsonUtility.ToJson(saved)))) throw new Exception("Ponto de retomada válido rejeitado.");
            if(Valid(Read(json.Replace("\"wave\":2","\"wave\":4"))) ||
               Valid(Read(json.Replace("\"crew\":[0,1,2]","\"crew\":[0,0,2]"))) ||
               Valid(Read(json.Replace("\"active\":0","\"active\":999"))) ||
               Valid(Read(json.Replace("\"enemies\":[50,0]","\"enemies\":[0,0]"))) || Valid(null))
                throw new Exception("Ponto de retomada inválido aceito.");
            Debug.Log("NACAR_CHECKPOINT_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(host!=null) UnityEngine.Object.DestroyImmediate(host); }
    }
}
