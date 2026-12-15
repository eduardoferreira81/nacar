using System;
using UnityEditor;
using UnityEngine;

public static class NacarCharacterMaterialAudit
{
    public static void RunFromCommandLine()
    {
        try
        {
            var roster=Resources.Load<TextAsset>("Characters/roster");
            if(roster==null) throw new Exception("Catálogo ausente.");
            foreach(string guid in AssetDatabase.FindAssets("t:Prefab",new[]{"Assets/Resources/Characters/Models"}))
            {
                string path=AssetDatabase.GUIDToAssetPath(guid);
                var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
                foreach(var renderer in prefab.GetComponentsInChildren<Renderer>(true))
                {
                    var skinned=renderer as SkinnedMeshRenderer;
                    if(skinned!=null && skinned.sharedMesh!=null)
                    {
                        var uv=skinned.sharedMesh.uv;
                        float spread=0f;
                        foreach(var point in uv) spread=Mathf.Max(spread,Vector2.Distance(point,uv[0]));
                        Debug.Log("NACAR_CHAR_UV "+prefab.name+" vertices="+skinned.sharedMesh.vertexCount+" uv="+uv.Length+" spread="+spread);
                    }
                    foreach(var material in renderer.sharedMaterials)
                        Debug.Log("NACAR_CHAR_MAT "+prefab.name+" / "+renderer.name+" / "+
                            (material==null?"NULL":material.name+" shader="+material.shader.name+
                            " color="+material.color+" texture="+(material.mainTexture!=null)+" normal="+
                            (material.HasProperty("_BumpMap") && material.GetTexture("_BumpMap")!=null)));
                }
            }
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
