using System;
using UnityEditor;
using UnityEngine;

// Shared surface maps retain the color of each region's material.
public static class NacarSurfaceMaterials
{
    const string Folder="Assets/Resources/Environments/Surfaces/";

    public static void Configure(Material material,string surface,float normalStrength)
    {
        string colorPath=Folder+surface+"-color.png", normalPath=Folder+surface+"-normal.png";
        var importer=AssetImporter.GetAtPath(normalPath) as TextureImporter;
        if(importer==null) throw new InvalidOperationException("Mapa normal ausente: "+normalPath);
        if(importer.textureType!=TextureImporterType.NormalMap)
        {
            importer.textureType=TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }
        var color=AssetDatabase.LoadAssetAtPath<Texture2D>(colorPath);
        var normal=AssetDatabase.LoadAssetAtPath<Texture2D>(normalPath);
        if(color==null || normal==null) throw new InvalidOperationException("Superfície ausente: "+surface);
        material.SetTexture("_MainTex",color);
        material.SetTexture("_BumpMap",normal);
        material.SetFloat("_BumpScale",normalStrength);
        material.EnableKeyword("_NORMALMAP");
        EditorUtility.SetDirty(material);
    }

    public static void ApplyAllFromCommandLine()
    {
        try
        {
            AssetDatabase.Refresh(ImportAssetOptions.ForceSynchronousImport);
            foreach(string surface in new[]{"brass","enamel","cloth","basalt","leather"})
            {
                var normal=AssetImporter.GetAtPath(Folder+surface+"-normal.png") as TextureImporter;
                if(normal==null) throw new InvalidOperationException("Mapa normal ausente: "+surface);
                if(normal.textureType!=TextureImporterType.NormalMap)
                {
                    normal.textureType=TextureImporterType.NormalMap;
                    normal.SaveAndReimport();
                }
                foreach(string suffix in new[]{"-color.png","-normal.png"})
                {
                    var texture=AssetImporter.GetAtPath(Folder+surface+suffix) as TextureImporter;
                    if(texture==null) throw new InvalidOperationException("Textura ausente: "+surface);
                    if(texture.anisoLevel!=4 || texture.wrapMode!=TextureWrapMode.Repeat)
                    {
                        texture.anisoLevel=4; texture.wrapMode=TextureWrapMode.Repeat;
                        texture.SaveAndReimport();
                    }
                }
            }
            void Apply(string path,string surface,float strength)
            {
                var material=AssetDatabase.LoadAssetAtPath<Material>(path);
                if(material==null) throw new InvalidOperationException("Material ausente: "+path);
                Configure(material,surface,strength);
            }
            const string vig="Assets/Art/Environments/Vigilia/Materials/vigilia-";
            Apply(vig+"agedbrass.mat","brass",.35f);
            Apply(vig+"glazednacre.mat","enamel",.32f);
            Apply(vig+"seaglass.mat","enamel",.18f);
            Apply(vig+"sailcloth.mat","cloth",.48f);
            Apply(vig+"basalt.mat","basalt",.70f);
            Apply(vig+"basaltlight.mat","basalt",.58f);
            const string ag="Assets/Art/Environments/Agulhas/Materials/agulhas-";
            Apply(ag+"brass.mat","brass",.35f); Apply(ag+"cloth.mat","cloth",.48f);
            Apply(ag+"crystal.mat","enamel",.18f); Apply(ag+"basalt.mat","basalt",.70f);
            foreach(string region in new[]{"tormentas","espiral"})
            {
                string prefix="Assets/Art/Environments/"+(region=="tormentas"?"Tormentas":"Espiral")+"/Materials/"+region+"-";
                Apply(prefix+"metal.mat","brass",.35f); Apply(prefix+"cloth.mat","cloth",.48f);
                Apply(prefix+"glass.mat","enamel",.18f); Apply(prefix+"rock.mat","basalt",.70f);
            }
            AssetDatabase.SaveAssets();
            Debug.Log("NACAR_SURFACES_READY");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
