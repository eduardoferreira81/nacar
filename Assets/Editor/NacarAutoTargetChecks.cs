using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class NacarAutoTargetChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            void Check(bool condition,string message) { if(!condition) throw new Exception(message); }
            var meters=new Dictionary<int,float>{{-1,80},{-2,20}};
            Check(NacarAutoTargetRules.NextEnemy(new[]{0,1},meters,id=>id==-1?10:50)==1,"Velocidade deve afetar o próximo turno.");
            Check(meters[-1]==80 && meters[-2]==20,"Previsão alterou medidores.");
            Check(NacarAutoTargetRules.NextEnemy(new int[0],meters,id=>10)==-1,"Sem inimigos.");
            int[] hp={30,70},damage={20,80}; float[] time={1,3};
            Check(NacarAutoTargetRules.Finish(new[]{0,1},i=>hp[i],i=>damage[i],i=>time[i])==1,"Finalização disponível.");
            damage[1]=50;
            Check(NacarAutoTargetRules.Finish(new[]{0,1},i=>hp[i],i=>damage[i],i=>time[i])==0,"Ameaça mais próxima.");
            hp[0]=0; hp[1]=0;
            Check(NacarAutoTargetRules.Finish(new[]{0,1},i=>hp[i],i=>damage[i],i=>time[i])==-1,"Alvos caídos.");
            Debug.Log("NACAR_AUTO_TARGET_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
