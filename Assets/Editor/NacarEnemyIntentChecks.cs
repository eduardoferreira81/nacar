using System;
using UnityEditor;

public static class NacarEnemyIntentChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            void Expect(bool condition,string message) { if(!condition) throw new Exception(message); }
            var A=typeof(NacarEnemyIntent.Action);
            Expect(A.IsEnum,"Ações ausentes.");
            foreach(string type in new[]{"delay","pierce","sweep"})
            {
                var expected=type=="delay"?NacarEnemyIntent.Action.Delay:type=="pierce"?NacarEnemyIntent.Action.Pierce:NacarEnemyIntent.Action.Sweep;
                Expect(NacarEnemyIntent.Decide(0,2,0,type,false,false)==expected,"Técnica regional incorreta.");
                Expect(NacarEnemyIntent.Decide(0,1,0,type,false,false)==NacarEnemyIntent.Action.Strike &&
                    NacarEnemyIntent.Decide(0,2,1,type,false,false)==NacarEnemyIntent.Action.Strike,"Recarga ou onda ignorada.");
            }
            Expect(NacarEnemyIntent.Decide(1,2,0,"pierce",false,false)==NacarEnemyIntent.Action.Scout,"Batedor.");
            Expect(NacarEnemyIntent.Decide(2,3,0,"pierce",false,false)==NacarEnemyIntent.Action.Charge &&
                NacarEnemyIntent.Decide(2,3,0,"pierce",true,true)==NacarEnemyIntent.Action.Hold &&
                NacarEnemyIntent.Decide(2,3,0,"pierce",true,false)==NacarEnemyIntent.Action.Release,"Carga do chefe.");
            int[] living={3,1,2};
            int Target(NacarEnemyIntent.Action action) => NacarEnemyIntent.Target(action,living,
                id=>id==2?.2f:1f,id=>0,id=>id==3?20:0,id=>id==1?90:0,1);
            Expect(Target(NacarEnemyIntent.Action.Delay)==1 && Target(NacarEnemyIntent.Action.Pierce)==3 &&
                Target(NacarEnemyIntent.Action.Scout)==2 && Target(NacarEnemyIntent.Action.Sweep)==-1,"Seleção de alvo.");
            Expect(NacarEnemyIntent.Target(NacarEnemyIntent.Action.Strike,new int[0],id=>1,id=>0,id=>0,id=>0,0)==-1,"Sem alvo.");
            foreach(NacarEnemyIntent.Action action in Enum.GetValues(typeof(NacarEnemyIntent.Action)))
                {
                    Expect(!string.IsNullOrEmpty(NacarEnemyIntent.Label(action)),"Rótulo ausente.");
                    Expect(!string.IsNullOrEmpty(NacarEnemyIntent.Explanation(action)),"Explicação ausente.");
                }
            UnityEngine.Debug.Log("NACAR_ENEMY_INTENT_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { UnityEngine.Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
