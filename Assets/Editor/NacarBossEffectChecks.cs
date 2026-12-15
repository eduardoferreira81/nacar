using System;
using UnityEditor;
using UnityEngine;

public static class NacarBossEffectChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(NacarBossEffects.InitiativeAfter("vigilia",10)!=0 || NacarBossEffects.InitiativeAfter("vigilia",70)!=52 ||
               NacarBossEffects.InitiativeAfter("agulhas",70)!=70 || NacarBossEffects.WardAfter("agulhas",12)!=4 ||
               NacarBossEffects.WardAfter("agulhas",3)!=0 || NacarBossEffects.WardAfter("vigilia",12)!=12 ||
               NacarBossEffects.CooldownAfter("tormentas",0)!=0 || NacarBossEffects.CooldownAfter("tormentas",5)!=5 ||
               NacarBossEffects.CooldownAfter("tormentas",2)!=3 || NacarBossEffects.CooldownAfter("vigilia",2)!=2 ||
               NacarBossEffects.Healing("espiral",100,80)!=8 || NacarBossEffects.Healing("espiral",100,97)!=3 ||
               NacarBossEffects.Healing("espiral",100,100)!=0 || NacarBossEffects.Healing("vigilia",100,80)!=0)
                throw new Exception("Efeitos regionais inválidos.");
            foreach(string key in new[]{"vigilia","agulhas","tormentas","espiral"})
                if(string.IsNullOrEmpty(NacarBossEffects.Description(key))) throw new Exception("Efeito sem aviso: "+key);
            Debug.Log("NACAR_BOSS_EFFECT_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
