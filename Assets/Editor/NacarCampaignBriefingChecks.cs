using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarCampaignBriefingChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            var type=typeof(NacarGameBootstrap);
            var regions=(Array)type.GetProperty("CampaignRegions",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
            var method=type.GetMethod("CampaignBriefing",BindingFlags.Static|BindingFlags.NonPublic);
            if(regions.Length==0 || method==null) throw new InvalidOperationException("Campaign catalog missing.");
            foreach(var region in regions)
            {
                var story=(string[])region.GetType().GetField("story").GetValue(region);
                if(story==null || story.Length!=3 || Array.Exists(story,string.IsNullOrWhiteSpace))
                    throw new InvalidOperationException("História regional incompleta.");
                var lines=(string[])method.Invoke(null,new[]{region,(object)1});
                if(lines.Length!=3) throw new InvalidOperationException("Expected three wave briefings.");
                for(int i=0;i<lines.Length;i++)
                    if(!lines[i].StartsWith("ONDA "+(i+1),StringComparison.Ordinal) || !lines[i].Contains("\n") || !lines[i].Contains(" / "))
                        throw new InvalidOperationException("Incomplete wave briefing.");
            }
            var fallback=(string[])method.Invoke(null,new object[]{null,1});
            if(fallback.Length!=1) throw new InvalidOperationException("Missing fallback.");
            Debug.Log("NACAR_CAMPAIGN_BRIEFING_CHECKS_PASSED regions="+regions.Length);
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
