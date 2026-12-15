using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class NacarBlinkChecks
{
    public static void ImportVeyraEloaAndCheckFromCommandLine()
    {
        NacarEshiraAssetSetup.PrepareVeyraEloaFromCommandLine();
        RunFromCommandLine();
    }

    public static void ImportOrunAndCheckFromCommandLine()
    {
        NacarEshiraAssetSetup.PrepareOrunFromCommandLine();
        RunFromCommandLine();
    }

    public static void ImportAndCheckFromCommandLine()
    {
        NacarEshiraAssetSetup.PrepareEshiraCharacterFromCommandLine();
        NacarEshiraAssetSetup.PrepareNemiCharacterFromCommandLine();
        NacarEshiraAssetSetup.PrepareTaviFromCommandLine();
        RunFromCommandLine();
    }

    public static void RunFromCommandLine()
    {
        try
        {
            foreach(string name in new[]{"Eshira","Nemi","Tavi","Orun","Veyra","Eloa","Saira","Saelu"})
            {
                var prefab=Resources.Load<GameObject>("Characters/Models/"+name+"Rigged");
                if(prefab==null) throw new Exception("Prefab ausente: "+name);
                var animator=prefab.GetComponentInChildren<Animator>(true);
                if(animator==null || animator.runtimeAnimatorController==null) throw new Exception("Animator ausente: "+name);
                var clips=animator.runtimeAnimatorController.animationClips;
                foreach(string state in new[]{"Idle",name=="Tavi" || name=="Eloa" || name=="Saelu"?"Attack":name=="Orun" || name=="Saira"?"Guard":"Cast"})
                {
                    var clip=clips.FirstOrDefault(c=>c.name==state);
                    if(clip==null) throw new Exception("Clip ausente: "+name+"/"+state);
                    var bindings=AnimationUtility.GetCurveBindings(clip);
                    foreach(string eye in new[]{"eye.L","eye.R"})
                    {
                        var binding=bindings.FirstOrDefault(b=>b.path.EndsWith(eye,StringComparison.Ordinal) && b.propertyName.Contains("Scale.y"));
                        if(string.IsNullOrEmpty(binding.propertyName)) throw new Exception("Curva ocular ausente: "+name+"/"+state+"/"+eye);
                        var curve=AnimationUtility.GetEditorCurve(clip,binding);
                        if(curve!=null) Debug.Log("BLINK_CURVE "+name+"/"+state+"/"+eye+" start="+curve.Evaluate(0)+" min="+curve.keys.Min(k=>k.value)+" path="+binding.path+" property="+binding.propertyName);
                        if(curve==null || curve.keys.Min(k=>k.value)>.2f || curve.Evaluate(0)<.8f)
                            throw new Exception("Piscada inválida: "+name+"/"+state+"/"+eye);
                    }
                }
            }
            Debug.Log("NACAR_BLINK_CHECKS_PASSED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        EditorApplication.Exit(0);
    }
}
