using UnityEngine;

// Orbit the studio camera around the selected model without changing its rig.
public sealed class NacarShowcaseOrbit : MonoBehaviour
{
    private Vector3 center, initialDirection;
    private float distance, yaw, pitch;
    private Camera studioCamera;
    private bool dirty;
    public bool NeedsRender { get { return dirty; } }
    public void Initialize(Vector3 focus,Vector3 direction,float radius)
    {
        studioCamera=GetComponent<Camera>();
        if(studioCamera!=null) studioCamera.enabled=false;
        yaw=0f; pitch=0f;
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
        dirty=true;
    }

    private void LateUpdate()
    {
        if(!dirty || studioCamera==null || studioCamera.targetTexture==null) return;
        studioCamera.Render();
        dirty=false;
    }

    public void MarkRendered() { dirty=false; }
}
