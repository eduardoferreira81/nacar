using UnityEngine;

// Unity stops particle systems when their hierarchy is disabled.
public sealed class NacarAtmospherePlayback : MonoBehaviour
{
    private ParticleSystem[] emitters;

    private void OnEnable()
    {
        if(emitters==null) emitters=GetComponentsInChildren<ParticleSystem>(true);
        foreach(var emitter in emitters)
            if(emitter!=null && !emitter.isPlaying)
            {
                emitter.Simulate(5f,false,true,true);
                emitter.Play(false);
            }
    }

    private void OnDisable()
    {
        if(emitters==null) return;
        foreach(var emitter in emitters)
            if(emitter!=null) emitter.Stop(false,ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
