using UnityEditor;

public sealed class NacarBastionTextureImporter : AssetPostprocessor
{
    void OnPreprocessTexture()
    {
        if(assetPath!="Assets/Resources/Environments/Bastion/plaza-normal.png") return;
        var importer=(TextureImporter)assetImporter;
        importer.textureType=TextureImporterType.NormalMap;
        importer.convertToNormalmap=false;
        importer.wrapMode=UnityEngine.TextureWrapMode.Clamp;
    }
}
