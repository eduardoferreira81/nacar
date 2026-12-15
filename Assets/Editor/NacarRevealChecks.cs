using System;
using UnityEditor;
using UnityEngine;

public static class NacarRevealChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(NacarRevealRules.FirstNew(new bool[0])!=-1 ||
                NacarRevealRules.FirstNew(new[]{true,true})!=0 ||
                NacarRevealRules.FirstNew(new[]{true,false,true})!=1 ||
                NacarRevealRules.ClampSelection(-2,10)!=0 ||
                NacarRevealRules.ClampSelection(15,10)!=9 ||
                NacarRevealRules.ClampSelection(0,0)!=-1)
                throw new Exception("Seleção de revelação inválida.");
            Debug.Log("NACAR_REVEAL_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
