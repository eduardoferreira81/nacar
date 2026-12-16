public static class NacarRouteRules
{
    public const int EnemySlots=3;

    // Reinforcements appear in later routes, leaving room around the regional boss.
    public static bool Reinforcement(int routeIndex,int wave)
    {
        return routeIndex>=0 && routeIndex<7 && (wave==2 && routeIndex>=3 || wave==3 && routeIndex>=2);
    }

    // Reinforcements fill the missing role in the regional formation.
    public static int ReinforcementArchetype(int region,int routeIndex,int wave,int first,int second)
    {
        if(wave==3) return 1;
        if(first==0 && second==0) return 1;
        if(first==1 && second==1) return 0;
        return (region+routeIndex+wave)%2==0?0:1;
    }

    public static float ReinforcementHealth(int region,int routeIndex,int wave)
    {
        return .82f+((region+routeIndex+wave)%3)*.06f;
    }

    // Opening initiative is applied once when a new enemy wave enters.
    public static float ArrivalTempo(int region,int routeIndex,int wave,int slot)
    {
        if(region<0 || region>3 || routeIndex<0 || routeIndex>=7 || wave<1 || wave>3 || slot<0 || slot>2) return 0f;
        if(routeIndex==0 || wave==3) return 0f;
        int pattern=(routeIndex+region*2+wave-1)%4;
        switch(pattern)
        {
            case 0: return slot==0?16f:0f;
            case 1: return slot==1?20f:0f;
            case 2: return 8f;
            default: return 0f;
        }
    }

    // Each route has its own opening and middle formation. The boss remains in wave three.
    private static readonly int[,] Openings={
        { -1,-1 }, { 0,1 }, { 1,0 }, { 1,1 }, { 0,0 }, { 1,0 }, { 0,1 }
    };
    private static readonly int[,] Middles={
        { -1,-1 }, { 1,0 }, { 0,0 }, { 1,0 }, { 0,1 }, { 1,1 }, { 0,0 }
    };

    public static int RegionalFormation(int region,int routeIndex,int wave,int slot,int regionalDefault)
    {
        if(region<=0 || region>3 || routeIndex<=0 || routeIndex>=7 || wave<1 || wave>2 || slot<0 || slot>1)
            return Formation(routeIndex,wave,slot,regionalDefault);
        int shifted=1+(routeIndex-1+region*2+(wave-1))%6;
        int value=Formation(shifted,wave,slot,regionalDefault);
        return region==2 && value>=0 && value<=1?1-value:value;
    }

    public static int Formation(int routeIndex,int wave,int slot,int regionalDefault)
    {
        if(routeIndex<0 || routeIndex>=7 || slot<0 || slot>1) return regionalDefault;
        int value=wave==1?Openings[routeIndex,slot]:wave==2?Middles[routeIndex,slot]:-1;
        return value<0?regionalDefault:value;
    }

    public static float HealthFactor(int routeIndex,int wave,int slot)
    {
        if(routeIndex<=0 || routeIndex>=7 || wave<1 || wave>3 || slot<0 || slot>1) return 1f;
        int variation=(routeIndex+wave+slot*2)%4;
        return 1f+variation*.035f;
    }
}
