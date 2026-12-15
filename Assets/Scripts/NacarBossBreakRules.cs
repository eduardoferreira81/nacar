public static class NacarBossBreakRules
{
    public static bool Interrupts(bool charged,int archetype,int remainingHealth)
    {
        return charged && archetype==2 && remainingHealth>0;
    }
}
