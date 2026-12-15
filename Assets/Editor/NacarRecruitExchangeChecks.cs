using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class NacarRecruitExchangeChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            string[] rarities={"Vela","Cardume","Maré","Aurora"};
            int[] costs={40,70,120,240};
            for(int i=0;i<rarities.Length;i++)
            {
                int balance=costs[i]-1;
                var roster=new List<int>{0};
                if(NacarRecruitExchange.Cost(rarities[i])!=costs[i] ||
                   NacarRecruitExchange.TryRecruit(rarities[i],1,roster,ref balance) || balance!=costs[i]-1 || roster.Count!=1)
                    throw new Exception("Saldo insuficiente alterou o recrutamento.");
                balance++;
                if(!NacarRecruitExchange.TryRecruit(rarities[i],1,roster,ref balance) || balance!=0 || !roster.Contains(1))
                    throw new Exception("Recrutamento direto não foi aplicado.");
                balance=costs[i];
                if(NacarRecruitExchange.TryRecruit(rarities[i],1,roster,ref balance) || balance!=costs[i] || roster.Count!=2)
                    throw new Exception("Recrutamento duplicado alterou o saldo.");
            }
            if(NacarRecruitExchange.CanRecruit("Desconhecida",false,999) || NacarRecruitExchange.Cost("mare")!=120)
                throw new Exception("Raridade inválida no recrutamento.");
            Debug.Log("NACAR_RECRUIT_EXCHANGE_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
