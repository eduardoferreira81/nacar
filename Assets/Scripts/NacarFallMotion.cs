using UnityEngine;

public static class NacarFallMotion
{
    public const float Duration=.55f;

    public static Quaternion Rotation(Vector3 direction,float progress)
    {
        direction.y=0f;
        if(direction.sqrMagnitude<.0001f) direction=Vector3.forward;
        Vector3 axis=Vector3.Cross(Vector3.up,direction.normalized);
        float t=Mathf.Clamp01(progress);
        float angle=82f*Mathf.SmoothStep(0f,1f,t);
        return Quaternion.AngleAxis(angle,axis);
    }

    public static float Drop(float progress)
    {
        return Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.82f,1f,progress));
    }
}
