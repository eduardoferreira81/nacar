using System;
using UnityEditor;
using UnityEngine;

public static class NacarStrikeChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            Vector3 from=new Vector3(-3,1,-2),to=new Vector3(2,1,4);
            foreach(NacarStrikeMotion.Style style in Enum.GetValues(typeof(NacarStrikeMotion.Style)))
            {
                if(Vector3.Distance(NacarStrikeMotion.Point(from,to,0,style),from)>.001f ||
                    Vector3.Distance(NacarStrikeMotion.Point(from,to,1,style),to)>.001f)
                    throw new Exception("Extremos incorretos: "+style);
                for(int i=0;i<=24;i++)
                {
                    Vector3 p=NacarStrikeMotion.Point(from,to,i/24f,style);
                    if(float.IsNaN(p.x) || float.IsNaN(p.y) || float.IsNaN(p.z))
                        throw new Exception("Trajetória inválida: "+style);
                }
            }
            if(NacarStrikeMotion.ForProfile("fracture-strike",true)!=NacarStrikeMotion.Style.Fracture ||
               NacarStrikeMotion.ForProfile("tempo-strike",true)!=NacarStrikeMotion.Style.Pulse ||
               NacarStrikeMotion.ForProfile("sweep",false)!=NacarStrikeMotion.Style.Slash)
                throw new Exception("Perfil de efeito incorreto.");
            Debug.Log("NACAR_STRIKE_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
