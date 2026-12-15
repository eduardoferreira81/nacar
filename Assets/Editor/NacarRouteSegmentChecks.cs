using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarRouteSegmentChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            var segment=Resources.Load<GameObject>("Campaign/Scenery/TrechoTerraço");
            if(segment==null || segment.GetComponentsInChildren<Collider>(true).Length!=0)
                throw new Exception("Trecho modular ausente ou com colisores desnecessários.");
            var floor=segment.transform.Find("Piso contínuo").GetComponent<MeshFilter>().sharedMesh;
            bool start=false,end=false;
            foreach(var vertex in floor.vertices)
            {
                if(Mathf.Abs(vertex.z+4)<.001f) start=true;
                if(Mathf.Abs(vertex.z-4)<.001f) end=true;
            }
            if(!start || !end || Mathf.Abs(floor.bounds.size.z-8)>.001f || floor.normals[0].y<.99f)
                throw new Exception("Piso modular não encaixa na repetição de oito unidades.");
            CheckRegionalSegment("TrechoAgulhas","AgulhasRoute3D","Path",3.2f,8.875f);
            CheckRegionalSegment("TrechoTormentas","TormentasRoute3D","Paving",3f,9.25f);
            var terminus=Resources.Load<GameObject>("Campaign/Scenery/TerminalAgulhas");
            if(terminus==null || terminus.GetComponentsInChildren<Collider>(true).Length!=0)
                throw new Exception("Terminal das Agulhas ausente.");
            var landing=terminus.transform.Find("Pouso de pedra").GetComponent<MeshFilter>().sharedMesh;
            var graduation=terminus.transform.Find("Graduação do pouso");
            if(Mathf.Abs(landing.bounds.min.z)>.001f || Mathf.Abs(landing.vertices[0].x+3.2f)>.001f ||
                Mathf.Abs(landing.bounds.max.y)>.001f || landing.normals[0].y<.99f ||
                graduation==null || graduation.GetComponent<MeshFilter>().sharedMesh.vertexCount!=80)
                throw new Exception("O terminal deve encaixar no trecho e manter a altura do piso.");
            var catalog=Resources.Load<TextAsset>("Campaign/regions");
            var catalogType=typeof(NacarGameBootstrap).GetNestedType("CampaignRegionCatalog",BindingFlags.NonPublic);
            var regions=(Array)catalogType.GetField("regions").GetValue(JsonUtility.FromJson(catalog.text,catalogType));
            int fixedCount=0,routeCount=0; bool used=false;
            foreach(object region in regions)
            {
                var type=region.GetType();
                if((bool)type.GetField("arenaAdvancesBetweenWaves").GetValue(region)) routeCount++; else fixedCount++;
                var modules=(Array)type.GetField("sceneryModules").GetValue(region);
                if(modules==null) continue;
                foreach(object module in modules)
                    if((string)module.GetType().GetField("resource").GetValue(module)=="Campaign/Scenery/TrechoTerraço")
                    {
                        int count=(int)module.GetType().GetField("repeatCount").GetValue(module);
                        var step=(Vector3)module.GetType().GetField("repeatOffset").GetValue(module);
                        if(count<2 || Mathf.Abs(step.z-8)>.001f || step.x!=0 || step.y!=0)
                            throw new Exception("Repetição do trecho inválida.");
                        used=true;
                    }
            }
            if(!used || fixedCount<1 || routeCount<1) throw new Exception("Catálogo precisa dos dois modos de cenário.");
            Debug.Log("NACAR_ROUTE_SEGMENT_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }

    static void CheckRegionalSegment(string segmentName,string arenaName,string floorName,float halfWidth,float join)
    {
        var segment=Resources.Load<GameObject>("Campaign/Scenery/"+segmentName);
        var arena=Resources.Load<GameObject>("Campaign/Arenas/"+arenaName);
        if(segment==null || arena==null || segment.GetComponentsInChildren<Collider>(true).Length!=0)
            throw new Exception("Trecho regional ausente ou com colisores: "+segmentName);
        var floor=segment.transform.Find("Piso contínuo").GetComponent<MeshFilter>().sharedMesh;
        if(Mathf.Abs(floor.bounds.size.x-halfWidth*2)>.001f || Mathf.Abs(floor.bounds.size.z-8)>.001f || floor.normals[0].y<.99f)
            throw new Exception("Dimensões ou orientação inválidas: "+segmentName);
        Renderer source=null;
        foreach(var renderer in arena.GetComponentsInChildren<Renderer>(true))
            if(renderer.name.IndexOf(floorName,StringComparison.OrdinalIgnoreCase)>=0) { source=renderer; break; }
        if(source==null || Mathf.Abs(source.bounds.max.z-join)>.025f ||
           Mathf.Abs(source.bounds.extents.x-halfWidth)>.025f || Mathf.Abs(source.bounds.max.y)>.025f)
            throw new Exception("A extensão não se encaixa no piso original: "+arenaName);
        if(arenaName=="AgulhasRoute3D")
        {
            var mesh=source.GetComponent<MeshFilter>().sharedMesh;
            if(mesh.vertexCount<1000) throw new Exception("Placas de pedra das Agulhas ausentes.");
        }
    }
}
