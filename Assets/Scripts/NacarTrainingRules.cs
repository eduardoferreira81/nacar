using System;

public static class NacarTrainingRules
{
    public const int Cost=80, Experience=45, MaxBatch=10;

    public static int WastedExperience(int level,int xp,int cap,int count)
    {
        if(level<1 || cap<level || xp<0 || xp>=NacarCampaignRewards.ExperiencePerLevel || count<=0) return 0;
        long remaining=(long)(cap-level)*NacarCampaignRewards.ExperiencePerLevel-xp;
        return (int)Math.Min(int.MaxValue,Math.Max(0L,(long)count*Experience-Math.Max(0L,remaining)));
    }

    public static int Available(int level,int xp,int cap,int currency)
    {
        if(level<1 || level>=cap || xp<0 || xp>=NacarCampaignRewards.ExperiencePerLevel || currency<Cost) return 0;
        long remaining=(long)(cap-level)*NacarCampaignRewards.ExperiencePerLevel-xp;
        int needed=(int)Math.Min(int.MaxValue,(remaining+Experience-1)/Experience);
        return Math.Min(MaxBatch,Math.Min(currency/Cost,needed));
    }

    public static int Apply(ref int level,ref int xp,int cap,int currency,int count)
    {
        if(count<1 || count>Available(level,xp,cap,currency)) return 0;
        return NacarCampaignRewards.AwardExperience(ref level,ref xp,cap,Experience*count);
    }
}
