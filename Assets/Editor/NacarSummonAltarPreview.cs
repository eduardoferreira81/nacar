using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class NacarSummonAltarPreview
{
    public static void RenderFromCommandLine()
    {
        EditorApplication.delayCall += Render;
    }

    public static void RenderOddsFromCommandLine()
    {
        previewOdds=true;
        EditorApplication.delayCall+=Render;
    }

    private static bool previewOdds;

    private static void Render()
    {
        GameObject cameraObject = null;
        GameObject canvasObject = null;
        GameObject host = null;
        RenderTexture target = null;
        Texture2D pixels = null;
        try
        {
            cameraObject = new GameObject("Off-screen summon camera");
            cameraObject.tag = "MainCamera";
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(.08f, .19f, .22f);
            camera.fieldOfView = 40f;
            camera.nearClipPlane = .1f;
            camera.farClipPlane = 100f;

            host = new GameObject("Summon screen renderer host");
            var bootstrap = host.AddComponent<NacarGameBootstrap>();
            var pageField = typeof(NacarGameBootstrap).GetField("page", BindingFlags.Instance | BindingFlags.NonPublic);
            pageField.SetValue(bootstrap, Enum.Parse(pageField.FieldType, "Summon"));
            SetField(bootstrap, "gameCamera", camera);
            SetField(bootstrap, "armoryPreviewMode", true);
            Invoke(bootstrap, "LoadGame");
            Invoke(bootstrap, "CreateWorld");

            // Mirror the real Convocation mode and collect its world objects
            // under the temporary host so Editor cleanup removes them.
            var arenaWorld = (GameObject)GetField(bootstrap, "arenaWorld");
            var hubWorld = (GameObject)GetField(bootstrap, "hubWorld");
            arenaWorld.transform.SetParent(host.transform, true);
            hubWorld.transform.SetParent(host.transform, true);
            foreach (var light in UnityEngine.Object.FindObjectsOfType<Light>())
                if (light.gameObject.name.StartsWith("Sun -")) light.transform.SetParent(host.transform, true);
            typeof(NacarGameBootstrap).GetMethod("SetWorldMode", BindingFlags.Instance | BindingFlags.NonPublic)
                .Invoke(bootstrap, new object[] { true, false });

            Invoke(bootstrap, "CreateInterface");
            canvasObject = GameObject.Find("Nacar Interface");
            var canvas = canvasObject.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = camera;
            canvas.planeDistance = 1f;
            var scaler = canvasObject.GetComponent<CanvasScaler>();
            scaler.referenceResolution = new Vector2(1280f, 720f);
            scaler.matchWidthOrHeight = .48f;
            var resources = (Text)typeof(NacarGameBootstrap).GetField("resourceText", BindingFlags.Instance | BindingFlags.NonPublic).GetValue(bootstrap);
            resources.text = "◈ 420     ✦ 8     ⚡ 18 / 20";

            Invoke(bootstrap, "RenderMenuBackdrop");
            Invoke(bootstrap, "RenderSummon");
            if(previewOdds)
            {
                SetField(bootstrap,"summonOddsOpen",true);
                SetField(bootstrap,"summonOddsGuaranteed",true);
                Invoke(bootstrap,"RenderSummonOdds");
            }

            target = new RenderTexture(1440, 810, 24, RenderTextureFormat.ARGB32);
            camera.targetTexture = target;
            camera.aspect = 16f / 9f;
            camera.Render();
            var oldTarget = RenderTexture.active;
            RenderTexture.active = target;
            pixels = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
            pixels.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
            pixels.Apply();
            RenderTexture.active = oldTarget;

            var projectRoot = Directory.GetParent(Application.dataPath).FullName;
            var output = Path.GetFullPath(Path.Combine(projectRoot, "..", "..", "work", "ArtProof", "UI",
                previewOdds?"nacar-summon-odds-preview.png":"nacar-summon-fullscreen-preview.png"));
            Directory.CreateDirectory(Path.GetDirectoryName(output));
            File.WriteAllBytes(output, pixels.EncodeToPNG());
            Debug.Log("Off-screen full summon screen preview written to " + output);
            EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
        finally
        {
            if (pixels != null) UnityEngine.Object.DestroyImmediate(pixels);
            if (target != null) target.Release();
            if (host != null) UnityEngine.Object.DestroyImmediate(host);
            if (canvasObject != null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if (cameraObject != null) UnityEngine.Object.DestroyImmediate(cameraObject);
        }
    }

    private static object GetField(object target, string name)
    {
        return typeof(NacarGameBootstrap).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).GetValue(target);
    }

    private static void SetField(object target, string name, object value)
    {
        typeof(NacarGameBootstrap).GetField(name, BindingFlags.Instance | BindingFlags.NonPublic).SetValue(target, value);
    }

    private static void Invoke(object target, string name)
    {
        typeof(NacarGameBootstrap).GetMethod(name, BindingFlags.Instance | BindingFlags.NonPublic).Invoke(target, null);
    }
}
