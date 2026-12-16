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
        var mantle=EnsureTintMaterial("NemiMantle",new Color(.025f,.19f,.20f),.12f,.38f);
        var weave=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"NemiWeave.png");
        var weaveImporter=AssetImporter.GetAtPath(Folder+"NemiWeaveNormal.png") as TextureImporter;
        if(weaveImporter!=null && weaveImporter.textureType!=TextureImporterType.NormalMap)
        {
            weaveImporter.textureType=TextureImporterType.NormalMap;
            weaveImporter.SaveAndReimport();
        }
        var weaveNormal=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"NemiWeaveNormal.png");
        var ivory=EnsureTintMaterial("NemiCoatIvory",new Color(.78f,.72f,.59f),.06f,.47f);
        if(weave!=null && weaveNormal!=null)
        {
            ivory.color=Color.white;
            ivory.SetTexture("_MainTex",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"NemiCoatWeave.png"));
            ivory.SetTexture("_BumpMap",weaveNormal);
            ivory.SetFloat("_BumpScale",.45f);
            ivory.EnableKeyword("_NORMALMAP");
            mantle.color=Color.white;
            mantle.SetTexture("_MainTex",weave);
            mantle.SetTexture("_BumpMap",weaveNormal);
            mantle.SetFloat("_BumpScale",.45f);
            mantle.EnableKeyword("_NORMALMAP");
        }
        var trim=EnsureTintMaterial("NemiMantleTrim",new Color(.64f,.39f,.15f),.72f,.62f);
        var hair=EnsureTintMaterial("NemiHair",new Color(.075f,.028f,.018f),.04f,.48f);
        var strands=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"NemiStrands.png");
        var strandsImporter=AssetImporter.GetAtPath(Folder+"NemiStrandsNormal.png") as TextureImporter;
        if(strandsImporter!=null && strandsImporter.textureType!=TextureImporterType.NormalMap)
        {
            strandsImporter.textureType=TextureImporterType.NormalMap;
            strandsImporter.SaveAndReimport();
        }
        var strandsNormal=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"NemiStrandsNormal.png");
        if(strands!=null && strandsNormal!=null)
        {
            hair.color=Color.white;
            hair.SetTexture("_MainTex",strands);
            hair.SetTexture("_BumpMap",strandsNormal);
            hair.SetFloat("_BumpScale",.5f);
            hair.EnableKeyword("_NORMALMAP");
        }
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
        EnsureReaction(controller, "Guard", clips.First(c=>c.name.Contains("Guard")));
        EnsureReaction(controller, "Flinch", clips.First(c=>c.name.Contains("Flinch")));
        EditorUtility.SetDirty(controller);
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"NemiPrototype.fbx");
        var instance=UnityEngine.Object.Instantiate(source);
        try
        {
            foreach(var renderer in instance.GetComponentsInChildren<Renderer>(true))
            {
                var surface=renderer.gameObject.name.Contains("NemiEyeWhite")?EnsureTintMaterial("NemiEyeWhite",new Color(.8f,.72f,.60f),0,.55f):
                    renderer.gameObject.name.Contains("NemiIris")?EnsureTintMaterial("NemiIris",new Color(.025f,.22f,.18f),.12f,.68f):
                    renderer.gameObject.name.Contains("NemiPupil")?EnsureTintMaterial("NemiPupil",new Color(.018f,.012f,.01f),0,.6f):
                    renderer.gameObject.name.Contains("NemiEyeLight")?EnsureTintMaterial("NemiEyeLight",Color.white,0,.7f):
                    renderer.gameObject.name.Contains("NemiLid")?EnsureTintMaterial("NemiLid",new Color(.48f,.24f,.16f),0,.38f):
                    renderer.gameObject.name.Contains("NemiEnamelCuirass")?EnsureTintMaterial("NemiShellEnamel",new Color(.66f,.60f,.46f),.34f,.55f):
                    renderer.gameObject.name.Contains("NemiChartBelt")?EnsureTintMaterial("NemiChartLeather",new Color(.14f,.065f,.035f),.05f,.42f):
                    renderer.gameObject.name.Contains("NemiSurveyCases")?EnsureTintMaterial("NemiChartLeather",new Color(.14f,.065f,.035f),.05f,.42f):
                    renderer.gameObject.name.Contains("NemiBraidBrass")?trim:
                    renderer.gameObject.name.Contains("NemiShellArmorTrim")?trim:
                    renderer.gameObject.name.Contains("NemiShellArmor")?EnsureTintMaterial("NemiShellPearl",new Color(.72f,.63f,.48f),.42f,.56f):
                    (renderer.gameObject.name.Contains("NemiHair") || renderer.gameObject.name.Contains("NemiBrows"))?hair:
                    (renderer.gameObject.name.Contains("NemiMantleTrim") || renderer.gameObject.name.Contains("NemiMantleClasp"))?trim:
                    renderer.gameObject.name.Contains("NemiMantleTidecoatTrim")?trim:
                    renderer.gameObject.name.Contains("NemiMantleTidecoat")?ivory:
                    renderer.gameObject.name.Contains("NemiMantle")?mantle:mat;
                renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>surface).ToArray();
            }
            var animator=instance.GetComponentInChildren<Animator>(true);
            if(animator==null) animator=instance.AddComponent<Animator>();
            animator.runtimeAnimatorController=controller; animator.applyRootMotion=false;
            PrefabUtility.SaveAsPrefabAsset(instance,Folder+"NemiPrototype.prefab");
        }
        finally { UnityEngine.Object.DestroyImmediate(instance); }
        BuildMobile(controller);
        AssetDatabase.SaveAssets();
        Debug.Log("NEMI_PROTOTYPE_READY");
    }
    private static void BuildMobile(AnimatorController controller)
    {
        var importer=(ModelImporter)AssetImporter.GetAtPath(Folder+"NemiMobile.fbx");
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation=true; importer.materialImportMode=ModelImporterMaterialImportMode.None;
        importer.SaveAndReimport();
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"NemiMobile.fbx");
        var desktop=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"NemiPrototype.prefab");
        var materials=desktop.GetComponentsInChildren<Renderer>(true)
            .ToDictionary(r=>r.gameObject.name,r=>r.sharedMaterials);
        var instance=UnityEngine.Object.Instantiate(source);
        try
        {
            foreach(var renderer in instance.GetComponentsInChildren<Renderer>(true))
            {
                if(!materials.TryGetValue(renderer.gameObject.name,out var shared))
                    throw new InvalidOperationException("Parte móvel sem material: "+renderer.name);
                renderer.sharedMaterials=shared;
            }
            var animator=instance.GetComponentInChildren<Animator>(true);
            if(animator==null) animator=instance.AddComponent<Animator>();
            animator.runtimeAnimatorController=controller; animator.applyRootMotion=false;
            PrefabUtility.SaveAsPrefabAsset(instance,Folder+"NemiMobile.prefab");
        }
        finally { UnityEngine.Object.DestroyImmediate(instance); }
    }
    private static void EnsureReaction(AnimatorController controller,string name,AnimationClip clip)
    {
        var machine=controller.layers[0].stateMachine;
        if(!controller.parameters.Any(p=>p.name==name)) controller.AddParameter(name,AnimatorControllerParameterType.Trigger);
        var state=machine.states.Select(s=>s.state).FirstOrDefault(s=>s.name==name);
        if(state==null)
        {
            state=machine.AddState(name);
            var enter=machine.AddAnyStateTransition(state);
            enter.hasExitTime=false; enter.duration=.08f; enter.canTransitionToSelf=false;
            enter.AddCondition(AnimatorConditionMode.If,0,name);
            var leave=state.AddTransition(machine.defaultState);
            leave.hasExitTime=true; leave.exitTime=.92f; leave.duration=.12f;
        }
        state.motion=clip;
    }
    private static Material EnsureTintMaterial(string name,Color color,float metallic,float smoothness)
    {
        string path=Folder+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(material==null) { material=new Material(Shader.Find("Standard")); AssetDatabase.CreateAsset(material,path); }
        material.color=color;
        material.SetFloat("_Metallic",metallic);
        material.SetFloat("_Glossiness",smoothness);
        EditorUtility.SetDirty(material);
        return material;
    }
}
