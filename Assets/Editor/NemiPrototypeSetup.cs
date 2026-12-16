using System;
using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class NemiPrototypeSetup
{
    const string Folder="Assets/Resources/Characters/Models/NemiFinal/";
    public static void Build()
    {
        AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
        var normal=(TextureImporter)AssetImporter.GetAtPath(Folder+"NemiNormal.png");
        normal.textureType=TextureImporterType.NormalMap; normal.SaveAndReimport();
        var metal=(TextureImporter)AssetImporter.GetAtPath(Folder+"NemiMetalSmooth.png");
        metal.sRGBTexture=false; metal.SaveAndReimport();
        var importer=(ModelImporter)AssetImporter.GetAtPath(Folder+"NemiPrototype.fbx");
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation=true; importer.materialImportMode=ModelImporterMaterialImportMode.None;
        importer.SaveAndReimport();
        var clips=AssetDatabase.LoadAllAssetsAtPath(Folder+"NemiPrototype.fbx").OfType<AnimationClip>().ToArray();
        var idle=clips.First(c=>c.name.Contains("Idle"));
        var cast=clips.First(c=>c.name.Contains("Cast"));
        string matPath=Folder+"NemiSurface.mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if(mat==null) { mat=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(mat,matPath); }
        mat.SetTexture("_MainTex",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"NemiAlbedo.png"));
        mat.SetTexture("_BumpMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"NemiNormal.png"));
        mat.SetTexture("_MetallicGlossMap",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"NemiMetalSmooth.png"));
        mat.SetFloat("_Metallic",1); mat.SetFloat("_GlossMapScale",1);
        mat.EnableKeyword("_NORMALMAP"); mat.EnableKeyword("_METALLICGLOSSMAP");
        string controllerPath=Folder+"NemiPrototype.controller";
        var controller=AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath);
        if(controller==null)
        {
            controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
            controller.AddParameter("Cast",AnimatorControllerParameterType.Trigger);
            var machine=controller.layers[0].stateMachine;
            var a=machine.AddState("Idle"); a.motion=idle; machine.defaultState=a;
            var b=machine.AddState("Cast"); b.motion=cast;
            var t=a.AddTransition(b); t.hasExitTime=false; t.duration=.12f;
            t.AddCondition(AnimatorConditionMode.If,0,"Cast");
            t=b.AddTransition(a); t.hasExitTime=true; t.exitTime=.92f; t.duration=.15f;
        }
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"NemiPrototype.fbx");
        var instance=UnityEngine.Object.Instantiate(source);
        try
        {
            foreach(var renderer in instance.GetComponentsInChildren<Renderer>(true))
                renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>mat).ToArray();
            var animator=instance.GetComponentInChildren<Animator>(true);
            if(animator==null) animator=instance.AddComponent<Animator>();
            animator.runtimeAnimatorController=controller; animator.applyRootMotion=false;
            PrefabUtility.SaveAsPrefabAsset(instance,Folder+"NemiPrototype.prefab");
        }
        finally { UnityEngine.Object.DestroyImmediate(instance); }
        AssetDatabase.SaveAssets();
        Debug.Log("NEMI_PROTOTYPE_READY");
    }
}
