using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarFormationComparisonChecks
{
    public static void RunFromCommandLine()
    {
        GameObject host=null;
        try
        {
            void Expect(bool value,string message) { if(!value) throw new Exception(message); }
            var current=new List<int>{0,1,2}; var owned=new List<int>{0,1,2,3};
            var replaced=NacarFormationComparison.Replace(current,3,1,owned);
            Expect(replaced.SequenceEqual(new[]{0,3,2}) && current.SequenceEqual(new[]{0,1,2}),"Comparação alterou a equipe.");
            Expect(NacarFormationComparison.Replace(new[]{0,1},3,2,owned).SequenceEqual(new[]{0,1,3}),"Vaga livre.");
            Expect(NacarFormationComparison.Replace(current,0,1,owned)==null && NacarFormationComparison.Replace(current,4,1,owned)==null &&
                NacarFormationComparison.Replace(current,3,3,owned)==null && NacarFormationComparison.Replace(new[]{0},3,2,owned)==null,"Entrada inválida.");
            host=new GameObject("Formation comparison test"); host.SetActive(false);
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap); var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            type.GetMethod("LoadGame",flags).Invoke(game,null);
            var crew=(List<int>)type.GetField("crew",flags).GetValue(game);
            crew.Clear(); crew.AddRange(new[]{0,1,2});
            var roster=(Array)type.GetProperty("Roster",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
            string Faction(int id) { object h=roster.GetValue(id); return (string)h.GetType().GetField("faction").GetValue(h); }
            var actual=type.GetMethod("FactionResonancePercent",flags);
            foreach(int id in crew)
                Expect((int)actual.Invoke(game,new object[]{id})==NacarFormationComparison.FactionBonus(id,crew,Faction),"Ressonância diverge do combate.");
            Expect(NacarFormationComparison.FactionBonus(0,new[]{0,1,2},id=>"A")==8 &&
                NacarFormationComparison.FactionBonus(0,new[]{0,1,2},id=>id==0?"A":"B")==0,"Bônus de facção.");
            Debug.Log("NACAR_FORMATION_COMPARISON_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(host!=null) UnityEngine.Object.DestroyImmediate(host); }
    }
}
