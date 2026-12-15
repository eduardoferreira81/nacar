using UnityEngine;
using UnityEngine.Rendering;

// World-space motes along the edges of the route. The center stays clear for combat.
public static class NacarRegionalAtmosphere
{
    public static GameObject Build(string style, Transform parent)
    {
        var root=new GameObject("Atmosfera 3D - "+style);
        root.transform.SetParent(parent,false);
        var ownership=root.AddComponent<NacarHorizonResources>();
        Color tint;
        Vector3 drift;
        float size;
        switch(style)
        {
            case "vigilia":
                tint=new Color(.72f,.91f,.81f); drift=new Vector3(.12f,.18f,.04f); size=.065f; break;
            case "agulhas":
                tint=new Color(.39f,.82f,1f); drift=new Vector3(.07f,.24f,.05f); size=.075f; break;
            case "tormentas":
                tint=new Color(.57f,.68f,1f); drift=new Vector3(.38f,.10f,.08f); size=.055f; break;
            case "espiral":
                tint=new Color(1f,.76f,.41f); drift=new Vector3(.08f,.14f,-.03f); size=.055f; break;
            default:
                tint=new Color(.68f,.86f,.88f); drift=new Vector3(.10f,.16f,.04f); size=.06f; break;
        }

        // A soft radial alpha keeps the particles unobtrusive at phone resolutions.
        var texture=new Texture2D(32,32,TextureFormat.RGBA32,false);
        texture.name="Nácar - luz ambiente";
        texture.wrapMode=TextureWrapMode.Clamp;
        var pixels=new Color[32*32];
        for(int y=0;y<32;y++)
            for(int x=0;x<32;x++)
            {
                float r=Vector2.Distance(new Vector2((x+.5f)/16f-1f,(y+.5f)/16f-1f),Vector2.zero);
                float alpha=Mathf.Pow(Mathf.Clamp01(1f-r),2f);
                pixels[y*32+x]=new Color(1f,1f,1f,alpha);
            }
        texture.SetPixels(pixels); texture.Apply(false,true);
        var material=new Material(Resources.Load<Material>("NacarSprite"));
        material.name="Nácar - partículas ambientais";
        material.mainTexture=texture;
        ownership.owned.Add(texture); ownership.owned.Add(material);

        for(int side=-1;side<=1;side+=2)
        {
            var emitter=new GameObject("Margem "+side);
            emitter.transform.SetParent(root.transform,false);
            emitter.transform.localPosition=new Vector3(side*6.8f,2.3f,3.5f);
            var particles=emitter.AddComponent<ParticleSystem>();
            particles.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
            particles.useAutoRandomSeed=false;
            particles.randomSeed=(uint)(side<0?417:829);
            var main=particles.main;
            main.duration=8f; main.loop=true; main.playOnAwake=false;
            main.startLifetime=new ParticleSystem.MinMaxCurve(4f,8f);
            main.startSpeed=0f;
            main.startSize=new ParticleSystem.MinMaxCurve(size*.55f,size*1.55f);
            main.startColor=new ParticleSystem.MinMaxGradient(tint,new Color(tint.r,tint.g,tint.b,.65f));
            main.maxParticles=48;
            main.simulationSpace=ParticleSystemSimulationSpace.World;
            var emission=particles.emission; emission.rateOverTime=4f;
            var shape=particles.shape; shape.shapeType=ParticleSystemShapeType.Box;
            shape.scale=new Vector3(2.2f,3.2f,17f);
            var velocity=particles.velocityOverLifetime; velocity.enabled=true;
            velocity.space=ParticleSystemSimulationSpace.World;
            velocity.x=drift.x; velocity.y=drift.y; velocity.z=drift.z;
            var fade=particles.colorOverLifetime; fade.enabled=true;
            var gradient=new Gradient();
            gradient.SetKeys(new[]{new GradientColorKey(Color.white,0f),new GradientColorKey(Color.white,1f)},
                new[]{new GradientAlphaKey(0f,0f),new GradientAlphaKey(.8f,.22f),
                    new GradientAlphaKey(.65f,.72f),new GradientAlphaKey(0f,1f)});
            fade.color=gradient;
            var renderer=particles.GetComponent<ParticleSystemRenderer>();
            renderer.renderMode=ParticleSystemRenderMode.Billboard;
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            renderer.maxParticleSize=.035f;
            particles.Play();
            particles.Simulate(6f,true,false,true);
            particles.Play();
        }
        root.AddComponent<NacarAtmospherePlayback>();
        return root;
    }
}
