using UnityEngine;

// A camera-local sky also works in isolated preview scenes.
public static class NacarRegionalSky
{
    public static Material Create(Texture2D panorama)
    {
        var shader=Resources.Load<Shader>("NacarRegionalSky");
        if(shader==null || panorama==null) return null;
        var material=new Material(shader);
        material.name="Nácar - céu regional";
        material.SetTexture("_MainTex",panorama);
        material.SetFloat("_Yaw",-12f);
        return material;
    }

    public static void Apply(Camera camera,Material material)
    {
        if(camera==null) return;
        var sky=camera.GetComponent<Skybox>();
        if(sky==null) sky=camera.gameObject.AddComponent<Skybox>();
        sky.material=material;
        sky.enabled=material!=null;
        camera.clearFlags=material!=null?CameraClearFlags.Skybox:CameraClearFlags.SolidColor;
    }
}
