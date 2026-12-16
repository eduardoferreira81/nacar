using System;
using UnityEditor;
using UnityEngine;

public static class NacarVigiliaDetailChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            var arena=Resources.Load<GameObject>("Campaign/Arenas/VigiliaArena3D");
            var sky=Resources.Load<Texture2D>("Environments/Vigilia/vigilia-sky-panorama");
            var orun=Resources.Load<GameObject>("Characters/Models/OrunRigged");
            if(arena==null || sky==null || sky.width<2048 || orun==null)
                throw new Exception("Recursos visuais da Vigília ausentes.");
            var instance=UnityEngine.Object.Instantiate(arena);
            try
            {
                NacarVigiliaStone.Apply(instance.transform);
                bool mineral=false;
                foreach(var renderer in instance.GetComponentsInChildren<Renderer>(true))
                    foreach(var material in renderer.sharedMaterials)
                    {
                        if(material!=null && material.shader.name=="Nacar/VigiliaStone" && material.mainTexture!=null)
                            mineral=true;
                    }
                if(!mineral) throw new Exception("Material mineral da Vigília não foi aplicado.");
            }
            finally { UnityEngine.Object.DestroyImmediate(instance); }
            bool floor=false,glass=false;
            foreach(var renderer in arena.GetComponentsInChildren<MeshRenderer>(true))
            {
                var mesh=renderer.GetComponent<MeshFilter>().sharedMesh;
                if(renderer.name.Contains("_Courtyard"))
                {
                    floor|=mesh!=null && mesh.vertexCount>20000 && mesh.uv.Length==mesh.vertexCount &&
                        renderer.sharedMaterial.mainTexture!=null;
                }
                if(renderer.name.Contains("_GlazedNacre")) glass=mesh!=null && mesh.vertexCount>100;
            }
            var animator=orun.GetComponentInChildren<Animator>(true);
            var skin=orun.GetComponentInChildren<SkinnedMeshRenderer>(true);
            if(!floor || !glass || animator==null || animator.runtimeAnimatorController==null || skin==null || skin.sharedMesh.vertexCount<5000)
                throw new Exception("Piso, esmalte ou rig não foram importados corretamente.");
            var bounds=new Bounds(); bool initialized=false;
            foreach(var renderer in arena.GetComponentsInChildren<Renderer>(true))
            {
                if(!initialized) { bounds=renderer.bounds; initialized=true; } else bounds.Encapsulate(renderer.bounds);
            }
            if(!initialized || bounds.size.z<55f) throw new Exception("Percurso da Vigília sem extensão suficiente.");
            Debug.Log("NACAR_VIGILIA_DETAIL_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
