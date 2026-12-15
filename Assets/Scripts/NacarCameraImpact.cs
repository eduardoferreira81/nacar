using UnityEngine;

public static class NacarCameraImpact
{
    public const float Duration=.22f;

    // Deterministic, camera-local motion leaves the framing transform untouched.
    public static Vector3 Offset(float strength,float elapsed)
    {
        if(strength<=0f || elapsed<0f || elapsed>=Duration) return Vector3.zero;
        float t=elapsed/Duration;
        float envelope=(1f-t)*(1f-t);
        return new Vector3(Mathf.Sin(t*47f),Mathf.Sin(t*61f)*.65f,0f)*
               (strength*envelope/1.193f);
    }
}
