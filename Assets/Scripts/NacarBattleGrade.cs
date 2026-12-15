using UnityEngine;

// Applied to the world camera only. Overlay UI remains crisp.
[RequireComponent(typeof(Camera))]
public sealed class NacarBattleGrade : MonoBehaviour
{
    private Material material;
    private bool battle;
    private float warmth=1f;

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
        Graphics.Blit(source,destination,material);
    }

    private void OnDestroy()
    {
        if(material!=null)
        {
            if(Application.isPlaying) Destroy(material);
            else DestroyImmediate(material);
        }
    }
}
