using UnityEngine;

public static class NacarAttackPose
{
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
