using System;
using UnityEditor;
using UnityEngine;

public static class NacarSafeAreaChecks
{
    static void Check(Rect actual,Rect expected)
    {
        if(Vector2.Distance(actual.min,expected.min)>.0001f || Vector2.Distance(actual.max,expected.max)>.0001f)
            throw new InvalidOperationException("Unexpected safe area "+actual+" expected "+expected);
    }
    public static void RunFromCommandLine()
    {
        try
        {
            Check(NacarGameBootstrap.SafeAreaAnchors(new Rect(0,0,1920,1080),1920,1080),new Rect(0,0,1,1));
            Check(NacarGameBootstrap.SafeAreaAnchors(new Rect(80,24,2240,1020),2400,1080),
                new Rect(80f/2400,24f/1080,2240f/2400,1020f/1080));
            Check(NacarGameBootstrap.SafeAreaAnchors(new Rect(),0,0),new Rect(0,0,1,1));
            Check(NacarGameBootstrap.SafeAreaAnchors(new Rect(-10,-10,210,120),200,100),new Rect(0,0,1,1));
            if(!NacarBattleLayout.Compact(1024,768) || !NacarBattleLayout.Compact(1280,960) ||
                NacarBattleLayout.Compact(1920,1080) || NacarBattleLayout.Compact(0,0))
                throw new Exception("Seleção de layout inválida.");
            Rect actions=NacarBattleLayout.Actions(true),roster=NacarBattleLayout.Roster(true);
            if(actions.Overlaps(roster) || actions.xMin<0 || roster.xMax>1 || roster.yMax>.5f)
                throw new Exception("Painéis compactos se sobrepõem.");
            Debug.Log("NACAR_SAFE_AREA_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
