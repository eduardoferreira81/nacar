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

    public static bool CanUseBattleShortcut(bool battle,bool modal,bool automatic,bool enemy,bool resolving,bool ended,bool editing)
    {
        return battle && !modal && !automatic && !enemy && !resolving && !ended && !editing;
    }

    public static int NextLivingTarget(int current,int[] health)
    {
        if(health==null || health.Length==0) return -1;
        for(int step=1;step<=health.Length;step++)
        {
            int index=((current>=0 && current<health.Length?current:-1)+step)%health.Length;
            if(health[index]>0) return index;
        }
        return -1;
    }
}
