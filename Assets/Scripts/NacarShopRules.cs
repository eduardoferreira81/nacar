using System;

public static class NacarShopRules
{
    public const int EnergyStorageLimit=99;

    public static bool CanStoreEnergy(int current,int offered)
    {
        return offered<=0 || current>=0 && current<=EnergyStorageLimit-offered;
    }

    public static int EnergyGranted(int current,int maximum,int offered)
    {
        return Math.Max(0,Math.Min(Math.Max(0,maximum-current),Math.Max(0,offered)));
    }

    public static bool CanReceiveEnergyOnly(int current,int maximum,int offered)
    {
        return EnergyGranted(current,maximum,offered)>0;
    }
    // Eight offers fit in the existing four-bit-per-offer save field.
    public static int Count(int purchases,int offer)
    {
        return offer<0 || offer>=8?0:(int)((uint)purchases>>(offer*4))&15;
    }

    public static bool CanBuy(int purchases,int offer,int limit,int balance,int cost)
    {
        return offer>=0 && offer<8 && limit>0 && limit<=15 && cost>0 && balance>=cost && Count(purchases,offer)<limit;
    }

    public static int Record(int purchases,int offer,int limit,int balance,int cost)
    {
        if(!CanBuy(purchases,offer,limit,balance,cost)) throw new ArgumentOutOfRangeException(nameof(offer));
        uint shift=(uint)(Count(purchases,offer)+1)<<(offer*4);
        uint mask=15u<<(offer*4);
        return unchecked((int)(((uint)purchases & ~mask)|shift));
    }
}
