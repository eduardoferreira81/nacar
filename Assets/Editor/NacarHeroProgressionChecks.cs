using System;
using UnityEditor;
using UnityEngine;

public static class NacarHeroProgressionChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(NacarHeroProgression.LevelCap(0)!=10 || NacarHeroProgression.LevelCap(99)!=60)
                throw new Exception("Limites de Rumo.");
            for(int rank=1;rank<=NacarHeroProgression.MaxRank;rank++)
            {
                int cap=NacarHeroProgression.LevelCap(rank);
                for(int level=1;level<cap;level++)
                {
                    if(NacarHeroProgression.HealthGrowth(level+1,rank,0)-NacarHeroProgression.HealthGrowth(level,rank,0)!=8 ||
                       NacarHeroProgression.AttackGrowth(level+1,rank,0)-NacarHeroProgression.AttackGrowth(level,rank,0)!=2)
                        throw new Exception("Crescimento por nível.");
                }
                if(rank==NacarHeroProgression.MaxRank) continue;
                int beforeHp=NacarHeroProgression.HealthGrowth(cap,rank,0);
                int beforeAttack=NacarHeroProgression.AttackGrowth(cap,rank,0);
                if(NacarHeroProgression.HealthGrowth(1,rank+1,0)!=beforeHp+22 ||
                   NacarHeroProgression.AttackGrowth(1,rank+1,0)!=beforeAttack+5)
                    throw new Exception("Promoção perdeu atributos.");
            }
            if(NacarHeroProgression.HealthGrowth(5,2,2)-NacarHeroProgression.HealthGrowth(5,2,0)!=8 ||
               NacarHeroProgression.AttackGrowth(5,2,2)-NacarHeroProgression.AttackGrowth(5,2,0)!=2)
                throw new Exception("Ascensão.");
            Debug.Log("NACAR_HERO_PROGRESSION_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
