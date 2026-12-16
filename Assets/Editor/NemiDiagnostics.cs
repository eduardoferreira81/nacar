using UnityEditor;
using UnityEngine;
public static class NemiDiagnostics
{
 public static void Run()
 {
  var p=Resources.Load<GameObject>("Characters/Models/NemiFinal/NemiPrototype");
  Debug.Log("NEMI_TEX "+AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Resources/Characters/Models/NemiFinal/NemiAlbedo.png")+" MAT "+AssetDatabase.LoadAssetAtPath<Material>("Assets/Resources/Characters/Models/NemiFinal/NemiSurface.mat")?.GetTexture("_MainTex"));
  foreach(var r in p.GetComponentsInChildren<SkinnedMeshRenderer>(true))
  {
   var m=r.sharedMaterial; var mesh=r.sharedMesh;
   Debug.Log("NEMI_DIAG mesh="+mesh.name+" vertices="+mesh.vertexCount+" uv="+mesh.uv.Length+
    " bounds="+r.bounds+" mat="+m.name+" path="+AssetDatabase.GetAssetPath(m)+" tex="+m.GetTexture("_MainTex")+" shader="+m.shader.name+" supported="+m.shader.isSupported+
    " texture="+m.mainTexture+" color="+m.color+" bones="+r.bones.Length);
  }
 }
}

