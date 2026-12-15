using System;
using UnityEditor;
using UnityEngine;

public static class NacarJourneyGuideChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            int step=NacarJourneyGuide.AfterVictory(NacarJourneyGuide.Battle);
            if(step!=NacarJourneyGuide.Collection) throw new Exception("Vitória não abriu a orientação da coleção.");
            step=NacarJourneyGuide.AfterCollection(step);
            if(step!=NacarJourneyGuide.Equipment || NacarJourneyGuide.AfterEquip(step,false)!=step)
                throw new Exception("Equipamento avançou sem uma relíquia equipada.");
            step=NacarJourneyGuide.AfterEquip(step,true);
            if(step!=NacarJourneyGuide.Atlas || NacarJourneyGuide.AfterAtlas(step)!=NacarJourneyGuide.Complete)
                throw new Exception("Atlas não concluiu a orientação.");
            for(int i=0;i<NacarJourneyGuide.Complete;i++)
                if(string.IsNullOrEmpty(NacarJourneyGuide.Hint(i))) throw new Exception("Orientação ausente.");
            if(NacarJourneyGuide.AfterVictory(NacarJourneyGuide.Complete)!=NacarJourneyGuide.Complete ||
               NacarJourneyGuide.Hint(NacarJourneyGuide.Complete)!="") throw new Exception("Orientação concluída reiniciada.");
            Debug.Log("NACAR_JOURNEY_GUIDE_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
