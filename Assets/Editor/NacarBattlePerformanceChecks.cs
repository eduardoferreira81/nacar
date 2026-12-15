using System;
using UnityEditor;
using UnityEngine;

public static class NacarBattlePerformanceChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            void Expect(bool ok,string message) { if(!ok) throw new Exception(message); }
            var p=new NacarBattlePerformance();
            p.Damage(0,35); p.Damage(0,12); p.Heal(1,20); p.Heal(1,0);
            p.AddWard(2,0,10); p.AddWard(2,1,15); p.AddWard(0,1,8);
            p.Absorb(2,17);
            Expect(p.For(0).damage==47 && p.For(1).healing==20,"Dano ou cura incorretos.");
            Expect(p.For(0).protection==10 && p.For(1).protection==7,"Ordem das barreiras incorreta.");
            p.TrimWard(2,3);
            var restored=JsonUtility.FromJson<NacarBattlePerformance>(JsonUtility.ToJson(p));
            restored.Absorb(2,100); restored.Absorb(0,8);
            Expect(restored.For(1).protection==18 && restored.wards.Count==0,"Retomada ou absorção incorreta.");
            restored.Protect(0,4);
            Expect(restored.For(0).protection==14,"Defesa não contabilizada.");
            restored.Reset();
            Expect(restored.scores.Count==0 && restored.wards.Count==0,"Reinício incompleto.");
            Debug.Log("NACAR_BATTLE_PERFORMANCE_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
