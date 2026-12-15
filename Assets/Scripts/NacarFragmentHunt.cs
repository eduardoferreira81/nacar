using System;

public static class NacarFragmentHunt
{
    public static int Required(string rarity)
    {
        switch(NacarCollectionRules.RarityOrder(rarity))
        {
            case 0: return 10;
            case 1: return 15;
            case 2: return 20;
            case 3: return 30;
            default: return 0;
        }
    }

    public static int Earn(int current,int required,int victories,bool hunt)
    {
        if(required<=0) return 0;
        return (int)Math.Min(required,Math.Max(0L,current)+Math.Max(0L,victories)*(hunt?2:1));
    }

    public static bool CanRecruit(int fragments,int required,bool owned)
    {
        return !owned && required>0 && fragments>=required;
    }
}
