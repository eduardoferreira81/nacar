using UnityEngine;

public static class NacarRenderBudget
{
    public static int FrameRate(bool mobile,bool battery)
    {
        return mobile && battery?30:60;
    }

    public static int BurstCount(int requested,bool mobile,bool battery)
    {
        if(requested<=0) return 0;
        return mobile && battery?Mathf.Max(1,Mathf.CeilToInt(requested*.5f)):requested;
    }

    public static void Apply(bool mobile,bool battery)
    {
        Application.targetFrameRate=FrameRate(mobile,battery);
    }
}
