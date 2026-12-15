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
            case 1: return "Inimigos chegam com +12 de Ritmo.";
            case 2: return "Recuperação entre ondas cai de 8% para 4%.";
            case 3: return "O arauto causa 15% mais dano na descarga.";
            default: return "Sem condições adicionais.";
        }
    }
    public static float Arrival(int contract) { return contract==1?12f:0f; }
    public static float Recovery(int contract) { return contract==2?.04f:.08f; }
    public static float BossDamage(int contract) { return contract==3?1.15f:1f; }
    public static int Shells(int tier,int contract)
    {
        int baseReward=NacarExpeditionRules.Shells(tier);
        return Valid(contract) && contract!=0?(baseReward*120+99)/100:baseReward;
    }
}
