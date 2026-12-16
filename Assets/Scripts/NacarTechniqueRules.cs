public static class NacarTechniqueRules
{
    // Cooldowns count the owner's turns. The final grade removes one turn.
    public static int Cooldown(int baseCooldown,int grade)
    {
        return System.Math.Max(1,baseCooldown-(grade>=5?1:0));
    }

    public static int BaseCooldown(string profile)
    {
        return profile=="revive-heal" || profile=="relay-heal" ||
            profile=="tempo-strike" || profile=="ward-strike"?3:2;
    }
}
