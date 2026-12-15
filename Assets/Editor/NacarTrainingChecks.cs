using System;
using UnityEditor;
using UnityEngine;

public static class NacarTrainingChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            void Check(bool condition,string message) { if(!condition) throw new Exception(message); }
            Check(NacarTrainingRules.Available(1,0,10,79)==0 && NacarTrainingRules.Available(1,0,10,160)==2,"Saldo");
            Check(NacarTrainingRules.Available(10,0,10,9999)==0 && NacarTrainingRules.Available(9,90,10,9999)==1,"Limite");
            Check(NacarTrainingRules.Available(1,0,60,99999)==10 && NacarTrainingRules.Available(1,100,10,999)==0,"Lote");
            int level=1,xp=70;
            Check(NacarTrainingRules.Apply(ref level,ref xp,10,160,2)==90 && level==2 && xp==60,"XP em lote");
            level=9; xp=90;
            Check(NacarTrainingRules.Apply(ref level,ref xp,10,80,1)==10 && level==10 && xp==0,"XP no limite");
            level=1; xp=0;
            Check(NacarTrainingRules.Apply(ref level,ref xp,10,80,2)==0 && level==1 && xp==0,"Lote inválido alterou progresso");
            Debug.Log("NACAR_TRAINING_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
