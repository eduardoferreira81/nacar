public static class NacarHuntContracts
{
    public const int Count=4;
    public static bool Valid(int contract) { return contract>=0 && contract<Count; }
    public static string Name(int contract)
    {
        switch(contract)
        {
            case 1: return "Corrente rápida";
            case 2: return "Águas escassas";
            case 3: return "Cerco do arauto";
            default: return "Rota livre";
        }
    }
    public static string Description(int contract)
    {
        switch(contract)
        {
            case 1: return "Inimigos chegam com +12 de Ritmo · +30% Conchas.";
            case 2: return "Recuperação entre ondas cai de 8% para 4% · +10% Conchas e +1 Núcleo.";
            case 3: return "O arauto causa 15% mais dano na descarga · +20% Conchas.";
            default: return "Sem condições adicionais.";
        }
    }
    public static float Arrival(int contract) { return contract==1?12f:0f; }
    public static float Recovery(int contract) { return contract==2?.04f:.08f; }
    public static float BossDamage(int contract) { return contract==3?1.15f:1f; }
    public static int Shells(int tier,int contract)
    {
        int baseReward=NacarExpeditionRules.Shells(tier);
        int percent=contract==1?130:contract==2?110:contract==3?120:100;
        return (baseReward*percent+99)/100;
    }

    // Scarce waters award an extra core for sustaining the crew between waves.
    public static int Cores(int tier,int contract)
    { return NacarExpeditionRules.Cores(tier)+(contract==2?1:0); }
}
