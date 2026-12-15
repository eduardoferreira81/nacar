public static class NacarGuardRules
{
    // Guard applies before barriers and is consumed by the next damaging hit.
    public static int Damage(int incoming,bool guarding)
    { return guarding && incoming>0?(int)(((long)incoming*7+9)/10):System.Math.Max(0,incoming); }
    public static bool CanGuard(bool alive,bool guarding) { return alive && !guarding; }
}
