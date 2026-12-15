using System;

public static class NacarPassiveRules
{
    public static bool Valid(string passive)
    {
        return passive=="opening" || passive=="last-stand" || passive=="fracture-hunter" ||
            passive=="critical" || passive=="field-care" || passive=="reinforced-ward" || passive=="steady";
    }

    public static int Outgoing(string passive,int damage,int hp,int maxHp,int targetHp,int targetMax,bool fractured)
    {
        if(damage<=0) return 0;
        int bonus=passive=="opening" && targetHp==targetMax?15:
            passive=="last-stand" && maxHp>0 && (long)hp*2<=maxHp?20:
            passive=="fracture-hunter" && fractured?12:0;
        return (int)Math.Round(damage*(100+bonus)/100.0,MidpointRounding.AwayFromZero);
    }

    public static int CriticalDamage(string passive,int damage)
    {
        return (int)Math.Round(Math.Max(0,damage)*(passive=="critical"?1.75:1.5),MidpointRounding.AwayFromZero);
    }

    public static int Incoming(string passive,int damage,int hp,int maxHp)
    {
        if(damage<=0) return 0;
        return passive=="steady" && maxHp>0 && (long)hp*2<=maxHp
            ?(int)(((long)damage*85+99)/100):damage;
    }

    public static int Healing(string passive,int amount,int hp,int maxHp)
    {
        if(amount<=0) return 0;
        return passive=="field-care" && maxHp>0 && (long)hp*2<=maxHp
            ?(int)Math.Min(int.MaxValue,((long)amount*120+99)/100):amount;
    }

    public static int Ward(string passive,int amount)
    {
        if(amount<=0) return 0;
        return passive=="reinforced-ward"?(int)Math.Min(int.MaxValue,((long)amount*120+99)/100):amount;
    }

    public static string Description(string passive)
    {
        switch(passive)
        {
            case "opening": return "Primeira Maré · +15% de dano contra inimigos com vida cheia.";
            case "last-stand": return "Último Fôlego · +20% de dano com metade da vida ou menos.";
            case "fracture-hunter": return "Leitura de Ruptura · +12% de dano contra alvos com Casco Rompido.";
            case "critical": return "Fio de Aurora · críticos causam 175% de dano.";
            case "field-care": return "Socorro de Campo · +20% de cura em aliados com metade da vida ou menos.";
            case "reinforced-ward": return "Trama Reforçada · +20% nas barreiras concedidas.";
            case "steady": return "Âncora Viva · recebe 15% menos dano com metade da vida ou menos.";
            default: return "";
        }
    }
}
