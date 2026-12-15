using UnityEngine;

// Camera poses for a short introduction using the actual boss model bounds.
public static class NacarBossPresentation
{
    public const float Duration=2.6f;

    public static float Smooth(float t)
    {
        t=Mathf.Clamp01(t);
        return t*t*(3f-2f*t);
    }

    public static Vector3 ClosePosition(Bounds boss)
    {
        float radius=Mathf.Max(1f,boss.extents.magnitude);
        return boss.center+new Vector3(.48f,.14f,-1f).normalized*radius*2.1f;
    }

    public static float Letterbox(float progress)
    {
        float t=Mathf.Clamp01(progress);
        return .075f*Mathf.Min(Smooth(t/.16f),Smooth((1f-t)/.18f));
    }
}
