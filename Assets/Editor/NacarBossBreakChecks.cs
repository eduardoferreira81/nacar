using System;
using UnityEditor;
using UnityEngine;

public static class NacarBossBreakChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(!NacarBossBreakRules.Interrupts(true,2,1) ||
               NacarBossBreakRules.Interrupts(false,2,10) ||
               NacarBossBreakRules.Interrupts(true,0,10) ||
               NacarBossBreakRules.Interrupts(true,1,10) ||
               NacarBossBreakRules.Interrupts(true,2,0))
                throw new Exception("Interrupção de chefe inválida.");
            Debug.Log("NACAR_BOSS_BREAK_CHECKS_OK");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
