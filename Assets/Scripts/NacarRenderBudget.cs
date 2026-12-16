using UnityEngine;

public static class NacarRenderBudget
{
    private static bool reduced;
    private static ShadowQuality savedShadows;
    private static int savedResolution,savedCascades;

    // Preserve the platform's authored quality settings when leaving economy mode.
    public static void ApplyShadows(bool economy,ref ShadowQuality shadows,ref int resolution,ref int cascades,
        ref bool active,ref ShadowQuality previousShadows,ref int previousResolution,ref int previousCascades)
    {
        if(economy && !active)
        {
            previousShadows=shadows; previousResolution=resolution; previousCascades=cascades;
            active=true;
            if(shadows!=ShadowQuality.Disable) shadows=ShadowQuality.HardOnly;
            resolution=(int)ShadowResolution.Low;
            cascades=0;
        }
        else if(!economy && active)
        {
            shadows=previousShadows; resolution=previousResolution; cascades=previousCascades; active=false;
        }
    }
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
        var shadows=QualitySettings.shadows;
        int resolution=(int)QualitySettings.shadowResolution, cascades=QualitySettings.shadowCascades;
        ApplyShadows(mobile && battery,ref shadows,ref resolution,ref cascades,ref reduced,
            ref savedShadows,ref savedResolution,ref savedCascades);
        QualitySettings.shadows=shadows;
        QualitySettings.shadowResolution=(ShadowResolution)resolution;
        QualitySettings.shadowCascades=cascades;
    }
}
