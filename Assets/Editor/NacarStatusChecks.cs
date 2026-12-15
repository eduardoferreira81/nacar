using System;
using UnityEditor;
using UnityEngine;

public static class NacarStatusChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(NacarStatusLabels.Enemy(false,0,0)!="" || NacarStatusLabels.Enemy(false,-1,-2)!="")
                throw new Exception("Estado inativo visível.");
            string all=NacarStatusLabels.Enemy(true,2,1);
            if(!all.Contains("MARCA") || !all.Contains("RUP. 2") || !all.Contains("ARR. 1") ||
               NacarStatusLabels.Enemy(false,0,2).Contains("RUP.")) throw new Exception("Estados incorretos.");
            Debug.Log("NACAR_STATUS_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
