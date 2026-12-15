using UnityEngine;

// Shared framing for encounters, route transitions and preview renders.
public static class NacarBattleCamera
{
    public const float FieldOfView=36f;
    public const float OrthographicSize=6.5f;
    public static Vector3 Focus(float lateral,float distance)
    {
        return new Vector3(lateral,1.05f,1.15f+distance);
    }

    public static Vector3 Position(float lateral,float distance)
    {
        return new Vector3(lateral+6.1f,8.1f,distance-12.1f);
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
