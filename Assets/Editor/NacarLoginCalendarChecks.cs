using System;
using UnityEditor;
using UnityEngine;

public static class NacarLoginCalendarChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(!NacarLoginCalendar.CanClaim(20261215,0) ||
               NacarLoginCalendar.CanClaim(20261215,20261215) ||
               NacarLoginCalendar.CanClaim(20261214,20261215) ||
               !NacarLoginCalendar.CanClaim(20261216,20261215))
                throw new Exception("Validação diária inválida.");
            if(NacarLoginCalendar.RewardIndex(0)!=0 || NacarLoginCalendar.RewardIndex(7)!=0)
                throw new Exception("Ciclo inválido.");
            for(int i=0;i<NacarLoginCalendar.Days;i++)
            {
                NacarLoginCalendar.Reward(i,out int s,out int p,out int c,out int m,out int t);
                if(s+p+c+m+t<=0) throw new Exception("Recompensa vazia.");
            }
            Debug.Log("NACAR_LOGIN_CALENDAR_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
