using System.Collections.Generic;
using System.Linq;

public static class NacarRelicInventory
{
    public struct Entry
    {
        public int index,owner,upgrade,attack,health,speed;
        public bool locked;
        public string slot,rarity;
    }

    // Only unequipped, unupgraded pieces are eligible for bulk salvage.
    public static List<int> SalvageCandidates(IEnumerable<Entry> entries,int maxRarity)
    {
        return entries.Where(e=>!e.locked && NacarEquipmentRules.CanSalvage(e.slot,e.owner) && e.upgrade==0 &&
            NacarCollectionRules.RarityOrder(e.rarity)>=0 &&
            NacarCollectionRules.RarityOrder(e.rarity)<=maxRarity &&
            NacarEquipmentRules.SalvageValue(e.rarity,e.upgrade)>0)
            .Select(e=>e.index).Distinct().OrderBy(i=>i).ToList();
    }

    // Return original indices so actions always address the underlying inventory.
    public static List<int> View(IEnumerable<Entry> entries,int filter,int order,int hero)
    {
        var query=entries.Where(e=>filter==0 || (filter==1 && e.owner==-1) ||
            (filter==2 && e.owner==hero) || (filter==3 && e.slot=="Lente") ||
            (filter==4 && e.slot=="Casco") || (filter==5 && e.slot=="Selo") || (filter==6 && e.locked));
        if(order==1) query=query.OrderByDescending(e=>NacarCollectionRules.RarityOrder(e.rarity)).ThenByDescending(e=>e.upgrade);
        else if(order==2) query=query.OrderByDescending(e=>e.upgrade).ThenByDescending(e=>e.attack+e.health+e.speed);
        else if(order==3) query=query.OrderByDescending(e=>e.speed).ThenByDescending(e=>e.attack+e.health);
        else query=query.OrderByDescending(e=>e.index);
        return query.Select(e=>e.index).ToList();
    }
}
