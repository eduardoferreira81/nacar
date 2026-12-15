using System;
using UnityEditor;
using UnityEngine;

public static class NacarPassiveChecks
{
    static void Equal(int expected,int actual,string label)
    {
        if(expected!=actual) throw new Exception(label+" esperado "+expected+" recebido "+actual);
    }

    public static void RunFromCommandLine()
    {
        try
        {
            Equal(115,NacarPassiveRules.Outgoing("opening",100,90,100,200,200,false),"Abertura");
            Equal(100,NacarPassiveRules.Outgoing("opening",100,90,100,199,200,false),"Alvo ferido");
            Equal(120,NacarPassiveRules.Outgoing("last-stand",100,50,100,200,200,false),"Último fôlego");
            Equal(100,NacarPassiveRules.Outgoing("last-stand",100,51,100,200,200,false),"Acima do limite");
            Equal(112,NacarPassiveRules.Outgoing("fracture-hunter",100,90,100,200,200,true),"Ruptura");
            Equal(175,NacarPassiveRules.CriticalDamage("critical",100),"Crítico");
            Equal(150,NacarPassiveRules.CriticalDamage("opening",100),"Crítico comum");
            Equal(85,NacarPassiveRules.Incoming("steady",100,50,100),"Âncora");
            Equal(100,NacarPassiveRules.Incoming("steady",100,51,100),"Âncora inativa");
            Equal(120,NacarPassiveRules.Healing("field-care",100,50,100),"Cura");
            Equal(100,NacarPassiveRules.Healing("field-care",100,51,100),"Cura comum");
            Equal(120,NacarPassiveRules.Ward("reinforced-ward",100),"Barreira");
            Equal(0,NacarPassiveRules.Ward("reinforced-ward",0),"Barreira nula");
            var roster=Resources.Load<TextAsset>("Characters/roster");
            if(roster==null) throw new Exception("Elenco ausente.");
            foreach(string passive in new[]{"opening","last-stand","fracture-hunter","critical","field-care","reinforced-ward","steady"})
                if(!NacarPassiveRules.Valid(passive) || string.IsNullOrEmpty(NacarPassiveRules.Description(passive)) ||
                   !roster.text.Contains("\"passive\": \""+passive+"\"")) throw new Exception("Passiva ausente: "+passive);
            if(NacarPassiveRules.Valid("unknown")) throw new Exception("Passiva inválida aceita.");
            Debug.Log("NACAR_PASSIVE_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
