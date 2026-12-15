using System;
using UnityEditor;
using UnityEngine;

public static class NacarSummonChecks
{
    static int checks;
    static void Check(bool condition,string name)
    {
        checks++;
        if(!condition) throw new InvalidOperationException(name);
    }
    public static void RunFromCommandLine()
    {
        try
        {
            checks=0;
            for(int i=1;i<=100;i++) Check(NacarSummonRules.IsGuaranteed(i)==(i%10==0),"Garantia "+i);
            Check(!NacarSummonRules.IsGuaranteed(0),"Contador inicial");
            for(int completed=0;completed<100;completed++)
            {
                int next=NacarSummonRules.CallsUntilGuarantee(completed);
                Check(next>=1 && next<=10 && NacarSummonRules.IsGuaranteed(completed+next),"Próxima garantia");
                for(int count=0;count<=25;count++)
                {
                    int expected=0,first=0;
                    for(int offset=1;offset<=count;offset++)
                        if(NacarSummonRules.IsGuaranteed(completed+offset))
                        { expected++; if(first==0) first=offset; }
                    Check(NacarSummonRules.GuaranteesInBatch(completed,count)==expected,"Garantias no lote");
                    Check(NacarSummonRules.GuaranteedPosition(completed,count)==first,"Posição no lote");
                }
            }
            Check(NacarSummonRules.GuaranteedPosition(9,1)==1 &&
                  NacarSummonRules.GuaranteedPosition(10,1)==0 &&
                  NacarSummonRules.GuaranteedPosition(14,10)==6,"Limites de confirmação");
            Check(Mathf.Approximately(NacarSummonRules.RarityProbability(.12f,.14f,true),6f/7f),"Garantia Maré");
            Check(NacarSummonRules.RarityProbability(.56f,.14f,false)==0f,"Raridade inelegível");
            Check(NacarSummonRules.IndividualProbability(.3f,3,2,true)==0f,"Recrutado excluído");
            Check(Mathf.Approximately(NacarSummonRules.IndividualProbability(.3f,3,2,false),.15f),"Inédito");
            Check(Mathf.Approximately(NacarSummonRules.IndividualProbability(.3f,3,0,true),.1f),"Duplicatas");
            Check(NacarSummonRules.IndividualProbability(.3f,0,0,false)==0f,"Pool vazio");
            Check(Mathf.Approximately(NacarSummonRules.RelicSlotProbability(.3f,1f,3),.1f),"Relíquia por espaço");
            Check(NacarSummonRules.RelicSlotProbability(.3f,0f,3)==0f,"Peso vazio");
            Check(NacarSummonRules.RelicSlotProbability(.3f,1f,0)==0f,"Espaço vazio");
            Debug.Log("NACAR_SUMMON_CHECKS_PASSED "+checks);
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
