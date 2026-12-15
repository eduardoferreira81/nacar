public static class NacarRecruitExchange
{
    // Deterministic recruitment uses the same pearls earned from stars and duplicate echoes.
    public static int Cost(string rarity)
    {
        switch(NacarCollectionRules.RarityOrder(rarity))
        {
            case 0: return 40;
            case 1: return 70;
            case 2: return 120;
            case 3: return 240;
            default: return 0;
        }
    }

    public static bool CanRecruit(string rarity,bool owned,int pearls)
    {
        int cost=Cost(rarity);
        return !owned && cost>0 && pearls>=cost;
    }

    public static bool TryRecruit(string rarity,int id,System.Collections.Generic.ICollection<int> roster,ref int pearls)
    {
        if(id<0 || roster==null || !CanRecruit(rarity,roster.Contains(id),pearls)) return false;
        roster.Add(id);
        pearls-=Cost(rarity);
        return true;
    }
}
