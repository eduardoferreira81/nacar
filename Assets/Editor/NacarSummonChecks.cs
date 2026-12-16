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
            Check(NacarSummonRules.Cost(0)==200 && NacarSummonRules.Cost(1)==1800 &&
                  NacarSummonRules.Cost(2)==120 && NacarSummonRules.Cost(3)==60 &&
                  NacarSummonRules.BundleCost<NacarSummonRules.SingleCost*NacarSummonRules.BundleSize &&
                  NacarSummonRules.EchoReward>0,"Preços e desconto do lote");
            bool rejected=false;
            try { NacarSummonRules.Cost(-1); } catch(ArgumentOutOfRangeException) { rejected=true; }
            Check(rejected,"Ação de compra inválida");
            for(int i=1;i<=100;i++) Check(NacarSummonRules.IsGuaranteed(i)==(i%10==0),"Garantia "+i);
            Check(!NacarSummonRules.IsGuaranteed(0),"Contador inicial");
            Check(NacarRevealRules.BatchDuration(0)==0f && NacarRevealRules.BatchDuration(10)>1.5f,"Duração da abertura");
            Check(NacarRevealRules.CardPhase(0,0)==0f && NacarRevealRules.CardPhase(.5f,4)==0f,"Cartas ainda fechadas");
            for(int i=0;i<10;i++)
            {
                Check(Mathf.Approximately(NacarRevealRules.CardPhase(NacarRevealRules.BatchDuration(10)+.01f,i),1f),"Carta revelada "+i);
                if(i>0) Check(NacarRevealRules.CardPhase(i*.14f,i)<.001f && NacarRevealRules.CardPhase(i*.14f,i-1)>0f,"Ordem de abertura "+i);
            }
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
            bool Near(double a,double b) { return Math.Abs(a-b)<.000001; }
            Check(Near(NacarSummonRules.AtLeastOneDiscovery(0,0,.5,.8),0),"Lote vazio");
            Check(Near(NacarSummonRules.AtLeastOneDiscovery(9,2,.2,.75),1-.25*.8),"Garantia imediata no lote");
            Check(Near(NacarSummonRules.AtLeastOneDiscovery(0,10,.2,.75),1-Math.Pow(.8,9)*.25),"Chance de inédito no lote");
            Check(Near(NacarSummonRules.AtLeastOneDiscovery(0,10,0,0),0) &&
                  Near(NacarSummonRules.AtLeastOneDiscovery(9,1,0,1),1),"Coleção completa ou garantia inédita");
            Check(Near(NacarSummonRules.ExpectedDiscoveries(0,0,10,.12,.8),0),"Sem inéditos");
            Check(Near(NacarSummonRules.ExpectedDiscoveries(1,9,1,.12,.8),.8),"Garantia imediata");
            Check(Near(NacarSummonRules.ExpectedDiscoveries(1,8,1,.12,.8),.12),"Chamada normal");
            Check(Near(NacarSummonRules.ExpectedDiscoveries(1,8,2,.12,.8),1-.88*.2),"Inédito único no lote");
            Check(Near(NacarSummonRules.ExpectedDiscoveries(10,0,10,.12,.8),9*.12+.8),"Média sem esgotamento");
            Check(Near(NacarSummonRules.ExpectedDiscoveries(2,0,10,1,1),2),"Esgotamento");
            Check(Near(NacarSummonRules.ExpectedDiscoveries(4,9,20,0,1),2),"Garantias sucessivas");
            Check(Near(NacarSummonRules.OwnedHeroInBatch(2,1,0,1,1,1),0),"Duplicata antes de esgotar inéditos");
            Check(Near(NacarSummonRules.OwnedHeroInBatch(2,1,0,2,1,1),.5),"Duplicata após descoberta no lote");
            Check(Near(NacarSummonRules.OwnedHeroInBatch(2,0,0,3,1,1),1-Math.Pow(.5,3)),"Coleção completa");
            Check(Near(NacarSummonRules.OwnedHeroInBatch(2,1,9,2,0,1),0),"Garantia única no lote");
            Check(Near(NacarSummonRules.OwnedHeroInBatch(2,1,8,2,1,1),.5),"Garantia após descoberta");
            Debug.Log("NACAR_SUMMON_CHECKS_PASSED "+checks);
            EditorApplication.Exit(0);
        }
        catch(Exception e){Debug.LogException(e);EditorApplication.Exit(1);}
    }
}
