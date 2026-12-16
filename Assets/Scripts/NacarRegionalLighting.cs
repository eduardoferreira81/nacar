using UnityEngine;
using UnityEngine.Rendering;

public static class NacarRegionalLighting
{
    private static Cubemap reflection;

    // A small analytic sky supplies broad highlights to enamel and brass.
    // Shared across regions and rebuilt only when Unity releases the texture.
    private static Cubemap SkyReflection()
    {
        if(reflection!=null) return reflection;
        const int size=32;
        reflection=new Cubemap(size,TextureFormat.RGBA32,true) { name="Nacar sky reflection" };
        var faces=new[]{CubemapFace.PositiveX,CubemapFace.NegativeX,CubemapFace.PositiveY,
            CubemapFace.NegativeY,CubemapFace.PositiveZ,CubemapFace.NegativeZ};
        Vector3 sun=new Vector3(-.45f,.72f,-.35f).normalized;
        foreach(var face in faces)
        {
            var colors=new Color[size*size];
            for(int y=0;y<size;y++) for(int x=0;x<size;x++)
            {
                float u=2f*(x+.5f)/size-1f,v=2f*(y+.5f)/size-1f;
                Vector3 d;
                switch(face)
                {
                    case CubemapFace.PositiveX: d=new Vector3(1,-v,-u); break;
                    case CubemapFace.NegativeX: d=new Vector3(-1,-v,u); break;
                    case CubemapFace.PositiveY: d=new Vector3(u,1,v); break;
                    case CubemapFace.NegativeY: d=new Vector3(u,-1,-v); break;
                    case CubemapFace.PositiveZ: d=new Vector3(u,-v,1); break;
                    default: d=new Vector3(-u,-v,-1); break;
                }
                d.Normalize();
                Color c=d.y>=0 ? Color.Lerp(new Color(.76f,.80f,.77f),new Color(.25f,.48f,.65f),Mathf.Sqrt(d.y)) :
                    Color.Lerp(new Color(.76f,.80f,.77f),new Color(.24f,.25f,.26f),Mathf.Sqrt(-d.y));
                float glow=Mathf.Pow(Mathf.Max(0,Vector3.Dot(d,sun)),48f);
                colors[y*size+x]=c+new Color(.65f,.48f,.26f,0)*glow;
            }
            reflection.SetPixels(colors,face);
        }
        reflection.Apply(true,false);
        return reflection;
    }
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
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=new Color(.56f,.66f,.72f);
        RenderSettings.ambientEquatorColor=new Color(.38f,.43f,.46f);
        RenderSettings.ambientGroundColor=new Color(.22f,.24f,.25f);
        RenderSettings.ambientIntensity=.8f;
        RenderSettings.defaultReflectionMode=DefaultReflectionMode.Custom;
        RenderSettings.customReflection=SkyReflection();
        RenderSettings.reflectionIntensity=.65f;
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
        RenderSettings.fogColor=horizon;
        RenderSettings.fogMode=FogMode.Linear;
        RenderSettings.fogStartDistance=30f;
        RenderSettings.fogEndDistance=85f;
        RenderSettings.fog=true;
        if(sun!=null) { sun.color=sunlight; sun.intensity=1.2f; sun.shadowStrength=.55f; }
    }
}
