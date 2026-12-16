using UnityEngine;

public static class NacarStrikeMotion
{
    public const float ImpactDelay=.12f;

    // The moving segment exposes only the part of the path already travelled.
    public static Vector2 WakeInterval(float elapsed)
    {
        float head=Mathf.Clamp01(elapsed/ImpactDelay);
        return new Vector2(Mathf.Max(0f,head-.48f),head);
    }

    public static Vector3 GroundDirection(Vector3 from,Vector3 to,bool enemy)
    {
        Vector3 direction=to-from;
        direction.y=0f;
        return direction.sqrMagnitude>.0001f?direction.normalized:(enemy?Vector3.back:Vector3.forward);
    }

    public enum Style { Slash, Arc, Pulse, Spiral, Fracture }
    public static Style ForProfile(string profile,bool charged)
    {
        if(!charged) return Style.Slash;
        switch(profile)
        {
            case "drag-strike": case "tempo-strike": return Style.Pulse;
            case "double-strike": case "sweep": return Style.Arc;
            case "resonance-strike": case "ward-strike": return Style.Spiral;
            case "fracture-strike": case "mark-strike": return Style.Fracture;
            default: return Style.Arc;
        }
    }

    public static Vector3 Point(Vector3 from,Vector3 to,float u,Style style)
    {
        u=Mathf.Clamp01(u);
        float envelope=Mathf.Sin(u*Mathf.PI);
        Vector3 direction=(to-from).normalized;
        Vector3 side=Vector3.Cross(direction,Vector3.up).normalized;
        Vector3 point=Vector3.Lerp(from,to,u);
        switch(style)
        {
            case Style.Arc: return point+Vector3.up*(envelope*1.05f)+side*(envelope*.34f);
            case Style.Pulse: return point+Vector3.up*(envelope*.20f);
            case Style.Spiral:
                return point+Vector3.up*(envelope*Mathf.Cos(u*Mathf.PI*4f)*.42f)+side*(envelope*Mathf.Sin(u*Mathf.PI*4f)*.55f);
            case Style.Fracture:
                return point+Vector3.up*(envelope*Mathf.Sin(u*Mathf.PI*7f)*.24f)+side*(envelope*.12f);
            default: return point+Vector3.up*(envelope*.42f);
        }
    }
}
