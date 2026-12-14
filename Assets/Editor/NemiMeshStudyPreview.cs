using System;
using System.IO;
using UnityEditor;
using UnityEngine;

public static class NemiMeshStudyPreview
{
    private const string Study = "Assets/Art/Studies/NemiMeshStudy";

    public static void RenderFromCommandLine()
    {
        EditorApplication.delayCall += Render;
    }

    private static void Render()
    {
        GameObject character = null;
        GameObject cameraObject = null;
        GameObject lightObject = null;
        RenderTexture target = null;
        try
        {
            AssetDatabase.ImportAsset(Study + "/mesh.obj", ImportAssetOptions.ForceSynchronousImport);
            AssetDatabase.ImportAsset(Study + "/texture.png", ImportAssetOptions.ForceSynchronousImport);
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(Study + "/mesh.obj");
            var texture = AssetDatabase.LoadAssetAtPath<Texture2D>(Study + "/texture.png");
            if (prefab == null || texture == null)
                throw new InvalidOperationException("Unity did not import the OBJ or texture.");

            var material = new Material(Shader.Find("Standard"));
            material.name = "Nemi Mesh Study Material";
            material.mainTexture = texture;
            material.color = Color.white;
            material.SetFloat("_Mode", 1f);
            material.SetFloat("_Cutoff", 0.01f);
            material.SetFloat("_Metallic", 0.05f);
            material.SetFloat("_Glossiness", 0.15f);
            material.EnableKeyword("_ALPHATEST_ON");

            character = UnityEngine.Object.Instantiate(prefab);
            character.name = "Nemi generated mesh study";
            // TripoSR's generated world is Z-up; Unity scenes are Y-up.
            character.transform.rotation = Quaternion.Euler(-90f, 0f, 0f);
            foreach (var renderer in character.GetComponentsInChildren<Renderer>())
                renderer.sharedMaterial = material;

            var bounds = new Bounds(Vector3.zero, Vector3.zero);
            var hasBounds = false;
            foreach (var renderer in character.GetComponentsInChildren<Renderer>())
            {
                if (!hasBounds) { bounds = renderer.bounds; hasBounds = true; }
                else bounds.Encapsulate(renderer.bounds);
            }
            if (!hasBounds) throw new InvalidOperationException("Imported OBJ has no renderers.");

            RenderSettings.ambientLight = new Color(0.45f, 0.48f, 0.5f);
            lightObject = new GameObject("Study key light");
            var light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.25f;
            lightObject.transform.rotation = Quaternion.Euler(35f, 90f, 0f);

            cameraObject = new GameObject("Study camera");
            var camera = cameraObject.AddComponent<Camera>();
            camera.clearFlags = CameraClearFlags.SolidColor;
            camera.backgroundColor = new Color(0.035f, 0.055f, 0.07f);
            camera.fieldOfView = 32f;
            camera.nearClipPlane = 0.01f;
            camera.farClipPlane = 100f;
            target = new RenderTexture(768, 768, 24, RenderTextureFormat.ARGB32);
            camera.targetTexture = target;
            var radius = Mathf.Max(bounds.extents.magnitude, 0.5f);
            var distance = radius / Mathf.Sin(camera.fieldOfView * Mathf.Deg2Rad * 0.5f) * 1.15f;

            RenderView(camera, bounds.center, new Vector3(-1f, 0.2f, 0f), distance, target, "preview-unity-front.png");
            RenderView(camera, bounds.center, new Vector3(0f, 0.2f, 1f), distance, target, "preview-unity-side.png");
            AssetDatabase.Refresh();
            Debug.Log("Nemi mesh study rendered from front and side views.");
            EditorApplication.Exit(0);
        }
        catch (Exception exception)
        {
            Debug.LogException(exception);
            EditorApplication.Exit(1);
        }
        finally
        {
            if (character != null) UnityEngine.Object.DestroyImmediate(character);
            if (cameraObject != null) UnityEngine.Object.DestroyImmediate(cameraObject);
            if (lightObject != null) UnityEngine.Object.DestroyImmediate(lightObject);
            if (target != null) target.Release();
        }
    }

    private static void RenderView(Camera camera, Vector3 center, Vector3 direction, float distance,
        RenderTexture target, string fileName)
    {
        var viewDirection = direction.normalized;
        camera.transform.position = center + viewDirection * distance;
        camera.transform.rotation = Quaternion.LookRotation(-viewDirection, Vector3.up);
        camera.ResetWorldToCameraMatrix();
        camera.ResetProjectionMatrix();
        camera.Render();
        var oldTarget = RenderTexture.active;
        RenderTexture.active = target;
        var image = new Texture2D(target.width, target.height, TextureFormat.RGB24, false);
        image.ReadPixels(new Rect(0, 0, target.width, target.height), 0, 0);
        image.Apply();
        File.WriteAllBytes(Path.Combine(Study, fileName), image.EncodeToPNG());
        UnityEngine.Object.DestroyImmediate(image);
        RenderTexture.active = oldTarget;
    }
}
