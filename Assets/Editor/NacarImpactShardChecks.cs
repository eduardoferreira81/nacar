using System;
using UnityEditor;
using UnityEngine;

public static class NacarImpactShardChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            foreach(NacarStrikeMotion.Style style in Enum.GetValues(typeof(NacarStrikeMotion.Style)))
            foreach(bool charged in new[]{false,true})
            {
                int count=NacarImpactShards.Count(style,charged);
                var start=NacarImpactShards.Vertices(Vector3.forward,Vector3.forward,style,charged,0);
                var end=NacarImpactShards.Vertices(Vector3.forward,Vector3.forward,style,charged,1);
                var indices=NacarImpactShards.Triangles(count);
                if(start.Length!=count*4 || end.Length!=count*4 || indices.Length!=count*6 ||
                   end[0].magnitude<=start[0].magnitude) throw new Exception("Geometria de impacto inválida.");
                foreach(int index in indices) if(index<0 || index>=start.Length) throw new Exception("Índice inválido.");
                foreach(Vector3 vertex in end)
                    if(float.IsNaN(vertex.x) || float.IsNaN(vertex.y) || float.IsNaN(vertex.z))
                        throw new Exception("Fragmento inválido.");
            }
            Debug.Log("NACAR_IMPACT_SHARDS_CHECKS_OK"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
