using System;
using UnityEditor;
using UnityEngine;

public static class NacarFragmentHuntChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            string[] rarities={"Vela","Cardume","Maré","Aurora"};
            int[] requirements={10,15,20,30};
            for(int i=0;i<rarities.Length;i++)
            {
                int n=NacarFragmentHunt.Required(rarities[i]);
                if(n!=requirements[i] || NacarFragmentHunt.Earn(0,n,3,false)!=3 ||
                   NacarFragmentHunt.Earn(0,n,3,true)!=6 ||
                   NacarFragmentHunt.Earn(n-1,n,10,true)!=n ||
                   NacarFragmentHunt.CanRecruit(n-1,n,false) ||
                   !NacarFragmentHunt.CanRecruit(n,n,false) ||
                   NacarFragmentHunt.CanRecruit(n,n,true))
                    throw new Exception("Regra de fragmentos inválida para "+rarities[i]);
            }
            if(NacarFragmentHunt.Required("Inválida")!=0 || NacarFragmentHunt.CanRecruit(99,0,false) ||
               NacarFragmentHunt.Earn(4,10,-1,false)!=4 ||
               NacarFragmentHunt.Earn(0,30,int.MaxValue,true)!=30)
                throw new Exception("Limites de fragmentos inválidos.");
            Debug.Log("NACAR_FRAGMENT_HUNT_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
