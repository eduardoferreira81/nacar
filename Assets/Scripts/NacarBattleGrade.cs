using UnityEngine;

// Applied to the world camera only. Overlay UI remains crisp.
[RequireComponent(typeof(Camera))]
public sealed class NacarBattleGrade : MonoBehaviour
{
    private Material material;
    private bool battle;
    private float warmth=1f;
    private float focusDistance=10f;
    private float focusStrength;
    private bool ownsDepth;

    // Focus is measured along the camera's view axis in world units.
    public void SetFocus(float distance,float strength)
    {
        focusDistance=Mathf.Max(.1f,distance);
        focusStrength=Mathf.Clamp01(strength);
        var camera=GetComponent<Camera>();
        if(focusStrength>0f && (camera.depthTextureMode & DepthTextureMode.Depth)==0)
        {
            camera.depthTextureMode |= DepthTextureMode.Depth;
            ownsDepth=true;
        }
        if(focusStrength<=0f && ownsDepth)
        {
            camera.depthTextureMode &= ~DepthTextureMode.Depth;
            ownsDepth=false;
        }
    }

    public void Configure(bool enabled,string region)
    {
        battle=enabled;
        warmth=region=="tormentas" || region=="agulhas"?.35f:1f;
        enabled = enabled && SystemInfo.supportsImageEffects;
        if(enabled && material==null)
        {
            var shader=Resources.Load<Shader>("NacarBattleGrade");
            if(shader!=null && shader.isSupported)
                material=new Material(shader){hideFlags=HideFlags.HideAndDontSave};
        }
        this.enabled=enabled && material!=null;
    }

    private void OnRenderImage(RenderTexture source,RenderTexture destination)
    {
        Apply(source,destination);
    }

    public void Apply(RenderTexture source,RenderTexture destination)
    {
        if(!battle || material==null) { Graphics.Blit(source,destination); return; }
        material.SetFloat("_Strength",1f);
        material.SetFloat("_Warmth",warmth);
        material.SetFloat("_FocusDistance",focusDistance);
        material.SetFloat("_FocusStrength",focusStrength);
        Graphics.Blit(source,destination,material);
    }

    private void OnDestroy()
    {
        if(ownsDepth) SetFocus(10f,0f);
        if(material!=null)
        {
            if(Application.isPlaying) Destroy(material);
            else DestroyImmediate(material);
        }
    }
}
