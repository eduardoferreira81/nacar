using System;
using UnityEditor;
using UnityEngine;

public static class NacarGuardChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(NacarGuardRules.Damage(100,true)!=70 || NacarGuardRules.Damage(1,true)!=1 ||
               NacarGuardRules.Damage(0,true)!=0 || NacarGuardRules.Damage(100,false)!=100 ||
               NacarGuardRules.Damage(int.MaxValue,true)<=0 || NacarGuardRules.CanGuard(false,false) ||
               NacarGuardRules.CanGuard(true,true) || !NacarGuardRules.CanGuard(true,false))
                throw new Exception("Regras de defesa inválidas.");
            if(NacarGuardRules.WardCapacity(100)!=60 || NacarGuardRules.WardGain(50,25,100)!=10 ||
               NacarGuardRules.WardGain(60,25,100)!=0 || NacarGuardRules.WardGain(0,25,100)!=25 ||
               NacarGuardRules.WardGain(0,25,0)!=0 || NacarGuardRules.WardGain(int.MaxValue,25,100)!=0 ||
               NacarGuardRules.WardCapacity(int.MaxValue)<=0)
                throw new Exception("Limites de barreira inválidos.");
            Debug.Log("NACAR_GUARD_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
