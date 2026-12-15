using System;
using System.Collections.Generic;

public static class NacarSupportTargetRules
{
    // A rescue technique prioritizes fallen allies until its once-per-expedition use is spent.
    public static bool IsRescue(string profile,bool rescueUsed, IEnumerable<int> allies,Func<int,int> health)
    {
        if(profile!="revive-heal" || rescueUsed) return false;
        foreach(int id in allies) if(health(id)<=0) return true;
        return false;
    }

    public static bool CanTarget(int id,bool rescue,Func<int,int> health)
    {
        return rescue?health(id)<=0:health(id)>0;
    }

    public static bool RequiresSelection(string profile)
    {
        return profile=="heal-single" || profile=="revive-heal";
    }
}
