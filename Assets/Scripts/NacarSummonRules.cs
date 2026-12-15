using System;
using System.Collections.Generic;

public static class NacarSummonRules
{
    // The pearl exchange is independent of the paid Conchas counter.
    public static bool IsGuaranteed(int completedCalls)
    {
        return completedCalls>0 && completedCalls%10==0;
    }

    public static int CallsUntilGuarantee(int completedCalls)
    {
        return 10-(Math.Max(0,completedCalls)%10);
    }

    public static int GuaranteesInBatch(int completedCalls,int count)
    {
        if(count<=0) return 0;
        return (int)(((long)Math.Max(0,completedCalls)+count)/10-Math.Max(0,completedCalls)/10);
    }

    public static int GuaranteedPosition(int completedCalls,int count)
    {
        int next=CallsUntilGuarantee(completedCalls);
        return next<=count?next:0;
    }

    public static float RarityProbability(float weight,float eligibleWeight,bool eligible)
    {
        return eligible && weight>0f && eligibleWeight>0f?weight/eligibleWeight:0f;
    }

    public static float IndividualProbability(float rarityChance,int poolCount,int undiscoveredCount,bool owned)
    {
        if(poolCount<=0 || rarityChance<=0f) return 0f;
        if(undiscoveredCount>0) return owned?0f:rarityChance/Math.Min(poolCount,undiscoveredCount);
        return rarityChance/poolCount;
    }

    public static float RelicSlotProbability(float rarityChance,float totalWeight,int slotCount)
    {
        return rarityChance>0f && totalWeight>0f && slotCount>0?rarityChance/totalWeight/slotCount:0f;
    }
}
