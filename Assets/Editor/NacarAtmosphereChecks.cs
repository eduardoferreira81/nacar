using System;
using UnityEditor;
using UnityEngine;

public static class NacarAtmosphereChecks
{
    public static void RunFromCommandLine()
    {
        GameObject parent=new GameObject("Atmosphere checks");
        try
        {
            foreach(string style in new[]{"vigilia","agulhas","tormentas","espiral"})
            {
                var root=NacarRegionalAtmosphere.Build(style,parent.transform);
                var emitters=root.GetComponentsInChildren<ParticleSystem>(true);
                if(emitters.Length!=2) throw new Exception(style+" precisa de duas margens.");
                foreach(var emitter in emitters)
                {
                    var shape=emitter.shape;
                    float inner=Mathf.Abs(emitter.transform.localPosition.x)-shape.scale.x*.5f;
                    if(inner<5f || !emitter.main.loop || emitter.main.maxParticles>48)
                        throw new Exception(style+" invade a área de combate ou excede o limite.");
                    var renderer=emitter.GetComponent<ParticleSystemRenderer>();
                    if(renderer.sharedMaterial==null || renderer.sharedMaterial.mainTexture==null)
                        throw new Exception(style+" sem material de partículas.");
                    emitter.Simulate(2f,true,true,true);
                    if(emitter.particleCount==0) throw new Exception(style+" sem partículas após simulação.");
                }
                root.SetActive(false);
                if(emitters[0].gameObject.activeInHierarchy) throw new Exception("Atmosfera oculta ainda ativa.");
                root.SetActive(true);
                var playback=root.GetComponent<NacarAtmospherePlayback>();
                if(playback==null) throw new Exception(style+" sem controle de reprodução.");
                playback.SendMessage("OnDisable");
                if(emitters[0].particleCount!=0) throw new Exception(style+" não limpou as partículas.");
                playback.SendMessage("OnEnable");
                if(!emitters[0].isPlaying || emitters[0].particleCount==0)
                    throw new Exception(style+" não retomou a atmosfera.");
            }
            Debug.Log("NACAR_ATMOSPHERE_CHECKS_PASSED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally { UnityEngine.Object.DestroyImmediate(parent); }
        EditorApplication.Exit(0);
    }
}
