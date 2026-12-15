using System;

public static class NacarHeroProgression
{
    public const int LevelsPerRank=10;
    public const int MaxRank=6;

    public static int LevelCap(int rank)
    {
        return Math.Max(1,Math.Min(MaxRank,rank))*LevelsPerRank;
    }

    // Completed ranks retain their earned level growth after the displayed level resets.
    public static int GrowthSteps(int level,int rank)
    {
        rank=Math.Max(1,Math.Min(MaxRank,rank));
        level=Math.Max(1,Math.Min(LevelCap(rank),level));
        return LevelsPerRank*(rank-1)*rank/2+level-1;
    }

    public static int HealthGrowth(int level,int rank,int ascension)
    {
        return GrowthSteps(level,rank)*8+(Math.Max(1,Math.Min(MaxRank,rank))-1)*14+ascension*4;
    }

    public static int AttackGrowth(int level,int rank,int ascension)
    {
        return GrowthSteps(level,rank)*2+(Math.Max(1,Math.Min(MaxRank,rank))-1)*3+ascension;
    }
}
