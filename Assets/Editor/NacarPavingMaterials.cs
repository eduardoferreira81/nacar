using System;
using UnityEditor;
using UnityEngine;

public static class NacarPavingMaterials
{
    public static void Configure(Material material,string region)
    {
        const string folder="Assets/Resources/Environments/Paving/";
        var color=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+region+"-color.png");
        var importer=AssetImporter.GetAtPath(folder+"paving-normal.png") as TextureImporter;
        if(color==null || importer==null) throw new InvalidOperationException("Texturas de pavimentação ausentes: "+region);
        if(importer.textureType!=TextureImporterType.NormalMap)
        {
            importer.textureType=TextureImporterType.NormalMap;
            importer.SaveAndReimport();
        }
        var normal=AssetDatabase.LoadAssetAtPath<Texture2D>(folder+"paving-normal.png");
        material.color=Color.white;
        material.SetTexture("_MainTex",color);
        material.SetTexture("_BumpMap",normal);
        material.SetFloat("_BumpScale",.55f);
        material.SetFloat("_Glossiness",.38f);
        material.EnableKeyword("_NORMALMAP");
    }
}
