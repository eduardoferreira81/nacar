using System;
using System.Collections.Generic;
using System.Linq;

public static class NacarEquipmentRecommendation
{
    public enum Priority { Balanced, Damage, Defense, Support }

    // Keep the strongest candidate for each slot and rarity. Resonance depends
    // only on rarity, and the remaining attributes contribute additively.
    public static List<int> BestSet(IEnumerable<NacarRelicInventory.Entry> inventory,int hero,
        Func<IList<NacarRelicInventory.Entry>,double> evaluate)
    {
        var entries=inventory.Where(e=>(e.owner==-1 || e.owner==hero) &&
            NacarEquipmentRules.CanSalvage(e.slot,-1)).ToList();
        var slots=new[]{"Lente","Casco","Selo"};
        var choices=new List<List<NacarRelicInventory.Entry>>();
        foreach(string slot in slots)
        {
            var options=entries.Where(e=>e.slot==slot).GroupBy(e=>e.rarity)
                .Select(group=>group.OrderByDescending(e=>evaluate(new[]{e}))
                    .ThenByDescending(e=>e.owner==hero).ThenBy(e=>e.index).First()).ToList();
            // Empty slots are valid for incomplete inventories.
            if(options.Count==0) options.Add(new NacarRelicInventory.Entry{index=-1,slot=slot});
            choices.Add(options);
        }
        double best=double.NegativeInfinity;
        int bestKept=-1;
        List<int> result=new List<int>();
        foreach(var lens in choices[0])
        foreach(var hull in choices[1])
        foreach(var seal in choices[2])
        {
            var set=new[]{lens,hull,seal}.Where(e=>e.index>=0).ToArray();
            double score=evaluate(set);
            int kept=set.Count(e=>e.owner==hero);
            if(Better(score,best) || (Math.Abs(score-best)<=.000001 && kept>bestKept))
            { best=score; bestKept=kept; result=set.Select(e=>e.index).ToList(); }
        }
        return result;
    }

    // Compare changes as fractions of the current stats, including resonance.
    public static double Score(int attackDelta,int healthDelta,int speedDelta,int attack,int health,int speed)
    {
        return .45*attackDelta/Math.Max(1,attack)+.35*healthDelta/Math.Max(1,health)+
               .20*speedDelta/Math.Max(1,speed);
    }

    public static double Score(int attackDelta,int healthDelta,int speedDelta,int attack,int health,int speed,Priority priority)
    {
        double a=.45,h=.35,s=.20;
        switch(priority)
        {
            case Priority.Damage: a=.60; h=.25; s=.15; break;
            case Priority.Defense: a=.20; h=.60; s=.20; break;
            case Priority.Support: a=.20; h=.35; s=.45; break;
        }
        return a*attackDelta/Math.Max(1,attack)+h*healthDelta/Math.Max(1,health)+s*speedDelta/Math.Max(1,speed);
    }

    public static bool Better(double score,double best)
    {
        return score>best+0.000001;
    }
}
