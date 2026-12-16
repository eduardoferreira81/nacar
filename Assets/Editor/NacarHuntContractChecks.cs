using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarHuntContractChecks
{
    public static void RunFromCommandLine()
    {
        GameObject host=null;
        try
        {
            for(int tier=1;tier<=NacarExpeditionRules.MaxTier;tier++)
                for(int contract=0;contract<NacarHuntContracts.Count;contract++)
                {
                    if(!NacarHuntContracts.Valid(contract) || string.IsNullOrEmpty(NacarHuntContracts.Description(contract)) ||
                       (contract==0?NacarHuntContracts.Shells(tier,contract)!=NacarExpeditionRules.Shells(tier):
                        NacarHuntContracts.Shells(tier,contract)<=NacarExpeditionRules.Shells(tier)))
                        throw new Exception("Recompensa de contrato inválida.");
                    int baseShells=NacarExpeditionRules.Shells(tier);
                    int percent=contract==1?130:contract==2?110:contract==3?120:100;
                    if(NacarHuntContracts.Shells(tier,contract)!=(baseShells*percent+99)/100 ||
                       NacarHuntContracts.Cores(tier,contract)!=tier+(contract==2?1:0))
                        throw new Exception("Distribuição de recompensa inválida.");
                }
            if(NacarHuntContracts.Valid(-1) || NacarHuntContracts.Valid(4) || NacarHuntContracts.Arrival(1)!=12 ||
               NacarHuntContracts.Recovery(2)!=.04f || NacarHuntContracts.BossDamage(3)!=1.15f)
                throw new Exception("Condições de contrato inválidas.");
            host=new GameObject("Hunt contract integration"); host.SetActive(false);
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap); var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            void Set(string name,object value) { type.GetField(name,flags).SetValue(game,value); }
            Set("huntActive",true); Set("huntRegion",0); Set("huntTier",1); Set("huntContract",1);
            Set("campaignWave",1); Set("enemyHp",new[]{100,100});
            type.GetMethod("ApplyEnemyArrivalTempo",flags).Invoke(game,null);
            var meters=(Dictionary<int,float>)type.GetField("combatTurnMeters",flags).GetValue(game);
            if(!meters.ContainsKey(-1) || meters[-1]!=12 || meters[-2]!=12) throw new Exception("Ritmo do contrato ausente.");
            Debug.Log("NACAR_HUNT_CONTRACT_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(host!=null) UnityEngine.Object.DestroyImmediate(host); }
    }
}
