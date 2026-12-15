using UnityEngine;

// Orbit the studio camera around the selected model without changing its rig.
public sealed class NacarShowcaseOrbit : MonoBehaviour
{
    private Vector3 center, initialDirection;
    private float distance, yaw, pitch;
    public void Initialize(Vector3 focus,Vector3 direction,float radius)
    {
        center=focus; initialDirection=direction.normalized; distance=radius;
        Apply();
    }
    public void Rotate(Vector2 delta)
    {
        yaw=Mathf.Repeat(yaw+delta.x*.35f+180f,360f)-180f;
        pitch=Mathf.Clamp(pitch-delta.y*.25f,-22f,22f);
        Apply();
    }
    private void Apply()
    {
        Vector3 right=Vector3.Cross(Vector3.up,initialDirection).normalized;
        Vector3 direction=Quaternion.AngleAxis(yaw,Vector3.up)*Quaternion.AngleAxis(pitch,right)*initialDirection;
        transform.position=center+direction*distance;
        transform.LookAt(center,Vector3.up);
    }
}