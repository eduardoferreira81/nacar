using UnityEngine;

// Camera motion is evaluated from the encounter start pose to avoid accumulated drift.
public static class NacarTravelCamera
{
    public static float Duration(float distance)
    {
        return distance <= 0f ? .45f : Mathf.Clamp(.65f + distance * .25f, 1.5f, 4f);
    }

    public static Vector3 Position(Vector3 start, Vector3 right, float distance, float progress)
    {
        float t = Mathf.Clamp01(progress);
        float ease = t * t * (3f - 2f * t);
        float arc = Mathf.Sin(t * Mathf.PI);
        float strength = Mathf.Clamp01(distance / 6f);
        return start + Vector3.forward * (distance * ease) +
               (Vector3.up * .45f - right * .20f - Vector3.forward * .35f) * (arc * strength);
    }
}
