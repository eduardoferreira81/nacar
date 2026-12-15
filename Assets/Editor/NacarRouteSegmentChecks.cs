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
}
