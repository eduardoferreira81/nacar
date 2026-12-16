using UnityEngine;

// Shared framing for encounters, route transitions and preview renders.
public static class NacarBattleCamera
{
    public const float FieldOfView=25f;
    public const float OrthographicSize=6.5f;
    public static Vector3 Focus(float lateral,float distance)
    {
        return new Vector3(lateral,.7f,1.15f+distance);
    }

    public static Vector3 Position(float lateral,float distance)
    {
        // Step back along the same diagonal so the crew occupies less of the
        // frame while preserving the elevated three-quarter battle angle.
        return new Vector3(lateral+8.78f,8.24f,distance-15.09f);
    }

    public static void Apply(Camera camera,float lateral,float distance,bool orthographic)
    {
        camera.orthographic=orthographic;
        camera.fieldOfView=FieldOfView;
        camera.orthographicSize=OrthographicSize;
        camera.transform.position=Position(lateral,distance);
        camera.transform.LookAt(Focus(lateral,distance));
    }
}
