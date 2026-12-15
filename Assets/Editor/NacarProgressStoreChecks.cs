using System;
using System.IO;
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
