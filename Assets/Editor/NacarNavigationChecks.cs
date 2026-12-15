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
        UnityEngine.Debug.Log("NACAR_NAVIGATION_CHECKS_OK");
        if(UnityEngine.Application.isBatchMode) UnityEditor.EditorApplication.Exit(0);
    }
}
