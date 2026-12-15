using System;

public static class NacarCampaignRewards
{
    public const int Experience=55;
    public const int ExperiencePerLevel=100;
    public const int PearlsPerStar=3;
    public const int MaxInstantBatch=5;

    public static int AvailableInstantBatch(int stage,int highestUnlocked,int total,int bestStars,int energy,int cost)
    {
        if(!CanCompleteInstantly(stage,highestUnlocked,total,bestStars,energy,cost)) return 0;
        return Math.Min(MaxInstantBatch,energy/cost);
    }

    public static bool CanCompleteBatch(int count,int stage,int highestUnlocked,int total,int bestStars,int energy,int cost)
    {
        return count>0 && count<=AvailableInstantBatch(stage,highestUnlocked,total,bestStars,energy,cost);
    }

    public static bool CanCompleteInstantly(int stage,int highestUnlocked,int total,int bestStars,int energy,int cost)
    {
        return stage>=1 && stage<=highestUnlocked && stage<=total && bestStars>=3 && cost>0 && energy>=cost;
    }

    public static int Stars(int survivors,int crewCount)
    {
        if(crewCount<=0) return 0;
        survivors=Math.Max(0,Math.Min(crewCount,survivors));
        return survivors==crewCount?3:survivors*3>=crewCount*2?2:1;
    }

    public static int NewStarPearls(int stars,int best)
    {
        return Math.Max(0,Math.Min(3,stars)-Math.Max(0,Math.Min(3,best)))*PearlsPerStar;
    }

    public static int SurvivorsForStars(int crew,int stars)
    {
        if(crew<=0 || stars<1 || stars>3) return -1;
        if(stars==3) return crew;
        if(stars==2) return (crew*2+2)/3;
        return 1;
    }

    public static string NextStarObjective(int crew,int best)
    {
        if(crew<=0 || best>=3) return "";
        int next=Math.Max(0,best)+1;
        int survivors=SurvivorsForStars(crew,next);
        int earned=Stars(survivors,crew);
        return "Próxima estrela · termine com "+survivors+"/"+crew+" navegantes vivos · +"+NewStarPearls(earned,best)+" Pérolas";
    }

    public static int UnlockNext(int highest,int stage,int total)
    {
        return Math.Min(total,Math.Max(highest,Math.Min(total,stage+1)));
    }

    public static bool RelicMilestone(int stage,int claimed)
    {
        return stage>0 && stage>claimed && stage%3==0;
    }

    public static void AddExperience(ref int level,ref int xp,int cap,int amount)
    {
        if(level>=cap) { xp=0; return; }
        xp+=amount;
        while(xp>=ExperiencePerLevel && level<cap) { xp-=ExperiencePerLevel; level++; }
        if(level>=cap) xp=0;
    }

    // XP retained after a victory, excluding progress discarded at the rank cap.
    public static int AwardExperience(ref int level,ref int xp,int cap,int amount)
    {
        int beforeLevel=level,beforeXp=xp;
        AddExperience(ref level,ref xp,cap,Math.Max(0,amount));
        return Math.Max(0,(level-beforeLevel)*ExperiencePerLevel+xp-beforeXp);
    }
}
