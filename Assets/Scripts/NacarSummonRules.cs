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

    // Until the first discovery, the set of exhausted rarities stays unchanged.
    public static double AtLeastOneDiscovery(int completedCalls,int count,double normalFreshWeight,double guaranteedFreshWeight)
    {
        if(count<=0) return 0;
        double none=1;
        double normal=Math.Max(0,Math.Min(1,normalFreshWeight));
        double guaranteed=Math.Max(0,Math.Min(1,guaranteedFreshWeight));
        int next=CallsUntilGuarantee(completedCalls);
        for(int draw=1;draw<=count;draw++)
            none*=1-(((draw-1)%10)+1==next?guaranteed:normal);
        return 1-none;
    }

    // Each draw either discovers one member of this rarity or becomes a duplicate.
    // Rarity hits follow independent draws with the guarantee applied at its position.
    public static double ExpectedDiscoveries(int undiscovered,int completedCalls,int count,
        double normalChance,double guaranteedChance)
    {
        if(undiscovered<=0 || count<=0) return 0;
        int cap=Math.Min(undiscovered,count);
        var probabilities=new double[cap+1];
        probabilities[0]=1;
        for(int draw=1;draw<=count;draw++)
        {
            bool guarantee=CallsUntilGuarantee(completedCalls)==((draw-1)%10)+1;
            double chance=Math.Max(0,Math.Min(1,guarantee?guaranteedChance:normalChance));
            for(int found=cap;found>=1;found--)
                probabilities[found]=found==cap
                    ?probabilities[found]+probabilities[found-1]*chance
                    :probabilities[found]*(1-chance)+probabilities[found-1]*chance;
            probabilities[0]*=1-chance;
        }
        double expected=0;
        for(int found=1;found<=cap;found++) expected+=found*probabilities[found];
        return expected;
    }
}
