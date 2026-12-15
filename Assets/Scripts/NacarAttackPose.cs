using UnityEngine;

public static class NacarAttackPose
{
    public enum Style { Strike, Sweep, Bow, Cast }

    public static Style ForProfile(string profile)
    {
        switch(profile)
        {
            case "double-strike": return Style.Bow;
            case "sweep": return Style.Sweep;
            case "fracture-strike": case "resonance-strike": case "mark-strike": return Style.Cast;
            default: return Style.Strike;
        }
    }

    // Positive and negative weights represent the strike and its anticipation.
    public static float Twist(Style style,float weight)
    {
        float degrees=style==Style.Sweep?34f:style==Style.Bow?-22f:style==Style.Cast?9f:17f;
        return degrees*weight;
    }

    public static float ArmDegrees(Style style,bool left)
    {
        switch(style)
        {
            case Style.Bow: return left?48f:18f;
            case Style.Sweep: return left?-22f:39f;
            case Style.Cast: return left?14f:32f;
            default: return left?-13f:25f;
        }
    }
    public const float Duration=.46f;
    public static float Weight(float progress)
    {
        float t=Mathf.Clamp01(progress);
        if(t<.20f) return -Mathf.SmoothStep(0f,.48f,t/.20f);
        if(t<.32f) return Mathf.Lerp(-.48f,1f,Mathf.SmoothStep(0f,1f,(t-.20f)/.12f));
        if(t<.57f) return Mathf.Lerp(1f,-.12f,Mathf.SmoothStep(0f,1f,(t-.32f)/.25f));
        return Mathf.Lerp(-.12f,0f,Mathf.SmoothStep(0f,1f,(t-.57f)/.43f));
    }

    public static Vector3 Axis(Vector3 direction)
    {
        direction.y=0f;
        return direction.sqrMagnitude>.0001f?Vector3.Cross(Vector3.up,direction.normalized).normalized:Vector3.right;
    }
}
