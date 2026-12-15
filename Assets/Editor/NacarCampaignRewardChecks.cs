using System;
using UnityEditor;
using UnityEngine;

public static class NacarCampaignRewardChecks
{
    private static void Check(bool condition,string message)
    {
        if(!condition) throw new InvalidOperationException(message);
    }

    public static void RunFromCommandLine()
    {
        try
        {
            for(int d=0;d<NacarCampaignDifficulty.Count;d++)
            {
                Check(NacarCampaignDifficulty.Unlocked(d,true),"Dificuldade após conclusão");
                Check(NacarCampaignDifficulty.Unlocked(d,false)==(d==0),"Bloqueio da dificuldade");
                Check(NacarCampaignDifficulty.Health(d)>=1 && NacarCampaignDifficulty.Damage(d)>=1 && NacarCampaignDifficulty.Reward(d)>=1,"Multiplicadores");
                for(int other=0;other<d;other++)
                    Check(NacarCampaignDifficulty.StarsKey(28,d)!=NacarCampaignDifficulty.StarsKey(28,other),"Estrelas independentes");
            }
            Check(!NacarCampaignDifficulty.Unlocked(3,true) && !NacarCampaignDifficulty.Unlocked(-1,true),"Dificuldade inválida");
            Check(NacarCampaignRewards.CanCompleteInstantly(3,4,28,3,3,3),"Conclusão com estrelas e energia");
            Check(!NacarCampaignRewards.CanCompleteInstantly(3,4,28,2,3,3) &&
                !NacarCampaignRewards.CanCompleteInstantly(5,4,28,3,3,3) &&
                !NacarCampaignRewards.CanCompleteInstantly(3,4,28,3,2,3) &&
                !NacarCampaignRewards.CanCompleteInstantly(0,4,28,3,3,3) &&
                !NacarCampaignRewards.CanCompleteInstantly(29,30,28,3,3,3) &&
                !NacarCampaignRewards.CanCompleteInstantly(3,4,28,3,3,0),"Proteções da conclusão instantânea");
            Check(NacarCampaignRewards.AvailableInstantBatch(3,4,28,3,20,3)==5 &&
                NacarCampaignRewards.AvailableInstantBatch(3,4,28,3,8,3)==2 &&
                NacarCampaignRewards.AvailableInstantBatch(3,4,28,2,20,3)==0,"Limite do lote");
            Check(NacarCampaignRewards.CanCompleteBatch(2,3,4,28,3,8,3) &&
                !NacarCampaignRewards.CanCompleteBatch(3,3,4,28,3,8,3) &&
                !NacarCampaignRewards.CanCompleteBatch(6,3,4,28,3,99,3) &&
                !NacarCampaignRewards.CanCompleteBatch(0,3,4,28,3,99,3) &&
                !NacarCampaignRewards.CanCompleteBatch(1,3,4,28,3,99,0),"Validação do lote");
            Check(NacarCampaignRewards.Stars(3,3)==3 && NacarCampaignRewards.Stars(2,3)==2 &&
                NacarCampaignRewards.Stars(1,3)==1 && NacarCampaignRewards.Stars(0,0)==0,"Estrelas");
            for(int crew=1;crew<=3;crew++)
            for(int stars=1;stars<=3;stars++)
            {
                int required=NacarCampaignRewards.SurvivorsForStars(crew,stars);
                Check(required>0 && NacarCampaignRewards.Stars(required,crew)>=stars &&
                    (required==1 || NacarCampaignRewards.Stars(required-1,crew)<stars),"Objetivo mínimo de sobreviventes");
            }
            Check(NacarCampaignRewards.SurvivorsForStars(0,3)==-1 &&
                NacarCampaignRewards.NextStarObjective(3,3)=="" &&
                NacarCampaignRewards.NextStarObjective(2,1).Contains("+6 Pérolas") &&
                NacarCampaignRewards.NextStarObjective(1,0).Contains("+9 Pérolas") &&
                NacarCampaignRewards.NextStarObjective(3,1).Contains("2/3"),"Próxima estrela");
            int best=0,pearls=0;
            foreach(int stars in new[]{1,1,2,1,3,3})
            {
                pearls+=NacarCampaignRewards.NewStarPearls(stars,best);
                best=Math.Max(best,stars);
            }
            Check(pearls==9 && NacarCampaignRewards.NewStarPearls(3,0)==9,"Pérolas de repetição");
            int unlocked=1,claimed=0,relies=0;
            for(int stage=1;stage<=28;stage++)
            {
                unlocked=NacarCampaignRewards.UnlockNext(unlocked,stage,28);
                Check(unlocked==Math.Min(28,stage+1),"Desbloqueio "+stage);
                if(NacarCampaignRewards.RelicMilestone(stage,claimed)) { claimed=stage; relies++; }
                Check(!NacarCampaignRewards.RelicMilestone(stage,claimed),"Relíquia duplicada");
            }
            Check(relies==9 && NacarCampaignRewards.UnlockNext(12,2,28)==12,"Repetição de fase");
            int level=1,xp=0;
            NacarCampaignRewards.AddExperience(ref level,ref xp,10,55);
            NacarCampaignRewards.AddExperience(ref level,ref xp,10,55);
            Check(level==2 && xp==10,"XP acumulada");
            level=9; xp=90;
            NacarCampaignRewards.AddExperience(ref level,ref xp,10,55);
            Check(level==10 && xp==0,"Limite de nível");
            NacarCampaignRewards.AddExperience(ref level,ref xp,10,55);
            Check(level==10 && xp==0,"XP no limite");
            level=9; xp=80;
            Check(NacarCampaignRewards.AwardExperience(ref level,ref xp,10,55)==20 && level==10 && xp==0,
                "XP retida ao atingir o limite");
            Check(NacarCampaignRewards.AwardExperience(ref level,ref xp,10,55)==0,"XP no Rumo máximo");
            level=1; xp=70;
            Check(NacarCampaignRewards.AwardExperience(ref level,ref xp,10,55)==55 && level==2 && xp==25,
                "XP retida ao subir de nível");
            Debug.Log("NACAR_CAMPAIGN_REWARD_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
