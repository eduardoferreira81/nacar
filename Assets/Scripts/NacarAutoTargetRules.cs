using System;
using System.Collections.Generic;
using System.Linq;

public static class NacarAutoTargetRules
{
    // A charged boss is the only enemy whose attack can be interrupted.
    public static int ChargedBoss(IList<int> enemies,bool charged,Func<int,int> archetype)
    {
        if(!charged || enemies==null) return -1;
        return enemies.Where(i=>archetype(i)==2).OrderBy(i=>i).DefaultIfEmpty(-1).First();
    }

    // Estimate the next enemy turns using the same initiative simulation as the HUD.
    public static int NextEnemy(IList<int> enemies,Dictionary<int,float> meters,Func<int,int> speed)
    {
        if(enemies==null || enemies.Count==0) return -1;
        var actors=enemies.Select(i=>-i-1).ToList();
        var projected=new Dictionary<int,float>(meters);
        return -NacarCombatRules.AdvanceInitiative(actors,projected,speed)-1;
    }

    // Prefer a reliable finishing hit, then a dangerous enemy, then the strongest hit.
    public static int Finish(IList<int> enemies,Func<int,int> hp,Func<int,int> damage,Func<int,float> timeToAct)
    {
        if(enemies==null || enemies.Count==0) return -1;
        return enemies.Where(i=>hp(i)>0)
            .OrderByDescending(i=>damage(i)>=hp(i))
            .ThenBy(i=>timeToAct(i))
            .ThenByDescending(i=>Math.Min(hp(i),damage(i)))
            .ThenBy(i=>i).DefaultIfEmpty(-1).First();
    }
}
