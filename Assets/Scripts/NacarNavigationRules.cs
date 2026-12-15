public static class NacarNavigationRules
{
    public static int EscapeAction(bool modal,bool settings,bool battle,bool bastion)
    {
        if(modal) return 1;
        if(settings) return 2;
        if(battle) return 3;
        return bastion?0:4;
    }

    public static bool CanChangeDisplay(bool standalone,bool editor)
    {
        return standalone && !editor;
    }
}
