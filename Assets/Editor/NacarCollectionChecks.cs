using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class NacarCollectionChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(!NacarCollectionRules.Matches("mare","Maré","Vigia") ||
               !NacarCollectionRules.Matches("  BRUMA ","Nemi","Bruma") ||
               NacarCollectionRules.Matches("aurora","Nemi","Bruma") ||
               !NacarCollectionRules.Matches("",null))
                throw new Exception("Busca de coleção inválida.");
            string[] names={"Nemi","Orun","Eloa"};
            string[] rarities={"Maré","Vela","Aurora"};
            int[] levels={4,9,2};
            int[] ids={0,1,2};
            int[] Sort(int order) { return NacarCollectionRules.Sort(ids,order,i=>names[i],i=>rarities[i],i=>levels[i]).ToArray(); }
            if(!Sort(0).SequenceEqual(new[]{2,0,1}) ||
               !Sort(1).SequenceEqual(new[]{2,0,1}) ||
               !Sort(2).SequenceEqual(new[]{1,0,2}))
                throw new Exception("Ordenação de coleção inválida.");
            Debug.Log("NACAR_COLLECTION_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
