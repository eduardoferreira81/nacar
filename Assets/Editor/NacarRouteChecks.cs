using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarRouteChecks
{
    private static void Check(bool condition,string message)
    {
        if(!condition) throw new InvalidOperationException(message);
    }

    public static void RunFromCommandLine()
    {
        try
        {
            var type=typeof(NacarGameBootstrap);
            var flags=BindingFlags.Static|BindingFlags.NonPublic;
            var regions=(Array)type.GetProperty("CampaignRegions",flags).GetValue(null);
            var resolve=type.GetMethod("ResolveWave",flags);
            var briefing=type.GetMethod("CampaignBriefing",flags);
            foreach(var region in regions)
            {
                var formations=new HashSet<string>();
                for(int route=1;route<=7;route++)
                {
                    var lines=(string[])briefing.Invoke(null,new[]{region,(object)route});
                    Check(lines.Length==3,"Resumo de três ondas");
                    for(int wave=1;wave<=3;wave++)
                    {
                        object profile=resolve.Invoke(null,new[]{region,(object)route,wave});
                        var t=profile.GetType();
                        int a=(int)t.GetField("firstArchetype").GetValue(profile);
                        int b=(int)t.GetField("secondArchetype").GetValue(profile);
                        float hp=(float)t.GetField("firstHealth").GetValue(profile);
                        Check(a>=0 && a<=2 && b>=0 && b<=2 && hp>0f,"Perfil válido");
                        if(wave==1) formations.Add(a+"/"+b);
                        if(wave==3) Check(a==2 || b==2,"Chefe preservado");
                    }
                }
                Check(formations.Count>=3,"Aberturas distintas por região");
            }
            Check(NacarRouteRules.Formation(-1,1,0,2)==2,"Fallback");
            Check(NacarRouteRules.HealthFactor(0,1,0)==1f,"Rota inicial");
            Debug.Log("NACAR_ROUTE_CHECKS_PASSED regions="+regions.Length);
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
