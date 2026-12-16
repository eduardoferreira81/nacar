using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarShowcaseChecks
{
    public static void RunFromCommandLine()
    {
        GameObject host=null;
        try
        {
            host=new GameObject("Showcase validation");
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap);
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var roster=(Array)type.GetProperty("Roster",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
            var canvas=new GameObject("Studio UI",typeof(RectTransform));
            canvas.transform.SetParent(host.transform);
            var show=type.GetMethod("AddHeroShowcase",flags);
            bool Open(int id)=>(bool)show.Invoke(game,new object[]{canvas.transform,roster.GetValue(id),Vector2.zero,Vector2.one,true});
            object Get(string field)=>type.GetField(field,flags).GetValue(game);
            if(!Open(0)) throw new Exception("Nemi sem estúdio 3D.");
            var world=(GameObject)Get("showcaseWorld");
            var texture=(RenderTexture)Get("showcaseTexture");
            var camera=(Camera)Get("showcaseCamera");
            if(world==null || texture==null || camera==null || camera.targetTexture!=texture ||
               world.GetComponentsInChildren<SkinnedMeshRenderer>(true).Length<2)
                throw new Exception("Estúdio da Nemi incompleto.");
            var orbit=camera.GetComponent<NacarShowcaseOrbit>();
            if(camera.enabled || orbit==null) throw new Exception("O estúdio deve renderizar sob demanda.");
            orbit.MarkRendered();
            Vector3 before=camera.transform.position;
            orbit.Rotate(new Vector2(90,0));
            if(Vector3.Distance(before,camera.transform.position)<.1f || !orbit.NeedsRender)
                throw new Exception("Órbita imóvel ou sem atualização da textura.");
            orbit.MarkRendered();
            if(orbit.NeedsRender) throw new Exception("Estúdio estático continua solicitando renderização.");
            if(!Open(0) || !ReferenceEquals(world,Get("showcaseWorld")))
                throw new Exception("Estúdio reconstruído sem necessidade.");
            if(!Open(1) || ReferenceEquals(world,Get("showcaseWorld")))
                throw new Exception("Troca de navegante falhou.");
            type.GetMethod("ReleaseShowcase",flags).Invoke(game,null);
            if(Get("showcaseTexture")!=null || Get("showcaseWorld")!=null)
                throw new Exception("Recursos do estúdio não liberados.");
            Debug.Log("NACAR_SHOWCASE_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(host!=null) UnityEngine.Object.DestroyImmediate(host); }
    }
}
