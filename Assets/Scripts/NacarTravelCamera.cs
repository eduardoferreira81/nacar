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

    // Heading follows the curve even when a route bends sideways.
    public static Vector3 TravelHeading(Vector3 displacement, float bend, float progress)
    {
        float t=Mathf.Clamp01(progress);
        Vector3 tangent=displacement*(6f*t*(1f-t)) +
            Vector3.right*(Mathf.PI*bend*Mathf.Cos(t*Mathf.PI));
        tangent.y=0f;
        if(tangent.sqrMagnitude<.0001f) { tangent=displacement; tangent.y=0f; }
        return tangent.sqrMagnitude>.0001f?tangent.normalized:Vector3.zero;
    }

    // Estimate distance along the same curve so steps remain consistent on short and long routes.
    public static float TravelDistance(Vector3 displacement, float bend, float progress)
    {
        float t=Mathf.Clamp01(progress), distance=0f;
        Vector3 previous=Vector3.zero;
        const int samples=12;
        for(int i=1;i<=samples;i++)
        {
            Vector3 point=RouteOffset(displacement,bend,t*i/samples);
            distance+=Vector3.Distance(previous,point);
            previous=point;
        }
        return distance;
    }

    public static Vector3 Position(Vector3 start, Vector3 right, Vector3 displacement, float bend, float progress)
    {
        float t = Mathf.Clamp01(progress);
        float arc = Mathf.Sin(t * Mathf.PI);
        float strength = Mathf.Clamp01(displacement.magnitude / 6f);
        return start + RouteOffset(displacement, bend, t) +
               (Vector3.up * .45f - right * .20f - Vector3.forward * .35f) * (arc * strength);
    }

    public static Vector3 ReducedPosition(Vector3 start,Vector3 displacement,float bend,float progress)
    {
        return start+RouteOffset(displacement,bend,progress);
    }

    // Lead the view into the next area, then settle back on the formation.
    public static Quaternion Rotation(Quaternion encounterRotation, Vector3 displacement, float bend, float progress)
    {
        float t = Mathf.Clamp01(progress);
        if (t <= 0f || t >= 1f || displacement.sqrMagnitude < .0001f) return encounterRotation;
        float lateralTangent = displacement.x * (6f * t * (1f - t)) +
                               bend * Mathf.PI * Mathf.Cos(t * Mathf.PI);
        float envelope = Mathf.Sin(t * Mathf.PI);
        float yaw = Mathf.Clamp(lateralTangent * 2.5f, -6f, 6f) * envelope;
        float pitch = -1.5f * envelope * Mathf.Clamp01(displacement.magnitude / 4f);
        Quaternion turn = Quaternion.AngleAxis(yaw, Vector3.up) * encounterRotation * Quaternion.AngleAxis(pitch, Vector3.right);
        Vector3 forward = turn * Vector3.forward;
        Vector3 route = displacement;
        route.y = 0f;
        if (route.sqrMagnitude < .0001f) return turn;
        // The virtual focus is ahead of the moving group. Its distance is fixed so
        // long routes cannot produce an abrupt pan near the end of the move.
        float lead = Mathf.Min(route.magnitude * .16f, 1.15f) * envelope;
        Vector3 aim = forward * 14f + route.normalized * lead;
        return Quaternion.LookRotation(aim, Vector3.up);
    }
}
