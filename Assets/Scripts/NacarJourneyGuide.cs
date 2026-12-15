// Contextual onboarding advances only when the player performs the relevant action.
public static class NacarJourneyGuide
{
    public const int Battle=0, Collection=1, Equipment=2, Atlas=3, Complete=4;
    public static int AfterVictory(int step) { return step==Battle?Collection:step; }
    public static int AfterCollection(int step) { return step==Collection?Equipment:step; }
    public static int AfterEquip(int step,bool equipped) { return step==Equipment && equipped?Atlas:step; }
    public static int AfterAtlas(int step) { return step==Atlas?Complete:step; }
    public static string Hint(int step)
    {
        switch(step)
        {
            case Battle: return "Inicie uma expedição para conhecer o combate.";
            case Collection: return "Abra Tripulação para conhecer seus navegantes.";
            case Equipment: return "No Arsenal, escolha uma relíquia e equipe um navegante.";
            case Atlas: return "Abra o Atlas das Correntes para escolher sua próxima rota.";
            default: return string.Empty;
        }
    }
}
