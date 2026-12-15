using System;
using UnityEditor;
using UnityEngine;

public static class NacarSupportTargetChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            int[] crew={2,4,8};
            int[] hp=new int[9]; hp[2]=80; hp[4]=0; hp[8]=30;
            Func<int,int> health=id=>hp[id];
            if(!NacarSupportTargetRules.RequiresSelection("heal-single") ||
               !NacarSupportTargetRules.RequiresSelection("revive-heal") ||
               NacarSupportTargetRules.RequiresSelection("heal-team") ||
               !NacarSupportTargetRules.IsRescue("revive-heal",false,crew,health) ||
               NacarSupportTargetRules.IsRescue("revive-heal",true,crew,health) ||
               NacarSupportTargetRules.IsRescue("heal-single",false,crew,health) ||
               !NacarSupportTargetRules.CanTarget(4,true,health) ||
               NacarSupportTargetRules.CanTarget(2,true,health) ||
               NacarSupportTargetRules.CanTarget(4,false,health) ||
               !NacarSupportTargetRules.CanTarget(8,false,health))
                throw new Exception("Seleção de suporte inválida.");
            Debug.Log("NACAR_SUPPORT_TARGET_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
