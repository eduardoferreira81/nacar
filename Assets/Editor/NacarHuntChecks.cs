using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarHuntChecks
{
    public static void RunFromCommandLine()
    {
        var host=new GameObject("Hunt integration checks");
        host.SetActive(false);
        try
        {
            float previousHealth=0f,previousDamage=0f;
            int previousReward=0;
            for(int tier=1;tier<=NacarExpeditionRules.MaxTier;tier++)
            {
                float health=NacarExpeditionRules.Health(tier),damage=NacarExpeditionRules.Damage(tier);
                int reward=NacarExpeditionRules.Shells(tier);
                if(health<=previousHealth || damage<=previousDamage || reward<=previousReward ||
                    NacarExpeditionRules.Cores(tier)!=tier ||
                    !NacarExpeditionRules.IsUnlocked(tier,tier-1) ||
                    NacarExpeditionRules.IsUnlocked(tier+1,tier-1))
                    throw new Exception("Progressão inválida no grau "+tier);
                previousHealth=health; previousDamage=damage; previousReward=reward;
            }
            if(NacarExpeditionRules.IsUnlocked(0,5) || NacarExpeditionRules.IsUnlocked(6,5) ||
                !Mathf.Approximately(NacarExpeditionRules.Health(1),1f))
                throw new Exception("Limites inválidos.");
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap);
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            void Set(string field,object value) { type.GetField(field,flags).SetValue(game,value); }
            object Get(string property) { return type.GetProperty(property,flags).GetValue(game); }
            Set("stage",8); Set("huntActive",true); Set("huntRegion",2); Set("huntTier",4);
            if((int)Get("CombatStage")!=15 || (int)Get("CombatRoute")!=18)
                throw new Exception("Caçada alterou a fase ou a região.");
            var region=type.GetMethod("CurrentBattleRegion",flags).Invoke(game,null);
            if(region==null) throw new Exception("Região de caçada ausente.");
            var higherHealth=(int[])type.GetMethod("GetWaveEnemyHealth",flags).Invoke(game,new object[]{1});
            Set("huntTier",1);
            var lower=(int[])type.GetMethod("GetWaveEnemyHealth",flags).Invoke(game,new object[]{1});
            if(higherHealth[0]<=lower[0]) throw new Exception("Dificuldade não chegou ao combate.");
            Set("huntActive",false);
            if((int)Get("CombatStage")!=8) throw new Exception("Campanha não restaurada.");
            Debug.Log("NACAR_HUNT_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { UnityEngine.Object.DestroyImmediate(host); }
    }
}
