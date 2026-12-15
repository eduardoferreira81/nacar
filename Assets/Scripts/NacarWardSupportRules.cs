public static class NacarWardSupportRules
{
    public static int CooldownAfterPulse(int cooldown)
    {
        return System.Math.Max(0,cooldown-1);
    }

    public static bool CanAccelerate(int caster,int ally,bool alive,int cooldown)
    {
        return caster!=ally && alive && cooldown>0;
    }
}
