public static class NacarRouteRules
{
    // Each route has its own opening and middle formation. The boss remains in wave three.
    private static readonly int[,] Openings={
        { -1,-1 }, { 0,1 }, { 1,0 }, { 1,1 }, { 0,0 }, { 1,0 }, { 0,1 }
    };
    private static readonly int[,] Middles={
        { -1,-1 }, { 1,0 }, { 0,0 }, { 1,0 }, { 0,1 }, { 1,1 }, { 0,0 }
    };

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
