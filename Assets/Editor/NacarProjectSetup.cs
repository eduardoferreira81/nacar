using System;
using System.IO;
using UnityEditor;
using UnityEditor.Android;
using UnityEditor.Build.Reporting;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

public static class NacarProjectSetup
{
    private const string ScenePath = "Assets/Scenes/VerticalSlice.unity";

    [MenuItem("Nácar/Preparar cena jogável")]
    public static void CreateVerticalSlice()
    {
        EnsureRuntimeMaterial();
        EnsureBackdropMaterial();
        EnsureSpriteMaterial();
        ConfigurePortraitAssets();
        ConfigureInterfacePanelFrame();
        ConfigureShellstoneTexture();
        var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
        var root = new GameObject("Nacar Game");
        root.AddComponent<NacarGameBootstrap>();

        var cameraObject = new GameObject("Main Camera");
        cameraObject.tag = "MainCamera";
        cameraObject.AddComponent<Camera>();
        cameraObject.AddComponent<AudioListener>();

        EditorSceneManager.SaveScene(scene, ScenePath);
        EditorBuildSettings.scenes = new[]
        {
            new EditorBuildSettingsScene(ScenePath, true)
        };
        AssetDatabase.SaveAssets();
        Debug.Log("Nácar: cena vertical slice criada em Assets/Scenes/VerticalSlice.unity");
    }

    [MenuItem("Nácar/Build/Windows x64")]
    public static void BuildWindows()
    {
        EnsureRuntimeMaterial();
        EnsureBackdropMaterial();
        EnsureSpriteMaterial();
        ConfigurePortraitAssets();
        ConfigureInterfacePanelFrame();
        ConfigureShellstoneTexture();
        ConfigurePlayer();
        // Keep any older player running while generating the updated build.
        BuildPlayer(BuildTarget.StandaloneWindows64, "Builds/Windows/Perspective/NacarEcos.exe");
    }

    [MenuItem("Nácar/Build/Windows x64 (Development Window)")]
    public static void BuildWindowsDevelopmentWindow()
    {
        string output=Environment.GetEnvironmentVariable("NACAR_WINDOWS_OUTPUT");
        BuildWindowsDevelopmentWindowAt(string.IsNullOrWhiteSpace(output)
            ?"Builds/Windows/Development/NacarEcos.exe":output);
    }

    [MenuItem("Nácar/Build/Windows x64 (Combat FX Preview)")]
    public static void BuildWindowsCombatFxPreviewWindow()
    {
        BuildWindowsDevelopmentWindowAt("Builds/Windows/CombatFxPreview/NacarEcos.exe");
    }

    [MenuItem("Nácar/Build/Windows x64 (Impact Preview)")]
    public static void BuildWindowsImpactPreviewWindow()
    {
        BuildWindowsDevelopmentWindowAt("Builds/Windows/CombatPolishPreview/NacarEcos.exe");
    }

    [MenuItem("Nácar/Build/Windows x64 (Economy Preview Window)")]
    public static void BuildWindowsEconomyPreviewWindow()
    {
        BuildWindowsDevelopmentWindowAt("Builds/Windows/EconomyPreview/NacarEcos.exe");
    }

    private static void BuildWindowsDevelopmentWindowAt(string outputPath)
    {
        EnsureRuntimeMaterial();
        EnsureBackdropMaterial();
        EnsureSpriteMaterial();
        ConfigurePortraitAssets();
        ConfigureInterfacePanelFrame();
        ConfigureShellstoneTexture();
        ConfigurePlayer();

        // Development players open in a normal resizable window. Restore the
        // project's release defaults afterward so release builds stay fullscreen.
        FullScreenMode oldMode = PlayerSettings.fullScreenMode;
        int oldWidth = PlayerSettings.defaultScreenWidth;
        int oldHeight = PlayerSettings.defaultScreenHeight;
        bool oldResizable = PlayerSettings.resizableWindow;
        try
        {
            PlayerSettings.fullScreenMode = FullScreenMode.Windowed;
            PlayerSettings.defaultScreenWidth = 1280;
            PlayerSettings.defaultScreenHeight = 720;
            PlayerSettings.resizableWindow = true;
            BuildPlayer(BuildTarget.StandaloneWindows64,
                outputPath, BuildOptions.Development);
        }
        finally
        {
            PlayerSettings.fullScreenMode = oldMode;
            PlayerSettings.defaultScreenWidth = oldWidth;
            PlayerSettings.defaultScreenHeight = oldHeight;
            PlayerSettings.resizableWindow = oldResizable;
        }
    }

    [MenuItem("Nácar/Build/Android Gradle project")]
    public static void BuildAndroid()
    {
        EnsureRuntimeMaterial();
        EnsureBackdropMaterial();
        EnsureSpriteMaterial();
        ConfigurePortraitAssets();
        ConfigureInterfacePanelFrame();
        ConfigureShellstoneTexture();
        EditorUserBuildSettings.SwitchActiveBuildTarget(BuildTargetGroup.Android, BuildTarget.Android);
        ConfigurePlayer();
        string javaHome = Environment.GetEnvironmentVariable("NACAR_JAVA_HOME");
        if (string.IsNullOrEmpty(javaHome)) javaHome = @"C:\Program Files\Java\jdk1.8.0_151";
        if (File.Exists(Path.Combine(javaHome, "bin", "java.exe")))
            AndroidExternalToolsSettings.jdkRootPath = javaHome;
        PlayerSettings.SetApplicationIdentifier(BuildTargetGroup.Android, "com.nacar.ecosdacorrente");
        PlayerSettings.SetScriptingBackend(BuildTargetGroup.Android, ScriptingImplementation.IL2CPP);
        PlayerSettings.Android.targetArchitectures = AndroidArchitecture.ARMv7 | AndroidArchitecture.ARM64;
        PlayerSettings.Android.minSdkVersion = AndroidSdkVersions.AndroidApiLevel23;
        EditorUserBuildSettings.buildAppBundle = false;
        bool oldExportSetting = EditorUserBuildSettings.exportAsGoogleAndroidProject;
        try
        {
            EditorUserBuildSettings.exportAsGoogleAndroidProject = true;
            string exportPath = Environment.GetEnvironmentVariable("NACAR_ANDROID_EXPORT");
            if (string.IsNullOrWhiteSpace(exportPath)) exportPath = "Builds/Android/NacarEcos-Gradle";
            BuildPlayer(BuildTarget.Android, exportPath);
        }
        finally
        {
            EditorUserBuildSettings.exportAsGoogleAndroidProject = oldExportSetting;
        }
    }

    private static void ConfigurePlayer()
    {
        PlayerSettings.companyName = "Maré Alta Studio";
        PlayerSettings.productName = "Nácar: Ecos da Corrente";
        PlayerSettings.defaultInterfaceOrientation = UIOrientation.LandscapeLeft;
    }

    private static void EnsureRuntimeMaterial()
    {
        const string folder = "Assets/Resources";
        const string path = folder + "/NacarStandard.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;
        if (!AssetDatabase.IsValidFolder(folder)) AssetDatabase.CreateFolder("Assets", "Resources");
        var shader = Shader.Find("Standard");
        if (shader == null) throw new System.Exception("Shader Standard não está disponível no editor.");
        var material = new Material(shader);
        material.EnableKeyword("_EMISSION");
        material.SetColor("_EmissionColor", Color.black);
        AssetDatabase.CreateAsset(material, path);
        AssetDatabase.SaveAssets();
    }

    private static void EnsureBackdropMaterial()
    {
        const string path = "Assets/Resources/NacarBackdrop.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;
        var shader = Shader.Find("Unlit/Texture");
        if (shader == null) throw new System.Exception("Shader Unlit/Texture não está disponível no editor.");
        var material = new Material(shader);
        AssetDatabase.CreateAsset(material, path);
        AssetDatabase.SaveAssets();
    }

    private static void EnsureSpriteMaterial()
    {
        const string path = "Assets/Resources/NacarSprite.mat";
        if (AssetDatabase.LoadAssetAtPath<Material>(path) != null) return;
        var shader = Shader.Find("Unlit/Transparent");
        if (shader == null) throw new System.Exception("Shader Unlit/Transparent não está disponível no editor.");
        var material = new Material(shader);
        AssetDatabase.CreateAsset(material, path);
        AssetDatabase.SaveAssets();
    }

    private static void ConfigurePortraitAssets()
    {
        const string folder = "Assets/Resources/Portraits";
        if (!Directory.Exists(folder)) return;
        foreach (string file in Directory.GetFiles(folder, "*.png"))
        {
            string assetPath = file.Replace('\\', '/');
            var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
            if (importer == null) continue;
            bool changed = false;
            if (importer.maxTextureSize != 1024) { importer.maxTextureSize = 1024; changed = true; }
            if (importer.textureCompression != TextureImporterCompression.Compressed) { importer.textureCompression = TextureImporterCompression.Compressed; changed = true; }
            if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
            if (importer.alphaSource != TextureImporterAlphaSource.None) { importer.alphaSource = TextureImporterAlphaSource.None; changed = true; }
            if (changed) importer.SaveAndReimport();
        }
        const string battleArtFolder = "Assets/Resources/Characters/Battle";
        if (Directory.Exists(battleArtFolder))
        {
            foreach (string file in Directory.GetFiles(battleArtFolder, "*.png"))
            {
                string assetPath = file.Replace('\\', '/');
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null) continue;
                bool changed = false;
                if (importer.maxTextureSize != 2048) { importer.maxTextureSize = 2048; changed = true; }
                if (importer.textureCompression != TextureImporterCompression.Compressed) { importer.textureCompression = TextureImporterCompression.Compressed; changed = true; }
                if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
                if (importer.alphaSource != TextureImporterAlphaSource.FromInput) { importer.alphaSource = TextureImporterAlphaSource.FromInput; changed = true; }
                if (!importer.alphaIsTransparency) { importer.alphaIsTransparency = true; changed = true; }
                if (importer.wrapMode != TextureWrapMode.Clamp) { importer.wrapMode = TextureWrapMode.Clamp; changed = true; }

                TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
                if (!android.overridden || android.maxTextureSize != 1024 || android.textureCompression != TextureImporterCompression.Compressed || android.compressionQuality != 75)
                {
                    android.name = "Android";
                    android.overridden = true;
                    android.maxTextureSize = 1024;
                    android.textureCompression = TextureImporterCompression.Compressed;
                    android.compressionQuality = 75;
                    importer.SetPlatformTextureSettings(android);
                    changed = true;
                }
                if (changed) importer.SaveAndReimport();
            }
        }
        const string environmentsFolder = "Assets/Resources/Environments";
        if (Directory.Exists(environmentsFolder))
        {
            foreach (string file in Directory.GetFiles(environmentsFolder, "*.png"))
            {
                if (Path.GetFileName(file).Equals("nacre-shellstone-albedo-v01.png", StringComparison.OrdinalIgnoreCase)) continue;
                string assetPath = file.Replace('\\', '/');
                var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
                if (importer == null) continue;
                bool changed = false;
                if (importer.maxTextureSize != 2048) { importer.maxTextureSize = 2048; changed = true; }
                if (importer.textureCompression != TextureImporterCompression.Compressed) { importer.textureCompression = TextureImporterCompression.Compressed; changed = true; }
                if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
                if (importer.alphaSource != TextureImporterAlphaSource.None) { importer.alphaSource = TextureImporterAlphaSource.None; changed = true; }
                if (changed) importer.SaveAndReimport();
            }
        }
    }

    private static void ConfigureInterfacePanelFrame()
    {
        const string assetPath = "Assets/Resources/UI/nacar-panel-frame-v02.png";
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;
        bool changed = false;
        if (importer.textureType != TextureImporterType.Sprite) { importer.textureType = TextureImporterType.Sprite; changed = true; }
        if (importer.spriteImportMode != SpriteImportMode.Single) { importer.spriteImportMode = SpriteImportMode.Single; changed = true; }
        if (importer.spriteBorder != new Vector4(64f, 64f, 64f, 64f)) { importer.spriteBorder = new Vector4(64f, 64f, 64f, 64f); changed = true; }
        if (importer.maxTextureSize != 2048) { importer.maxTextureSize = 2048; changed = true; }
        if (importer.mipmapEnabled) { importer.mipmapEnabled = false; changed = true; }
        if (importer.textureCompression != TextureImporterCompression.CompressedHQ) { importer.textureCompression = TextureImporterCompression.CompressedHQ; changed = true; }
        if (importer.alphaSource != TextureImporterAlphaSource.None) { importer.alphaSource = TextureImporterAlphaSource.None; changed = true; }

        TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
        if (!android.overridden || android.maxTextureSize != 1024 || android.textureCompression != TextureImporterCompression.CompressedHQ)
        {
            android.name = "Android";
            android.overridden = true;
            android.maxTextureSize = 1024;
            android.textureCompression = TextureImporterCompression.CompressedHQ;
            android.compressionQuality = 90;
            importer.SetPlatformTextureSettings(android);
            changed = true;
        }
        if (changed) importer.SaveAndReimport();
    }

    private static void ConfigureShellstoneTexture()
    {
        const string assetPath = "Assets/Resources/Environments/nacre-shellstone-albedo-v01.png";
        var importer = AssetImporter.GetAtPath(assetPath) as TextureImporter;
        if (importer == null) return;
        bool changed = false;
        if (importer.maxTextureSize != 2048) { importer.maxTextureSize = 2048; changed = true; }
        if (!importer.mipmapEnabled) { importer.mipmapEnabled = true; changed = true; }
        if (importer.wrapMode != TextureWrapMode.Repeat) { importer.wrapMode = TextureWrapMode.Repeat; changed = true; }
        if (importer.filterMode != FilterMode.Trilinear) { importer.filterMode = FilterMode.Trilinear; changed = true; }
        if (importer.anisoLevel != 4) { importer.anisoLevel = 4; changed = true; }
        if (importer.textureCompression != TextureImporterCompression.Compressed) { importer.textureCompression = TextureImporterCompression.Compressed; changed = true; }
        if (importer.alphaSource != TextureImporterAlphaSource.None) { importer.alphaSource = TextureImporterAlphaSource.None; changed = true; }

        TextureImporterPlatformSettings android = importer.GetPlatformTextureSettings("Android");
        if (!android.overridden || android.maxTextureSize != 1024 || android.textureCompression != TextureImporterCompression.Compressed || android.compressionQuality != 75)
        {
            android.name = "Android";
            android.overridden = true;
            android.maxTextureSize = 1024;
            android.textureCompression = TextureImporterCompression.Compressed;
            android.compressionQuality = 75;
            importer.SetPlatformTextureSettings(android);
            changed = true;
        }
        if (changed) importer.SaveAndReimport();
    }

    private static void BuildPlayer(BuildTarget target, string outputPath, BuildOptions buildOptions = BuildOptions.None)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(outputPath));
        var playerOptions = new BuildPlayerOptions
        {
            scenes = new[] { ScenePath },
            locationPathName = outputPath,
            target = target,
            options = buildOptions
        };
        BuildReport report = BuildPipeline.BuildPlayer(playerOptions);
        Debug.Log("Nácar build " + target + ": " + report.summary.result + " (" + report.summary.totalSize + " bytes)");
        if (report.summary.result != BuildResult.Succeeded)
            throw new UnityEditor.Build.BuildFailedException("Build de " + target + " falhou: " + report.summary.result +
                ". Consulte o Editor.log.");
    }
}
