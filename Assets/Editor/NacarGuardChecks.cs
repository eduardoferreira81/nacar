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
            Debug.Log("NACAR_GUARD_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
