using System;

public static class NacarNavigationChecks
{
    public static void RunFromCommandLine()
    {
        if(NacarNavigationRules.EscapeAction(true,true,true,false)!=1 ||
           NacarNavigationRules.EscapeAction(false,true,true,false)!=2 ||
           NacarNavigationRules.EscapeAction(false,false,true,false)!=3 ||
           NacarNavigationRules.EscapeAction(false,false,false,false)!=4 ||
           NacarNavigationRules.EscapeAction(false,false,false,true)!=0 ||
           !NacarNavigationRules.CanChangeDisplay(true,false) ||
           NacarNavigationRules.CanChangeDisplay(true,true) ||
           NacarNavigationRules.CanChangeDisplay(false,false))
            throw new Exception("Falha nas regras de navegação.");
        if(!NacarNavigationRules.CanUseBattleShortcut(true,false,false,false,false,false,false) ||
           NacarNavigationRules.CanUseBattleShortcut(true,true,false,false,false,false,false) ||
           NacarNavigationRules.CanUseBattleShortcut(true,false,true,false,false,false,false) ||
           NacarNavigationRules.CanUseBattleShortcut(true,false,false,false,false,true,false) ||
           NacarNavigationRules.NextLivingTarget(0,new[]{5,0,8})!=2 ||
           NacarNavigationRules.NextLivingTarget(2,new[]{5,0,8})!=0 ||
           NacarNavigationRules.NextLivingTarget(0,new[]{0,0})!=-1 ||
           NacarNavigationRules.NextLivingTarget(0,null)!=-1)
            throw new Exception("Falha nos atalhos de combate.");
        UnityEngine.Debug.Log("NACAR_NAVIGATION_CHECKS_OK");
        if(UnityEngine.Application.isBatchMode) UnityEditor.EditorApplication.Exit(0);
    }
}
