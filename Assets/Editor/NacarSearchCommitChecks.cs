using System;
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarSearchCommitChecks
{
    public static void RunFromCommandLine()
    {
        GameObject host=null;
        try
        {
            host=new GameObject("Search commit validation");
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap);
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var page=type.GetField("page",flags);
            object crew=Enum.Parse(page.FieldType,"Crew"), codex=Enum.Parse(page.FieldType,"Codex");
            var commit=type.GetMethod("CommitCollectionSearch",flags);
            int calls=0; string result="";
            Action<string> changed=value=>{calls++;result=value;};
            page.SetValue(game,crew);
            var pending=(IEnumerator)commit.Invoke(game,new object[]{crew,"bruma",changed});
            if(!pending.MoveNext() || calls!=0 || pending.MoveNext() || calls!=1 || result!="bruma")
                throw new Exception("A busca precisa aguardar um quadro antes de atualizar.");
            pending=(IEnumerator)commit.Invoke(game,new object[]{crew,"vela",changed});
            pending.MoveNext(); page.SetValue(game,codex);
            if(pending.MoveNext() || calls!=1) throw new Exception("Busca antiga alterou outra página.");
            Debug.Log("NACAR_SEARCH_COMMIT_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(host!=null) UnityEngine.Object.DestroyImmediate(host); }
    }
}
