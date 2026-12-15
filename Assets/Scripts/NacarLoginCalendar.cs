public static class NacarLoginCalendar
{
    public const int Days = 7;

    // Progress advances on collection, including when a player skips a day.
    public static bool CanClaim(int today, int lastClaim)
    {
        return today > 0 && today > lastClaim;
    }

    public static int RewardIndex(int claims)
    {
        return System.Math.Max(0, claims) % Days;
    }

    public static void Reward(int index, out int shells, out int pearls, out int cores, out int mist, out int seals)
    {
        shells=0; pearls=0; cores=0; mist=0; seals=0;
        switch(index)
        {
            case 0: shells=100; break;
            case 1: cores=2; break;
            case 2: pearls=12; break;
            case 3: mist=3; break;
            case 4: shells=250; break;
            case 5: seals=3; break;
            case 6: pearls=30; break;
        }
    }
}
