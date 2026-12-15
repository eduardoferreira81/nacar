using UnityEngine;

public static class NacarImpactPose
{
    // A quick recoil followed by a smaller recovery overshoot.
    public static float Weight(float progress)
    {
        float t=Mathf.Clamp01(progress);
        if(t<.22f) return Mathf.Sin(t/.22f*Mathf.PI*.5f);
        if(t<.72f) return Mathf.Lerp(1f,-.20f,Mathf.SmoothStep(0f,1f,(t-.22f)/.5f));
        return Mathf.Lerp(-.20f,0f,Mathf.SmoothStep(0f,1f,(t-.72f)/.28f));
    }

    public static float Degrees(float weight,bool heavy)
    {
        return weight*(heavy?23f:13f);
    }

    // Rotate the torso away from the source in the horizontal plane.
    public static Vector3 RecoilAxis(Vector3 towardAttacker)
    {
        return NacarAttackPose.Axis(towardAttacker);
    }

    public static float RecoilDegrees(float weight,bool heavy)
    {
        return -Degrees(weight,heavy);
    }
}
