public static class NacarBossEffects
{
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
            case "agulhas": return "até 8 de barreira removida";
            case "tormentas": return "+1 turno em técnicas em recarga";
            case "espiral": return "o chefe recupera até 8% da vida máxima";
            default: return "";
        }
    }
}
