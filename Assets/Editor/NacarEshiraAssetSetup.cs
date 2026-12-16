using System.Linq;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

public static class NacarEshiraAssetSetup
{
    public static void PrepareNamedFromCommandLine()
    {
        try
        {
            string[] args=System.Environment.GetCommandLineArgs();
            string Value(string key)
            {
                int index=System.Array.IndexOf(args,key);
                if(index<0 || index+1>=args.Length) throw new System.ArgumentException("Argumento ausente: "+key);
                return args[index+1];
            }
            string name=Value("-nacarName"), file=Value("-nacarFile"), action=Value("-nacarAction");
            if(!System.Text.RegularExpressions.Regex.IsMatch(name,@"^[A-Z][A-Za-z0-9]*$") ||
               !System.Text.RegularExpressions.Regex.IsMatch(file,@"^[a-z0-9]+(-[a-z0-9]+)*$") ||
               (action!="Attack" && action!="Cast" && action!="Guard"))
                throw new System.ArgumentException("Identificação de personagem inválida.");
            string source="Assets/Resources/Characters/Models/"+file+"-rigged-v01.fbx";
            if(!System.IO.File.Exists(source)) throw new System.IO.FileNotFoundException("FBX ausente",source);
            if(!args.Contains("-nacarValidateOnly")) PrepareCharacterFromCommandLine(name,file,action);
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Characters/Models/"+name+"Rigged.prefab");
            if(prefab==null || prefab.GetComponentInChildren<SkinnedMeshRenderer>(true)==null ||
               prefab.GetComponentInChildren<Animator>(true)?.runtimeAnimatorController==null)
                throw new System.InvalidOperationException("Prefab rigado inválido para "+name);
            var controller=prefab.GetComponentInChildren<Animator>(true).runtimeAnimatorController as AnimatorController;
            string prefabPath="Assets/Resources/Characters/Models/"+name+"Rigged.prefab";
            if(!AssetDatabase.GetDependencies(prefabPath,true).Contains(source))
                throw new System.InvalidOperationException("Prefab não referencia o FBX informado: "+source);
            if(controller==null || !controller.parameters.Any(p=>p.name==action && p.type==AnimatorControllerParameterType.Trigger) ||
               !controller.layers[0].stateMachine.states.Any(s=>s.state.name=="Idle" && s.state.motion!=null) ||
               !controller.layers[0].stateMachine.states.Any(s=>s.state.name==action && s.state.motion!=null))
                throw new System.InvalidOperationException("Animações inválidas para "+name);
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("NACAR_NAMED_PIPELINE_COMPLETE "+name);
            EditorApplication.Exit(0);
        }
        catch(System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static void PrepareTalvenFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Talven","talven","Attack");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("TALVEN_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static void PrepareSairaFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Saira","saira","Guard");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("SAIRA_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
    public static void PrepareSpiralKeeperFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("SpiralKeeper","spiral-keeper","Attack");
            Debug.Log("SPIRAL_KEEPER_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    public static void PrepareStormConductorFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("StormConductor","storm-conductor","Attack");
            Debug.Log("STORM_CONDUCTOR_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    public static void PrepareBrineRakerFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("BrineRaker","brine-raker","Attack");
            Debug.Log("BRINE_RAKER_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    private const string FbxPath="Assets/Resources/Characters/Models/eshira-rigged-v01.fbx";

    public static void ValidateAndBuildWindowsFromCommandLine()
    {
        NacarGameBootstrap.ValidateRosterForProduction();
        NacarProjectSetup.BuildWindowsDevelopmentWindow();
    }

    public static void PrepareNeedleMantaFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("NeedleManta","needle-manta","Attack");
            Debug.Log("NEEDLE_MANTA_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareNeedleSentinelFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("NeedleSentinel","needle-sentinel","Attack");
            Debug.Log("NEEDLE_SENTINEL_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareIonMantaFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("IonManta","ion-manta","Attack");
            Debug.Log("ION_MANTA_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareVaelariqFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Vaelariq","vaelariq","Cast");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("VAELARIQ_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareSovelFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Sovel","sovel","Attack");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("SOVEL_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareIaraFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Iara","iara","Cast");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("IARA_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareRuunFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Ruun","ruun","Attack");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("RUUN_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareAmaruFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Amaru","amaru","Guard");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("AMARU_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareYoriFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Yori","yori","Cast");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("YORI_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareMaelaFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Maela","maela","Attack");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("MAELA_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareSaeluFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Saelu","saelu","Attack");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("SAELU_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareKallunFromCommandLine()
    {
        try
        {
            PrepareCharacterFromCommandLine("Kallun","kallun","Cast");
            NacarGameBootstrap.ValidateRosterForProduction();
            Debug.Log("KALLUN_PIPELINE_COMPLETE");
            EditorApplication.Exit(0);
        }
        catch(System.Exception e){Debug.LogException(e); EditorApplication.Exit(1);}
    }

    public static void PrepareBrannFromCommandLine()
    {
        PrepareCharacterFromCommandLine("Brann","brann","Attack");
    }

    public static void PrepareLioraFromCommandLine()
    {
        PrepareCharacterFromCommandLine("Liora","liora","Cast");
    }

    public static void PrepareOrunFromCommandLine()
    {
        PrepareCharacterFromCommandLine("Orun","orun","Guard");
    }

    public static void BuildOrunBatch()
    {
        try { PrepareOrunFromCommandLine(); EditorApplication.Exit(0); }
        catch(System.Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    public static void PrepareTaviFromCommandLine()
    {
        PrepareCharacterFromCommandLine("Tavi","tavi","Attack");
    }

    public static void PrepareVeyraFromCommandLine()
    {
        PrepareCharacterFromCommandLine("Veyra","veyra","Cast");
    }

    public static void PrepareEloaFromCommandLine()
    {
        PrepareCharacterFromCommandLine("Eloa","eloa","Attack");
    }

    public static void PrepareVeyraEloaFromCommandLine()
    {
        PrepareVeyraFromCommandLine();
        PrepareEloaFromCommandLine();
    }

    private static void PrepareCharacterFromCommandLine(string name,string fileName,string action)
    {
        const string folder="Assets/Resources/Characters/Models/";
        string fbx=folder+fileName+"-rigged-v01.fbx";
        string controllerPath=folder+name+".controller";
        if(AssetDatabase.LoadAssetAtPath<AnimatorController>(controllerPath)!=null ||
           AssetDatabase.LoadAssetAtPath<GameObject>(folder+name+"Rigged.prefab")!=null)
            throw new System.InvalidOperationException("Controller ou prefab já existe para "+name+". Use validação para recursos existentes.");
        AssetDatabase.ImportAsset(fbx,ImportAssetOptions.ForceUpdate);
        var importer=AssetImporter.GetAtPath(fbx) as ModelImporter;
        if(importer==null) throw new System.InvalidOperationException("FBX ausente para "+name);
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.importAnimation=true;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.optimizeGameObjects=false;
        var clips=importer.defaultClipAnimations;
        // Reject ambiguous takes before creating any controller or prefab.
        int idleCount=clips.Count(c=>c.name.IndexOf("Idle",System.StringComparison.OrdinalIgnoreCase)>=0);
        int actionCount=clips.Count(c=>c.name.IndexOf(action,System.StringComparison.OrdinalIgnoreCase)>=0);
        if(idleCount!=1 || actionCount!=1)
            throw new System.InvalidOperationException(name+" precisa de exatamente um take Idle e um "+action+
                ". Encontrados: "+idleCount+" / "+actionCount+".");
        foreach(var clip in clips)
        {
            if(clip.name.IndexOf("Idle",System.StringComparison.OrdinalIgnoreCase)>=0)
            { clip.name="Idle"; clip.loopTime=true; clip.loopPose=true; }
            else if(clip.name.IndexOf(action,System.StringComparison.OrdinalIgnoreCase)>=0)
            { clip.name=action; clip.loopTime=false; clip.loopPose=false; }
        }
        importer.clipAnimations=clips;
        importer.SaveAndReimport();
        var motions=AssetDatabase.LoadAllAssetsAtPath(fbx).OfType<AnimationClip>()
            .Where(clip=>!clip.name.StartsWith("__preview__",System.StringComparison.Ordinal)).ToArray();
        var idleClip=motions.FirstOrDefault(clip=>clip.name=="Idle");
        var attackClip=motions.FirstOrDefault(clip=>clip.name==action);
        if(idleClip==null || attackClip==null) throw new System.InvalidOperationException(name+" precisa de Idle e "+action);
        var controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter(action,AnimatorControllerParameterType.Trigger);
        var machine=controller.layers[0].stateMachine;
        var idle=machine.AddState("Idle"); idle.motion=idleClip; machine.defaultState=idle;
        var attack=machine.AddState(action); attack.motion=attackClip;
        var forward=idle.AddTransition(attack); forward.hasExitTime=false; forward.duration=.08f;
        forward.AddCondition(AnimatorConditionMode.If,0,action);
        var back=attack.AddTransition(idle); back.hasExitTime=true; back.exitTime=.92f; back.duration=.13f;
        var root=PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(fbx)) as GameObject;
        if(root==null) throw new System.InvalidOperationException("Não foi possível instanciar "+name);
        try
        {
            var animator=root.GetComponentInChildren<Animator>(true);
            if(animator==null) animator=root.AddComponent<Animator>();
            animator.runtimeAnimatorController=controller; animator.applyRootMotion=false;
            animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            PrefabUtility.SaveAsPrefabAsset(root,folder+name+"Rigged.prefab");
        }
        finally { Object.DestroyImmediate(root); }
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log(name.ToUpperInvariant()+"_PREFAB_READY");
    }

    public static void BuildEshiraPipelineFromCommandLine()
    {
        PrepareEshiraCharacterFromCommandLine();
        NacarRegionalArenaPreview.RenderForPipeline();
        NacarGameBootstrap.ValidateRosterForProduction();
        Debug.Log("ESHIRA_PIPELINE_COMPLETE");
    }

    public static void BuildNemiPipelineFromCommandLine()
    {
        PrepareNemiCharacterFromCommandLine();
        NacarRegionalArenaPreview.RenderForPipeline();
        NacarGameBootstrap.ValidateRosterForProduction();
        Debug.Log("NEMI_PIPELINE_COMPLETE");
    }

    public static void BuildSalineGuardianPipelineFromCommandLine()
    {
        PrepareSalineGuardianFromCommandLine();
        NacarRegionalArenaPreview.RenderForPipeline();
        NacarGameBootstrap.ValidateRosterForProduction();
        Debug.Log("SALINE_GUARDIAN_PIPELINE_COMPLETE");
    }

    public static void PrepareSalineGuardianFromCommandLine()
    {
        const string fbxPath="Assets/Resources/Characters/Models/saline-guardian-rigged-v01.fbx";
        AssetDatabase.ImportAsset(fbxPath,ImportAssetOptions.ForceUpdate);
        var importer=AssetImporter.GetAtPath(fbxPath) as ModelImporter;
        if(importer==null) throw new System.InvalidOperationException("ModelImporter ausente para "+fbxPath);
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.importAnimation=true;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.optimizeGameObjects=false;
        var clips=importer.defaultClipAnimations;
        foreach(var clip in clips)
        {
            if(clip.name.IndexOf("Idle",System.StringComparison.OrdinalIgnoreCase)>=0)
            {
                clip.name="Idle"; clip.loopTime=true; clip.loopPose=true;
            }
            else if(clip.name.IndexOf("Attack",System.StringComparison.OrdinalIgnoreCase)>=0)
            {
                clip.name="Attack"; clip.loopTime=false; clip.loopPose=false;
            }
        }
        importer.clipAnimations=clips;
        importer.SaveAndReimport();

        var importedClips=AssetDatabase.LoadAllAssetsAtPath(fbxPath).OfType<AnimationClip>()
            .Where(clip=>!clip.name.StartsWith("__preview__",System.StringComparison.Ordinal)).ToArray();
        var idleClip=importedClips.FirstOrDefault(clip=>clip.name.IndexOf("Idle",System.StringComparison.OrdinalIgnoreCase)>=0);
        var attackClip=importedClips.FirstOrDefault(clip=>clip.name.IndexOf("Attack",System.StringComparison.OrdinalIgnoreCase)>=0);
        if(idleClip==null || attackClip==null) throw new System.InvalidOperationException("FBX do Guardião de Sal precisa conter Idle e Attack.");

        const string controllerPath="Assets/Resources/Characters/Models/SalineGuardian.controller";
        AssetDatabase.DeleteAsset(controllerPath);
        var controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("Attack",AnimatorControllerParameterType.Trigger);
        var machine=controller.layers[0].stateMachine;
        var idle=machine.AddState("Idle",new Vector3(230,45)); idle.motion=idleClip; machine.defaultState=idle;
        var attack=machine.AddState("Attack",new Vector3(450,45)); attack.motion=attackClip;
        var toAttack=idle.AddTransition(attack); toAttack.hasExitTime=false; toAttack.duration=.08f;
        toAttack.AddCondition(AnimatorConditionMode.If,0,"Attack");
        var toIdle=attack.AddTransition(idle); toIdle.hasExitTime=true; toIdle.exitTime=.92f; toIdle.duration=.13f;

        GameObject importedRoot=AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
        GameObject instance=PrefabUtility.InstantiatePrefab(importedRoot) as GameObject;
        if(instance==null) throw new System.InvalidOperationException("Não foi possível instanciar o FBX do Guardião de Sal.");
        try
        {
            var animator=instance.GetComponentInChildren<Animator>(true);
            if(animator==null) animator=instance.AddComponent<Animator>();
            animator.runtimeAnimatorController=controller; animator.applyRootMotion=false;
            animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            PrefabUtility.SaveAsPrefabAsset(instance,"Assets/Resources/Characters/Models/SalineGuardianRigged.prefab");
        }
        finally { Object.DestroyImmediate(instance); }
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("SALINE_GUARDIAN_PREFAB_READY avatar="+
            (importedRoot.GetComponentInChildren<Animator>(true)?.avatar!=null)+
            " mesh="+importedRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length+
            " idleLoop="+importer.clipAnimations.First(clip=>clip.name=="Idle").loopTime);
    }

    public static void PrepareNemiCharacterFromCommandLine()
    {
        const string fbxPath="Assets/Resources/Characters/Models/nemi-rigged-v01.fbx";
        AssetDatabase.ImportAsset(fbxPath,ImportAssetOptions.ForceUpdate);
        var importer=AssetImporter.GetAtPath(fbxPath) as ModelImporter;
        if(importer==null) throw new System.InvalidOperationException("ModelImporter ausente para "+fbxPath);
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.importAnimation=true;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.optimizeGameObjects=false;
        var clips=importer.defaultClipAnimations;
        foreach(var clip in clips)
        {
            if(clip.name.IndexOf("Idle",System.StringComparison.OrdinalIgnoreCase)>=0)
            {
                clip.name="Idle"; clip.loopTime=true; clip.loopPose=true;
            }
            else if(clip.name.IndexOf("Cast",System.StringComparison.OrdinalIgnoreCase)>=0)
            {
                clip.name="Cast"; clip.loopTime=false; clip.loopPose=false;
            }
        }
        importer.clipAnimations=clips;
        importer.SaveAndReimport();

        var importedClips=AssetDatabase.LoadAllAssetsAtPath(fbxPath).OfType<AnimationClip>()
            .Where(clip=>!clip.name.StartsWith("__preview__",System.StringComparison.Ordinal)).ToArray();
        var idleClip=importedClips.FirstOrDefault(clip=>clip.name.IndexOf("Idle",System.StringComparison.OrdinalIgnoreCase)>=0);
        var castClip=importedClips.FirstOrDefault(clip=>clip.name.IndexOf("Cast",System.StringComparison.OrdinalIgnoreCase)>=0);
        if(idleClip==null || castClip==null) throw new System.InvalidOperationException("FBX de Nemi precisa conter os clips Idle e Cast.");

        const string controllerPath="Assets/Resources/Characters/Models/Nemi.controller";
        AssetDatabase.DeleteAsset(controllerPath);
        var controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("Cast",AnimatorControllerParameterType.Trigger);
        var machine=controller.layers[0].stateMachine;
        var idle=machine.AddState("Idle",new Vector3(230,45)); idle.motion=idleClip; machine.defaultState=idle;
        var cast=machine.AddState("Cast",new Vector3(450,45)); cast.motion=castClip;
        var toCast=idle.AddTransition(cast); toCast.hasExitTime=false; toCast.duration=.12f;
        toCast.AddCondition(AnimatorConditionMode.If,0,"Cast");
        var toIdle=cast.AddTransition(idle); toIdle.hasExitTime=true; toIdle.exitTime=.92f; toIdle.duration=.16f;

        GameObject importedRoot=AssetDatabase.LoadAssetAtPath<GameObject>(fbxPath);
        GameObject instance=PrefabUtility.InstantiatePrefab(importedRoot) as GameObject;
        if(instance==null) throw new System.InvalidOperationException("Não foi possível instanciar o FBX de Nemi.");
        try
        {
            var animator=instance.GetComponentInChildren<Animator>(true);
            if(animator==null) animator=instance.AddComponent<Animator>();
            animator.runtimeAnimatorController=controller; animator.applyRootMotion=false;
            animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            PrefabUtility.SaveAsPrefabAsset(instance,"Assets/Resources/Characters/Models/NemiRigged.prefab");
        }
        finally { Object.DestroyImmediate(instance); }
        AssetDatabase.SaveAssets(); AssetDatabase.Refresh();
        Debug.Log("NEMI_PREFAB_READY avatar="+(importedRoot.GetComponentInChildren<Animator>(true)?.avatar!=null)+
            " mesh="+importedRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length+
            " idleLoop="+importer.clipAnimations.First(clip=>clip.name=="Idle").loopTime);
    }

    public static void InspectFbxFromCommandLine()
    {
        AssetDatabase.ImportAsset(FbxPath,ImportAssetOptions.ForceUpdate);
        var importer=AssetImporter.GetAtPath(FbxPath) as ModelImporter;
        if(importer==null) throw new System.InvalidOperationException("ModelImporter ausente para "+FbxPath);
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.importAnimation=true;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.optimizeGameObjects=false;
        importer.SaveAndReimport();
        foreach(var clip in importer.defaultClipAnimations)
            Debug.Log("ESHIRA_IMPORT_CLIP "+clip.name+" "+clip.firstFrame+"-"+clip.lastFrame+" loop="+clip.loopTime);
        foreach(var clip in AssetDatabase.LoadAllAssetsAtPath(FbxPath).OfType<AnimationClip>())
            Debug.Log("ESHIRA_ANIMATION_SUBASSET "+clip.name+" length="+clip.length+" legacy="+clip.legacy);
        GameObject root=AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        if(root==null) throw new System.InvalidOperationException("FBX não importou GameObject raiz.");
        Debug.Log("ESHIRA_IMPORTED_ROOT "+root.name+" descendants="+root.GetComponentsInChildren<Transform>(true).Length+" renderers="+root.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length+" animators="+root.GetComponentsInChildren<Animator>(true).Length);
    }

    public static void PrepareEshiraCharacterFromCommandLine()
    {
        AssetDatabase.ImportAsset(FbxPath,ImportAssetOptions.ForceUpdate);
        var importer=AssetImporter.GetAtPath(FbxPath) as ModelImporter;
        if(importer==null) throw new System.InvalidOperationException("ModelImporter ausente para "+FbxPath);
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.importAnimation=true;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.optimizeGameObjects=false;
        var clips=importer.defaultClipAnimations;
        foreach(var clip in clips)
        {
            if(clip.name.IndexOf("Idle",System.StringComparison.OrdinalIgnoreCase)>=0)
            {
                clip.name="Idle";
                clip.loopTime=true;
                clip.loopPose=true;
            }
            else if(clip.name.IndexOf("Cast",System.StringComparison.OrdinalIgnoreCase)>=0)
            {
                clip.name="Cast";
                clip.loopTime=false;
                clip.loopPose=false;
            }
        }
        importer.clipAnimations=clips;
        importer.SaveAndReimport();

        var importedClips=AssetDatabase.LoadAllAssetsAtPath(FbxPath).OfType<AnimationClip>()
            .Where(clip=>!clip.name.StartsWith("__preview__",System.StringComparison.Ordinal))
            .ToArray();
        var idleClip=importedClips.FirstOrDefault(clip=>clip.name.IndexOf("Idle",System.StringComparison.OrdinalIgnoreCase)>=0);
        var castClip=importedClips.FirstOrDefault(clip=>clip.name.IndexOf("Cast",System.StringComparison.OrdinalIgnoreCase)>=0);
        if(idleClip==null || castClip==null) throw new System.InvalidOperationException("FBX precisa conter os clips Idle e Cast.");

        const string controllerPath="Assets/Resources/Characters/Models/Eshira.controller";
        AssetDatabase.DeleteAsset(controllerPath);
        var controller=AnimatorController.CreateAnimatorControllerAtPath(controllerPath);
        controller.AddParameter("Cast",AnimatorControllerParameterType.Trigger);
        var machine=controller.layers[0].stateMachine;
        var idle=machine.AddState("Idle",new Vector3(230,45));
        idle.motion=idleClip;
        machine.defaultState=idle;
        var cast=machine.AddState("Cast",new Vector3(450,45));
        cast.motion=castClip;
        var toCast=idle.AddTransition(cast);
        toCast.hasExitTime=false;
        toCast.duration=.12f;
        toCast.AddCondition(AnimatorConditionMode.If,0,"Cast");
        var toIdle=cast.AddTransition(idle);
        toIdle.hasExitTime=true;
        toIdle.exitTime=.92f;
        toIdle.duration=.16f;

        GameObject importedRoot=AssetDatabase.LoadAssetAtPath<GameObject>(FbxPath);
        GameObject instance=PrefabUtility.InstantiatePrefab(importedRoot) as GameObject;
        if(instance==null) throw new System.InvalidOperationException("Não foi possível instanciar o FBX importado.");
        try
        {
            var animator=instance.GetComponentInChildren<Animator>(true);
            if(animator==null) animator=instance.AddComponent<Animator>();
            animator.runtimeAnimatorController=controller;
            animator.applyRootMotion=false;
            animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
            const string prefabPath="Assets/Resources/Characters/Models/EshiraRigged.prefab";
            PrefabUtility.SaveAsPrefabAsset(instance,prefabPath);
        }
        finally { Object.DestroyImmediate(instance); }
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("ESHIRA_PREFAB_READY idle="+idleClip.name+" cast="+castClip.name+" loop="+importer.clipAnimations.First(clip=>clip.name=="Idle").loopTime+" mesh="+importedRoot.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length);
    }
}
