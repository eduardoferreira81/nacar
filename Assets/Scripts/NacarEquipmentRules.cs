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

    public const int MaxUpgrade=5;
    // Locked pieces remain equipable and upgradeable, but cannot be dismantled.
    public static string EncodeLocked(int id,string name,string rarity,Piece piece,int owner,int level,bool locked)
    { return EncodeUpgraded(id,name,rarity,piece,owner,level)+(locked?":1":":0"); }

    public static bool TryDecodeLocked(string entry,out string name,out string rarity,out Piece piece,out int owner,out int level,out bool locked)
    {
        locked=false;
        if(entry!=null)
        {
            string[] fields=entry.Split(':');
            if(fields.Length==10)
            {
                if(fields[9]!="0" && fields[9]!="1") { name=rarity=null; piece=default(Piece); owner=level=0; return false; }
                locked=fields[9]=="1";
                entry=string.Join(":",fields.Take(9).ToArray());
            }
        }
        return TryDecodeUpgraded(entry,out name,out rarity,out piece,out owner,out level);
    }
    // Salvage returns a fraction of the box price plus part of invested upgrades.
    public static int SalvageValue(string rarity,int upgrade)
    {
        int tier=rarity=="Aurora"?3:rarity=="Maré"?2:rarity=="Cardume"?1:rarity=="Vela"?0:-1;
        if(tier<0 || upgrade<0 || upgrade>MaxUpgrade) return 0;
        int invested=0;
        for(int i=0;i<upgrade;i++) invested+=UpgradeCost(i);
        return 20+15*tier+invested/4;
    }

    public static bool CanSalvage(string slot,int owner)
    {
        return owner==-1 && (slot=="Lente" || slot=="Casco" || slot=="Selo");
    }
    public static int UpgradeCost(int level)
    {
        return level>=0 && level<MaxUpgrade?40*(level+1):0;
    }

    public static Piece Upgrade(Piece piece,int level)
    {
        if(UpgradeCost(level)==0 || piece.slot=="Legado") return piece;
        if(piece.attack>0) piece.attack+=Math.Max(1,(int)Math.Ceiling(piece.attack*.15));
        if(piece.health>0) piece.health+=Math.Max(2,(int)Math.Ceiling(piece.health*.15));
        return piece;
    }

    public static string EncodeUpgraded(int id,string name,string rarity,Piece piece,int owner,int level)
    {
        return Encode(id,name,rarity,piece.attack,piece.health,piece.slot,owner,piece.speed)+":"+level.ToString(CultureInfo.InvariantCulture);
    }

    public static bool TryDecodeUpgraded(string entry,out string name,out string rarity,out Piece piece,out int owner,out int level)
    {
        name=rarity=null;piece=default(Piece);owner=level=0;
        if(string.IsNullOrEmpty(entry)) return false;
        string[] fields=entry.Split(':');
        if(fields.Length==9)
        {
            if(!int.TryParse(fields[8],NumberStyles.Integer,CultureInfo.InvariantCulture,out level) || level<0 || level>MaxUpgrade) return false;
            entry=string.Join(":",fields.Take(8).ToArray());
        }
        if(!TryDecode(entry,out name,out rarity,out int attack,out int health,out string slot,out owner,out int speed)) return false;
        piece=new Piece{slot=slot,rarity=rarity,attack=attack,health=health,speed=speed};
        return true;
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
