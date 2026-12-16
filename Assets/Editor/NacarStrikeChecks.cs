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
            Vector2 opening=NacarStrikeMotion.WakeInterval(0f);
            Vector2 middle=NacarStrikeMotion.WakeInterval(NacarStrikeMotion.ImpactDelay*.75f);
            Vector2 impact=NacarStrikeMotion.WakeInterval(NacarStrikeMotion.ImpactDelay);
            if(opening!=Vector2.zero || Mathf.Abs(middle.y-.75f)>.001f ||
               middle.x<=0f || impact.y!=1f || Mathf.Abs(impact.x-.52f)>.001f)
                throw new System.Exception("Intervalo visual do golpe inválido.");
            if(NacarStrikeMotion.ImpactDelay<=0f || NacarStrikeMotion.ImpactDelay>=NacarFallMotion.Duration)
                throw new Exception("Tempo de impacto inválido.");
            Vector3 direction=NacarStrikeMotion.GroundDirection(from,to,false);
            Vector3 reverse=NacarStrikeMotion.GroundDirection(to,from,true);
            Quaternion fall=NacarFallMotion.Rotation(direction,1f);
            if(Quaternion.Angle(NacarFallMotion.Rotation(direction,0f),Quaternion.identity)>.01f ||
               Vector3.Dot(fall*Vector3.up,direction)<.98f ||
               NacarFallMotion.Drop(0f)!=0f || Mathf.Abs(NacarFallMotion.Drop(1f)-1f)>.001f)
                throw new Exception("Queda de combate inválida.");
            if(Mathf.Abs(direction.y)>.001f || Mathf.Abs(direction.magnitude-1f)>.001f ||
               Vector3.Distance(direction,-reverse)>.001f ||
               Vector3.Distance(NacarStrikeMotion.GroundDirection(from,from,true),Vector3.back)>.001f)
                throw new Exception("Direção de investida inválida.");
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
