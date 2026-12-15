using System;
using System.Collections.Generic;
using System.Linq;

public static class NacarEnemyIntent
{
    public enum Action { Strike, Scout, Delay, Pierce, Sweep, Charge, Hold, Release }

    // The same decision is used by the turn resolver and the player-facing forecast.
    public static Action Decide(int archetype,int wave,int cooldown,string regionalSkill,bool charged,bool alliesStillToAct)
    {
        if(archetype==2 && regionalSkill!=null)
            return !charged?Action.Charge:alliesStillToAct?Action.Hold:Action.Release;
        if(wave<2 || cooldown>0) return Action.Strike;
        if(archetype==1) return Action.Scout;
        if(archetype!=0 || regionalSkill==null) return Action.Strike;
        return regionalSkill=="delay"?Action.Delay:regionalSkill=="pierce"?Action.Pierce:Action.Sweep;
    }

    public static int Target(Action action,IList<int> living,Func<int,float> health,
        Func<int,int> affinity,Func<int,int> ward,Func<int,float> meter,int archetype)
    {
        if(living==null || living.Count==0) return -1;
        switch(action)
        {
            case Action.Delay: return living.OrderByDescending(meter).ThenBy(id=>id).First();
            case Action.Pierce: return living.OrderByDescending(ward).ThenBy(id=>id).First();
            case Action.Scout: return NacarCombatRules.ScoutTarget(living,health,affinity,ward);
            case Action.Strike: return NacarCombatRules.SelectEnemyTarget(living,health,affinity,ward,archetype);
            default: return -1;
        }
    }

    public static string Label(Action action)
    {
        switch(action)
        {
            case Action.Strike: return "GOLPE";
            case Action.Scout: return "INVESTIDA · ATRASO";
            case Action.Delay: return "ATRASO DE RITMO";
            case Action.Pierce: return "PERFURA BARREIRA";
            case Action.Sweep: return "ATAQUE EM ÁREA";
            case Action.Charge: return "PREPARA DESCARGA";
            case Action.Hold: return "MANTÉM CARGA";
            case Action.Release: return "DESCARGA EM ÁREA";
            default: return "";
        }
    }
}
