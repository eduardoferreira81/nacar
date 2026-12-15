public static class NacarExpeditionRules
{
    public const int MaxTier=5;
    public static float Health(int tier) { return 1f+(ClampTier(tier)-1)*.18f; }
    public static float Damage(int tier) { return 1f+(ClampTier(tier)-1)*.10f; }
    public static int Shells(int tier) { return 65+15*(ClampTier(tier)-1); }
    public static int Cores(int tier) { return ClampTier(tier); }
    public static int ClampTier(int tier) { return System.Math.Max(1,System.Math.Min(MaxTier,tier)); }
    public static bool IsUnlocked(int tier,int bestCleared)
    {
        return tier>=1 && tier<=MaxTier && tier<=bestCleared+1;
    }
}
