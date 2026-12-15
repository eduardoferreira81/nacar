using System;
using System.IO;
using System.Collections.Generic;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarProgressStoreChecks
{
    static void Check(bool condition,string label)
    {
        if(!condition) throw new InvalidOperationException(label);
    }

    public static void RunFromCommandLine()
    {
        string dir=Path.Combine(Path.GetTempPath(),"nacar-progress-test-"+Guid.NewGuid().ToString("N"));
        try
        {
            Func<string,bool> valid=s=>s!=null && s.StartsWith("save:",StringComparison.Ordinal);
            Check(!NacarProgressStore.TryRead(dir,valid,out _),"Empty directory");
            Check(NacarProgressStore.PreferPendingSnapshot(true,true),"Recover pending preferences after disk failure");
            Check(!NacarProgressStore.PreferPendingSnapshot(false,true) &&
                  !NacarProgressStore.PreferPendingSnapshot(true,false),"Prefer validated disk when no valid pending write");
            NacarProgressStore.Write(dir,"save:1",valid);
            NacarProgressStore.Write(dir,"save:2",valid);
            Check(NacarProgressStore.TryRead(dir,valid,out string latest) && latest=="save:2","Latest slot");
            File.WriteAllText(Path.Combine(dir,"progress-1.save"),"corrupted");
            Check(NacarProgressStore.TryRead(dir,valid,out latest) && latest=="save:1","Corrupt slot recovery");
            NacarProgressStore.Write(dir,"save:3",valid);
            Check(NacarProgressStore.TryRead(dir,valid,out latest) && latest=="save:3","Recovery write");
            Check(!NacarProgressStore.TryRead(dir,s=>false,out _),"Payload validation");
            bool rejected=false;
            try { NacarProgressStore.Write(dir,"invalid",valid); }
            catch(ArgumentException) { rejected=true; }
            Check(rejected,"Reject invalid write");
            Check(NacarProgressStore.TryRead(dir,valid,out latest) && latest=="save:3","Preserve previous save");
            string invalidDirectory=Path.Combine(dir,"progress-0.save");
            bool failed=false;
            try { NacarProgressStore.Write(invalidDirectory,"save:4",valid); }
            catch(IOException) { failed=true; }
            Check(failed && NacarProgressStore.TryRead(dir,valid,out latest) && latest=="save:3",
                "Failed write preserves previous disk generation");
            var prefs=new Dictionary<string,string> {
                {"nacar_shells","100"},{"nacar_stage_stars_0004","3"},
                {"nacar_hunt_best_1","5"},{"nacar_music_mix","0.5"} };
            NacarProgressStore.ClearMissingKeys(
                new[]{"nacar_shells","nacar_stage_stars_0004","nacar_hunt_best_1"},
                new[]{"nacar_shells"},key=>prefs.Remove(key));
            Check(prefs.Count==2 && prefs["nacar_shells"]=="100" && prefs["nacar_music_mix"]=="0.5",
                "Rollback removes later progress and preserves settings");
            var integerKeys=new HashSet<string>{"nacar_shells"};
            var stringKeys=new HashSet<string>{"nacar_crew"};
            Check(NacarProgressStore.CanRestoreKey("nacar_shells",false,integerKeys,stringKeys) &&
                  NacarProgressStore.CanRestoreKey("nacar_crew",true,integerKeys,stringKeys) &&
                  !NacarProgressStore.CanRestoreKey("nacar_shells",true,integerKeys,stringKeys) &&
                  !NacarProgressStore.CanRestoreKey("nacar_music_mix",true,integerKeys,stringKeys) &&
                  !NacarProgressStore.CanRestoreKey(null,false,integerKeys,stringKeys),
                  "Restore only progress keys with matching types");
            var bootstrap=typeof(NacarGameBootstrap);
            var flags=BindingFlags.NonPublic|BindingFlags.Static;
            var parse=bootstrap.GetMethod("TryParseSnapshot",flags);
            var checksum=bootstrap.GetMethod("ProgressChecksum",flags);
            string Envelope(string json) { return (string)checksum.Invoke(null,new object[]{json})+":"+json; }
            string good="{\"keys\":[\"nacar_shells\"],\"values\":[\"100\"],\"strings\":[false]}";
            string bad="{\"keys\":[\"nacar_shells\"],\"values\":[\"broken\"],\"strings\":[false]}";
            bool Valid(string envelope) { return (bool)parse.Invoke(null,new object[]{envelope,null}); }
            Check(Valid(Envelope(good)) && !Valid(Envelope(bad)) && !Valid("00000000:"+good),
                "Reject malformed numeric values and checksums");
            Debug.Log("NACAR_PROGRESS_STORE_CHECKS_PASSED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            foreach(string name in new[]{"progress-0.save","progress-1.save","progress-0.save.tmp","progress-1.save.tmp"})
            {
                string path=Path.Combine(dir,name);
                if(File.Exists(path)) File.Delete(path);
            }
            if(Directory.Exists(dir)) Directory.Delete(dir);
        }
        EditorApplication.Exit(0);
    }
}
