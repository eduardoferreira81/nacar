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
        if(weave!=null && weaveNormal!=null)
        {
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
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"NemiPrototype.fbx");
        var instance=UnityEngine.Object.Instantiate(source);
        try
        {
            foreach(var renderer in instance.GetComponentsInChildren<Renderer>(true))
            {
                var surface=renderer.gameObject.name.Contains("NemiHair")?hair:
                    (renderer.gameObject.name.Contains("NemiMantleTrim") || renderer.gameObject.name.Contains("NemiMantleClasp"))?trim:
                    renderer.gameObject.name.Contains("NemiMantle")?mantle:mat;
                renderer.sharedMaterials=renderer.sharedMaterials.Select(m=>surface).ToArray();
            }
            var animator=instance.GetComponentInChildren<Animator>(true);
            if(animator==null) animator=instance.AddComponent<Animator>();
            animator.runtimeAnimatorController=controller; animator.applyRootMotion=false;
            PrefabUtility.SaveAsPrefabAsset(instance,Folder+"NemiPrototype.prefab");
        }
        finally { UnityEngine.Object.DestroyImmediate(instance); }
        AssetDatabase.SaveAssets();
        Debug.Log("NEMI_PROTOTYPE_READY");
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
