using System;

public static class NacarDailyClock
{
    public static int DayStamp(DateTime local)
    {
        return local.Year*10000+local.Month*100+local.Day;
    }

    // A local clock rollback must never reopen a claimed reward or shop limit.
    public static int EffectiveDay(int observed,int previous)
    {
        return Math.Max(observed,previous);
    }

    public static int Recharge(ref int energy,ref long tick,long now,int maximum,long interval)
    {
        // Purchased energy may exceed the natural regeneration ceiling.
        energy=Math.Max(0,energy);
        if(interval<=0 || maximum<=0) return 0;
        if(tick<=0) tick=now;
        if(now<tick) return 0;
        if(energy>=maximum) { tick=now; return 0; }
        long elapsed=(now-tick)/interval;
        int gained=(int)Math.Min(elapsed,(long)(maximum-energy));
        energy+=gained;
        tick+=gained*interval;
        if(energy>=maximum) tick=now;
        return gained;
    }
}
