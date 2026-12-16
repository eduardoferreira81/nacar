public static class NacarGuardRules
{
    // Guard applies before barriers and is consumed by the next damaging hit.
    public static int Damage(int incoming,bool guarding)
    { return guarding && incoming>0?(int)(((long)incoming*7+9)/10):System.Math.Max(0,incoming); }
    public static bool CanGuard(bool alive,bool guarding) { return alive && !guarding; }

    // Repeated barriers refresh the available protection up to 60% of maximum health.
    public static int WardGain(int current,int incoming,int maximumHealth)
    {
        if(incoming<=0 || maximumHealth<=0) return 0;
        int cap=WardCapacity(maximumHealth);
        return System.Math.Min(incoming,System.Math.Max(0,cap-System.Math.Max(0,current)));
    }

    public static int WardCapacity(int maximumHealth)
    { return maximumHealth<=0?0:(int)System.Math.Max(1,(long)maximumHealth*60/100); }
}
