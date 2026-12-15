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
        return Position(start, right, Vector3.forward * distance, 0f, progress);
    }

    public static Vector3 RouteOffset(Vector3 displacement, float bend, float progress)
    {
        float t = Mathf.Clamp01(progress);
        float ease = t * t * (3f - 2f * t);
        return displacement * ease + Vector3.right * (Mathf.Sin(t * Mathf.PI) * bend);
    }

    public static Vector3 Position(Vector3 start, Vector3 right, Vector3 displacement, float bend, float progress)
    {
        float t = Mathf.Clamp01(progress);
        float arc = Mathf.Sin(t * Mathf.PI);
        float strength = Mathf.Clamp01(displacement.magnitude / 6f);
        return start + RouteOffset(displacement, bend, t) +
               (Vector3.up * .45f - right * .20f - Vector3.forward * .35f) * (arc * strength);
    }

    // A small look-ahead reveals the route while preserving the encounter framing.
    public static Quaternion Rotation(Quaternion encounterRotation, Vector3 displacement, float bend, float progress)
    {
        float t = Mathf.Clamp01(progress);
        if (t <= 0f || t >= 1f || displacement.sqrMagnitude < .0001f) return encounterRotation;
        float lateralTangent = displacement.x * (6f * t * (1f - t)) +
                               bend * Mathf.PI * Mathf.Cos(t * Mathf.PI);
        float yaw = Mathf.Clamp(lateralTangent * 2.5f, -6f, 6f) * Mathf.Sin(t * Mathf.PI);
        float pitch = -1.5f * Mathf.Sin(t * Mathf.PI) * Mathf.Clamp01(displacement.magnitude / 4f);
        return Quaternion.AngleAxis(yaw, Vector3.up) * encounterRotation * Quaternion.AngleAxis(pitch, Vector3.right);
    }
}
