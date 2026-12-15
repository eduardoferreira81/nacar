using System;
using System.Globalization;
using System.Collections.Generic;
using System.IO;
using System.Text;

// Two independently validated slots keep the previous save intact during a write.
public static class NacarProgressStore
{
    // A failed disk write leaves the newer, validated preferences snapshot pending.
    public static bool PreferPendingSnapshot(bool pending,bool validPreferences)
    {
        return pending && validPreferences;
    }

    // Only keys owned by the progress snapshot may be removed on rollback.
    public static void ClearMissingKeys(IEnumerable<string> known,IEnumerable<string> saved,Action<string> delete)
    {
        var present=new HashSet<string>(saved,StringComparer.Ordinal);
        foreach(string key in known)
            if(!present.Contains(key)) delete(key);
    }

    // Older snapshots may contain retired keys. Restore only keys owned by this version.
    public static bool CanRestoreKey(string key,bool isString,HashSet<string> integers,HashSet<string> strings)
    {
        if(string.IsNullOrEmpty(key)) return false;
        return isString?strings.Contains(key):integers.Contains(key);
    }

    public static string Checksum(string value)
    {
        unchecked
        {
            uint hash=2166136261;
            foreach(char c in value) { hash^=c; hash*=16777619; }
            return hash.ToString("X8",CultureInfo.InvariantCulture);
        }
    }

    static bool ReadSlot(string path,out long generation,out string payload)
    {
        generation=0; payload=null;
        try
        {
            if(!File.Exists(path)) return false;
            string data=File.ReadAllText(path);
            int split=data.IndexOf('\n');
            if(split<1 || !long.TryParse(data.Substring(0,split),NumberStyles.None,CultureInfo.InvariantCulture,out generation) || generation<=0)
                return false;
            string body=data.Substring(split+1);
            if(body.Length<10 || body[8]!=':') return false;
            payload=body.Substring(9);
            return body.Substring(0,8)==Checksum(data.Substring(0,split)+"\n"+payload);
        }
        catch(IOException) { return false; }
        catch(UnauthorizedAccessException) { return false; }
    }

    public static bool TryRead(string directory,Func<string,bool> validate,out string payload)
    {
        payload=null;
        long best=0;
        for(int i=0;i<2;i++)
        {
            if(ReadSlot(Path.Combine(directory,"progress-"+i+".save"),out long generation,out string candidate)
                && generation>best && validate(candidate))
            { best=generation; payload=candidate; }
        }
        return payload!=null;
    }

    public static void Write(string directory,string payload,Func<string,bool> validate)
    {
        if(!validate(payload)) throw new ArgumentException("Invalid progress payload.");
        Directory.CreateDirectory(directory);
        long best=0;
        int active=-1;
        for(int i=0;i<2;i++)
            if(ReadSlot(Path.Combine(directory,"progress-"+i+".save"),out long generation,out string candidate)
                && generation>best && validate(candidate)) { best=generation; active=i; }
        if(best==long.MaxValue) throw new IOException("Progress generation exhausted.");
        string next=(best+1).ToString(CultureInfo.InvariantCulture);
        string destination=Path.Combine(directory,"progress-"+(active==0?1:0)+".save");
        string temporary=destination+".tmp";
        byte[] bytes=Encoding.UTF8.GetBytes(next+"\n"+Checksum(next+"\n"+payload)+":"+payload);
        using(var stream=new FileStream(temporary,FileMode.Create,FileAccess.Write,FileShare.None))
        {
            stream.Write(bytes,0,bytes.Length);
            stream.Flush(true);
        }
        if(!ReadSlot(temporary,out long written,out string check) || written!=best+1 || check!=payload)
            throw new IOException("Progress write verification failed.");
        if(File.Exists(destination)) File.Delete(destination);
        File.Move(temporary,destination);
    }
}
