using UnityEngine;
using UnityEngine.Rendering;

public static class NacarRegionalLighting
{
    // Runtime-only layer reserved for battle actors. Camera renders it normally.
    public const int ActorLayer=8;

    public static void SetActorLayer(Transform root)
    {
        if(root==null) return;
        foreach(Transform item in root.GetComponentsInChildren<Transform>(true)) item.gameObject.layer=ActorLayer;
    }

    public static void ApplyActorLight(Light light,bool battle,string region)
    {
        if(light==null) return;
        light.enabled=battle;
        light.type=LightType.Directional;
        light.shadows=LightShadows.None;
        light.cullingMask=1<<ActorLayer;
        light.transform.rotation=Quaternion.Euler(32f,145f,0f);
        light.color=region=="tormentas"?new Color(.58f,.72f,1f):
            region=="agulhas"?new Color(.58f,.88f,1f):new Color(1f,.77f,.48f);
        light.intensity=.48f;
    }

    // Distance fog separates the physical horizon from the playable foreground.
    public static void Apply(Light sun,bool battle,string region)
    {
        RenderSettings.fog=false;
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.57f,.64f,.68f);
        RenderSettings.ambientIntensity=.8f;
        if(sun!=null)
        {
            sun.color=new Color(1f,.85f,.68f);
            sun.intensity=1.2f;
            sun.shadowStrength=.48f;
        }
        if(!battle) return;

        Color horizon, sunlight;
        switch(region)
        {
            case "vigilia":
                horizon=new Color(.72f,.78f,.78f); sunlight=new Color(1f,.88f,.73f); break;
            case "agulhas":
                horizon=new Color(.64f,.76f,.84f); sunlight=new Color(.84f,.91f,1f); break;
            case "tormentas":
                horizon=new Color(.53f,.61f,.75f); sunlight=new Color(.78f,.84f,1f); break;
            case "espiral":
                horizon=new Color(.72f,.74f,.77f); sunlight=new Color(1f,.87f,.69f); break;
            default: return;
        }
        // Flat ambient light preserves the authored material values in the
        // built-in gamma pipeline. Regional tint stays in sunlight and fog.
        RenderSettings.ambientLight=new Color(.57f,.64f,.68f);
        RenderSettings.ambientIntensity=.8f;
        RenderSettings.fogColor=horizon;
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogStartDistance=30f;
        RenderSettings.fogEndDistance=85f;
        RenderSettings.fog=true;
        if(sun!=null) { sun.color=sunlight; sun.intensity=1.2f; sun.shadowStrength=.55f; }
    }
}
