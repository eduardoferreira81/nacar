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
    // The strike reaches its target at the same instant as the hit effect.
    public static Vector3 Motion(float elapsed,Vector3 start,Vector3 direction)
    {
        float hit=NacarStrikeMotion.ImpactDelay;
        Vector3 wind=-direction*.18f, strike=direction*.68f;
        float anticipation=hit*.55f;
        if(elapsed<anticipation)
            return Vector3.Lerp(start,wind,Mathf.SmoothStep(0f,1f,elapsed/anticipation));
        if(elapsed<hit)
            return Vector3.Lerp(wind,strike,Mathf.SmoothStep(0f,1f,(elapsed-anticipation)/(hit-anticipation)));
        return Vector3.Lerp(strike,Vector3.zero,Mathf.SmoothStep(0f,1f,(elapsed-hit)/(Duration-hit)));
    }
    public static float Weight(float progress)
    {
        float t=Mathf.Clamp01(progress);
        float hit=NacarStrikeMotion.ImpactDelay/Duration, wind=hit*.55f;
        if(t<wind) return -Mathf.SmoothStep(0f,.48f,t/wind);
        if(t<hit) return Mathf.Lerp(-.48f,1f,Mathf.SmoothStep(0f,1f,(t-wind)/(hit-wind)));
        float recovery=hit+(1f-hit)*.42f;
        if(t<recovery) return Mathf.Lerp(1f,-.12f,Mathf.SmoothStep(0f,1f,(t-hit)/(recovery-hit)));
        return Mathf.Lerp(-.12f,0f,Mathf.SmoothStep(0f,1f,(t-recovery)/(1f-recovery)));
    }

    public static Vector3 Axis(Vector3 direction)
    {
        direction.y=0f;
        return direction.sqrMagnitude>.0001f?Vector3.Cross(Vector3.up,direction.normalized).normalized:Vector3.right;
    }
}
