using System;
using System.Collections.Generic;
using UnityEngine;

public static class NacarCombatRules
{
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
    public static int ScaleHealth(int health,int stage,float routeScale,float waveScale)
    {
        float chapter=1f+Mathf.Max(0,stage-1)*.075f;
        return Mathf.Max(1,Mathf.RoundToInt(health*chapter*routeScale*waveScale));
    }
    // Actor keys are nonnegative for crew and -1/-2 for enemies.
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
