using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class NacarStudioStudyChecks
{
    public static void Run()
    {
        const string path="Assets/Art/Studies/BlenderStudioBase/nacar-studio-study.fbx";
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceUpdate);
        var importer=AssetImporter.GetAtPath(path) as ModelImporter;
        if(importer==null) throw new Exception("Importador FBX ausente.");
        importer.animationType=ModelImporterAnimationType.Generic;
        importer.avatarSetup=ModelImporterAvatarSetup.CreateFromThisModel;
        importer.importAnimation=true;
        importer.optimizeGameObjects=false;
        importer.SaveAndReimport();
        var root=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(root==null) throw new Exception("Modelo ausente.");
        var skins=root.GetComponentsInChildren<SkinnedMeshRenderer>(true);
        var clips=AssetDatabase.LoadAllAssetsAtPath(path).OfType<AnimationClip>()
            .Where(c=>!c.name.StartsWith("__preview__")).ToArray();
        if(skins.Length==0 || !skins.Any(s=>s.sharedMesh!=null && s.bones.Length>=15))
            throw new Exception("Skinning incompleto.");
        if(!clips.Any(c=>c.name.Contains("Idle")) || !clips.Any(c=>c.name.Contains("Cast")))
            throw new Exception("Clipes ausentes.");
        Debug.Log("NACAR_STUDIO_IMPORT_OK skins="+skins.Length+" bones="+skins[0].bones.Length+
                  " clips="+string.Join(",",clips.Select(c=>c.name)));
    }
}
