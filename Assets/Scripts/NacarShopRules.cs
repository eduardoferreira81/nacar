using System;

public static class NacarShopRules
{
    public const int EnergyStorageLimit=99;

    public struct Grant
    {
        public int Energy,Cores,Mist,Seals;
        public Grant(int energy,int cores,int mist,int seals)
        {
            Energy=energy; Cores=cores; Mist=mist; Seals=seals;
        }
        public bool Valid => Energy>=0 && Cores>=0 && Mist>=0 && Seals>=0 &&
            (Energy>0 || Cores>0 || Mist>0 || Seals>0);
        public string Description()
        {
            var parts=new System.Collections.Generic.List<string>();
            if(Energy>0) parts.Add(Energy+" Energia");
            if(Cores>0) parts.Add(Cores+" Núcleo"+(Cores==1?"":"s")+" de Eco");
            if(Mist>0) parts.Add(Mist+" Bruma"+(Mist==1?"":"s")+" de Ascensão");
            if(Seals>0) parts.Add(Seals+" Selo"+(Seals==1?"":"s")+" de Técnica");
            return string.Join(", ",parts.ToArray());
        }
    }

    // All offers use the same delivery path, including individual resources.
    public static bool CanReceive(Grant grant,int energy,int cores,int mist,int seals)
    {
        return grant.Valid && CanStoreEnergy(energy,grant.Energy) && cores>=0 && mist>=0 && seals>=0 &&
            cores<=int.MaxValue-grant.Cores && mist<=int.MaxValue-grant.Mist && seals<=int.MaxValue-grant.Seals;
    }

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
