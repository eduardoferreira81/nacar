using System;
using System.Collections.Generic;
using UnityEngine;

public static class NacarCombatRules
{
    public const int HistoryLimit=24;

    public static void RecordHistory(List<string> history,string message)
    {
        if(history==null || string.IsNullOrWhiteSpace(message)) return;
        history.Add(message);
        if(history.Count>HistoryLimit) history.RemoveRange(0,history.Count-HistoryLimit);
    }

    public static int RevivalHealth(int maximum,int skillRank)
    {
        if(maximum<=0) return 0;
        return Mathf.Clamp(Mathf.RoundToInt(maximum*(.20f+.025f*(Mathf.Clamp(skillRank,1,5)-1))),1,maximum);
    }

    public const float CriticalChance=.10f;
    public static bool IsCritical(float roll)
    {
        return roll>=0f && roll<CriticalChance;
    }

    public static int CriticalDamage(int damage)
    {
        return Mathf.Max(0,Mathf.RoundToInt(damage*1.5f));
    }
    // Cooldowns advance on the owner's next turn, including extra turns from initiative.
    public static int TickCooldown(int remaining)
    {
        return Math.Max(0,remaining-1);
    }
    private static readonly string[] Affinities={"Bruma","Nácar","Aurora","Vento"};
    public static int AffinityRelation(string attacker,string defender)
    {
        int a=Array.IndexOf(Affinities,attacker),d=Array.IndexOf(Affinities,defender);
        if(a<0 || d<0 || a==d) return 0;
        int distance=(d-a+Affinities.Length)%Affinities.Length;
        return distance==1?1:distance==Affinities.Length-1?-1:0;
    }
    public static int AdjustAffinityDamage(int damage,string attacker,string defender)
    {
        int relation=AffinityRelation(attacker,defender);
        return relation>0?Mathf.RoundToInt(damage*1.2f):relation<0?Mathf.RoundToInt(damage*.85f):damage;
    }
    // Shared by the combat result and the read-only action preview.
    public static int HitDamage(int damage,string attacker,string defender,bool fractured,bool marked)
    {
        damage=AdjustAffinityDamage(damage,attacker,defender);
        if(fractured) damage=Mathf.RoundToInt(damage*1.25f);
        if(marked) damage=Mathf.RoundToInt(damage*1.4f);
        return Mathf.Max(0,damage);
    }

    // A second strike prefers the other living enemy and stops when the line is empty.
    public static int SecondStrikeTarget(int first,int[] health)
    {
        if(health==null || first<0 || first>=health.Length) return -1;
        for(int i=0;i<health.Length;i++) if(i!=first && health[i]>0) return i;
        return health[first]>0?first:-1;
    }

    // Prioritize the most endangered living ally. Stable ties favor more missing health.
    public static int HealingTarget(IEnumerable<int> allies,Func<int,int> health,Func<int,int> maxHealth)
    {
        int best=-1, bestHp=0, bestMax=1;
        foreach(int id in allies)
        {
            int hp=health(id), maximum=Math.Max(1,maxHealth(id));
            if(hp<=0 || hp>=maximum) continue;
            long ratio=(long)hp*bestMax-(long)bestHp*maximum;
            if(best<0 || ratio<0 || (ratio==0 && (maximum-hp>bestMax-bestHp ||
                (maximum-hp==bestMax-bestHp && id<best))))
            { best=id; bestHp=hp; bestMax=maximum; }
        }
        return best;
    }

    // Scouts spend their quick strike to disrupt the most exposed living ally.
    public static int ScoutTarget(IList<int> living,Func<int,float> healthFraction,
        Func<int,int> affinity,Func<int,int> ward)
    {
        return SelectEnemyTarget(living,healthFraction,affinity,ward,1);
    }

    public static float DelayInitiative(float meter,float delay)
    {
        return Mathf.Max(0f,meter-Mathf.Max(0f,delay));
    }
    public static int ScaleHealth(int health,int stage,float routeScale,float waveScale)
    {
        float chapter=1f+Mathf.Max(0,stage-1)*.075f;
        return Mathf.Max(1,Mathf.RoundToInt(health*chapter*routeScale*waveScale));
    }
    // Prefer exposed targets for mobile enemies, with stable ties for repeatable encounters.
    public static int SelectEnemyTarget(IList<int> living,Func<int,float> healthFraction,
        Func<int,int> affinity,Func<int,int> ward,int archetype)
    {
        if(living.Count==0) return -1;
        int best=living[0];
        float bestScore=float.NegativeInfinity;
        foreach(int id in living)
        {
            float score=0f;
            if(archetype==1)
                score=(1f-Mathf.Clamp01(healthFraction(id)))*.65f+affinity(id)*.30f-(ward(id)>0?.12f:0f);
            else if(archetype==0)
                score=affinity(id)*.25f+(ward(id)>0?.18f:0f)+(1f-Mathf.Clamp01(healthFraction(id)))*.15f;
            if(score>bestScore || (Mathf.Approximately(score,bestScore) && id<best))
            { best=id; bestScore=score; }
        }
        return best;
    }
    // Actor keys are nonnegative for crew and -1/-2 for enemies.
    public static List<int> PredictTurns(IList<int> living,Dictionary<int,float> meters,
        Func<int,int> speed,int current,int count)
    {
        var result=new List<int>();
        if(count<=0 || living.Count==0) return result;
        var projected=new Dictionary<int,float>(meters);
        if(living.Contains(current)) result.Add(current);
        while(result.Count<count)
            result.Add(AdvanceInitiative(living,projected,speed));
        return result;
    }

    public static int AdvanceInitiative(IList<int> living,Dictionary<int,float> meters,Func<int,int> speed)
    {
        if(living.Count==0) return int.MinValue;
        foreach(int actor in living) if(!meters.ContainsKey(actor)) meters[actor]=0f;
        bool ready=false;
        foreach(int actor in living) if(meters[actor]>=100f) ready=true;
        if(!ready)
        {
            float elapsed=float.PositiveInfinity;
            foreach(int actor in living)
                elapsed=Mathf.Min(elapsed,Mathf.Max(0f,100f-meters[actor])/Mathf.Max(1,speed(actor)));
            foreach(int actor in living) meters[actor]+=Mathf.Max(1,speed(actor))*elapsed;
        }
        int next=living[0];
        foreach(int actor in living)
        {
            if(meters[actor]>meters[next] ||
               (meters[actor]==meters[next] && (actor<0?1:0)<(next<0?1:0)) ||
               (meters[actor]==meters[next] && (actor<0)==(next<0) && actor<next)) next=actor;
        }
        meters[next]=Mathf.Max(0f,meters[next]-100f);
        return next;
    }
}
