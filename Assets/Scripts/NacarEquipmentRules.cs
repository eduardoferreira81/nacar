using System;
using System.Globalization;
using System.Collections.Generic;
using System.Linq;

public static class NacarEquipmentRules
{
    public struct Piece
    {
        public string slot,rarity;
        public int attack,health,speed;
    }

    // The same rounding and resonance rules are used by combat and previews.
    public static int WithBonus(int value,int factionPercent,int equipmentPercent)
    {
        return UnityEngine.Mathf.RoundToInt(value*(100+factionPercent+equipmentPercent)/100f);
    }

    public static int MatchingPieces(IEnumerable<Piece> pieces)
    {
        return pieces.Where(p=>p.slot!="Legado").GroupBy(p=>p.rarity)
            .Select(group=>group.Select(p=>p.slot).Distinct().Count()).DefaultIfEmpty(0).Max();
    }

    public static List<Piece> AfterEquip(IEnumerable<Piece> equipped,Piece target,bool remove)
    {
        var result=equipped.Where(p=>p.slot!=target.slot).ToList();
        if(!remove) result.Add(target);
        return result;
    }

    public static string Encode(int id,string name,string rarity,int attack,int health,string slot,int owner,int speed)
    {
        return string.Join(":",new[]{id.ToString(CultureInfo.InvariantCulture),name,rarity,
            attack.ToString(CultureInfo.InvariantCulture),health.ToString(CultureInfo.InvariantCulture),
            slot ?? "Legado",owner.ToString(CultureInfo.InvariantCulture),speed.ToString(CultureInfo.InvariantCulture)});
    }

    public static bool TryDecode(string entry,out string name,out string rarity,out int attack,
        out int health,out string slot,out int owner,out int speed)
    {
        name=rarity=slot=null; attack=health=owner=speed=0;
        if(string.IsNullOrEmpty(entry)) return false;
        string[] fields=entry.Split(':');
        if((fields.Length!=7 && fields.Length!=8) || string.IsNullOrWhiteSpace(fields[1]) ||
            !int.TryParse(fields[3],NumberStyles.Integer,CultureInfo.InvariantCulture,out attack) ||
            !int.TryParse(fields[4],NumberStyles.Integer,CultureInfo.InvariantCulture,out health) ||
            !int.TryParse(fields[6],NumberStyles.Integer,CultureInfo.InvariantCulture,out owner) ||
            attack<0 || health<0 || (attack==0 && health==0)) return false;
        if(fields.Length==8 && (!int.TryParse(fields[7],NumberStyles.Integer,CultureInfo.InvariantCulture,out speed) || speed<0 || speed>4))
            return false;
        name=fields[1]; rarity=fields[2]; slot=fields[5];
        if(slot!="Lente" && slot!="Casco" && slot!="Selo" && slot!="Legado")
            slot=attack>0 && health>0?"Selo":attack>0?"Lente":"Casco";
        return true;
    }
    // Only seals carry speed. The bonus affects initiative through HeroSpeed.
    public static int SailingSpeedBonus(int tier)
    {
        return tier<0 || tier>3?0:tier+1;
    }

    // Two pieces of one rarity grant vitality. Three also grant attack.
    public static int VitalityResonance(int matchingPieces)
    {
        return matchingPieces>=2?3:0;
    }

    public static int AttackResonance(int matchingPieces)
    {
        return matchingPieces>=3?6:0;
    }
}
