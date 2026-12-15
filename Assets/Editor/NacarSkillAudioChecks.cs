using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarSkillAudioChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            var type=typeof(NacarGameBootstrap);
            var key=type.GetMethod("SkillAudioKey",BindingFlags.Static|BindingFlags.NonPublic);
            var catalog=type.GetProperty("Roster",BindingFlags.Static|BindingFlags.NonPublic);
            var heroes=(Array)catalog.GetValue(null);
            int count=0;
            foreach(var hero in heroes)
            {
                string profile=(string)hero.GetType().GetField("skillProfile").GetValue(hero);
                string resource=(string)key.Invoke(null,new object[]{profile});
                var clip=Resources.Load<AudioClip>("Audio/"+resource);
                string expected=profile=="salt-ward"?"skill-shell-ward-v01":
                    profile=="strike" || profile=="barrier" || profile=="heal-single" ||
                    profile=="heal-team" || profile=="revive-heal"?"skill-heal-single-v03":
                    "skill-"+profile+"-v03";
                if(resource!=expected || clip==null || clip.length<.5f)
                    throw new Exception("Áudio ausente para "+profile);
                count++;
            }
            if(count==0) throw new Exception("Elenco vazio.");
            Debug.Log("NACAR_SKILL_AUDIO_CHECKS_PASSED heroes="+count);
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
