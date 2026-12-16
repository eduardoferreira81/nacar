public static class NacarBossEffects
{
    // Pressure concentrates on the strongest barrier in the Agulhas encounter.
    public static int FocusTarget(string region,System.Collections.Generic.IEnumerable<int> living,System.Func<int,int> ward,
        System.Func<int,float> healthFraction)
    {
        if(region!="agulhas" || living==null) return -1;
        int best=-1,bestWard=-1;
        float bestHealth=float.PositiveInfinity;
        foreach(int id in living)
        {
            int shield=ward(id); float hp=healthFraction(id);
            if(shield>bestWard || shield==bestWard && (hp<bestHealth || hp==bestHealth && id<best))
            { best=id; bestWard=shield; bestHealth=hp; }
        }
        return best;
    }

    public static int FocusDamage(int damage,bool focused)
    { return focused?UnityEngine.Mathf.RoundToInt(damage*1.5f):damage; }

    public static float InitiativeAfter(string region,float current)
    { return region=="vigilia"?System.Math.Max(0f,current-18f):current; }
    public static int WardAfter(string region,int ward)
    { return region=="agulhas"?System.Math.Max(0,ward-8):ward; }
    public static int CooldownAfter(string region,int cooldown)
    { return region=="tormentas" && cooldown>0?System.Math.Min(5,cooldown+1):cooldown; }
    public static int Healing(string region,int maximum,int current)
    { return region=="espiral"?System.Math.Min(System.Math.Max(0,maximum-current),System.Math.Max(1,maximum*8/100)):0; }
    public static string Description(string region)
    {
        switch(region)
        {
            case "vigilia": return "−18 de Ritmo";
            case "agulhas": return "alvo com maior barreira recebe 50% mais dano · até 8 de barreira removida";
            case "tormentas": return "+1 turno em técnicas em recarga";
            case "espiral": return "o chefe recupera até 8% da vida máxima";
            default: return "";
        }
    }
}
