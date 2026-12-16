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
            var occupied=new System.Collections.Generic.List<Rect>();
            Rect canvas=new Rect(-400,-200,800,400);
            Vector2 plateSize=new Vector2(134,32);
            Vector2 first=NacarNameplateLayout.Place(Vector2.zero,plateSize,canvas,occupied);
            Vector2 second=NacarNameplateLayout.Place(Vector2.zero,plateSize,canvas,occupied);
            Vector2 edge=NacarNameplateLayout.Place(new Vector2(900,900),plateSize,canvas,occupied);
            if(first==second || !canvas.Contains(edge+plateSize*.5f-Vector2.one*.01f) || occupied[0].Overlaps(occupied[1]))
                throw new Exception("Placas de combate sobrepostas ou fora da tela.");
            occupied.Clear();
            Rect header=Rect.MinMaxRect(canvas.xMin,Mathf.Lerp(canvas.yMin,canvas.yMax,.75f),canvas.xMax,canvas.yMax);
            occupied.Add(header);
            Vector2 underHeader=NacarNameplateLayout.Place(new Vector2(100,180),plateSize,canvas,occupied);
            if(occupied[1].Overlaps(header) || underHeader.y>=header.yMin)
                throw new Exception("Placa de combate sobrepõe o cabeçalho.");
            if(!NacarBattleLayout.Compact(1024,768) || !NacarBattleLayout.Compact(1280,960) ||
                NacarBattleLayout.Compact(1920,1080) || NacarBattleLayout.Compact(0,0))
                throw new Exception("Seleção de layout inválida.");
            Rect actions=NacarBattleLayout.Actions(true),roster=NacarBattleLayout.Roster(true);
            if(actions.Overlaps(roster) || actions.xMin<0 || roster.xMax>1 || roster.yMax>.5f)
                throw new Exception("Painéis compactos se sobrepõem.");
            for(int i=0;i<4;i++)
            {
                Rect quick=NacarBattleLayout.WideQuickControl(i);
                if(quick.xMin<0 || quick.xMax>1 || quick.Overlaps(NacarBattleLayout.Actions(false)) ||
                   quick.Overlaps(NacarBattleLayout.Roster(false)))
                    throw new Exception("Controle rápido fora da área disponível: "+quick);
                for(int j=0;j<i;j++)
                    if(quick.Overlaps(NacarBattleLayout.WideQuickControl(j)))
                        throw new Exception("Controles rápidos sobrepostos.");
            }
            foreach(bool compact in new[]{false,true})
            foreach(float height in new[]{360f,480f,720f})
            {
                for(int i=0;i<6;i++)
                {
                    Rect button=NacarBattleLayout.TouchUtility(compact,i,height);
                    if(button.xMin<0 || button.xMax>1 || button.yMax>(compact?.77f:.85f) ||
                       button.Overlaps(NacarBattleLayout.Actions(compact)) ||
                       button.Overlaps(NacarBattleLayout.Roster(compact)))
                        throw new Exception("Controle de toque fora da área disponível: "+button);
                    for(int j=0;j<i;j++)
                        if(button.Overlaps(NacarBattleLayout.TouchUtility(compact,j,height)))
                            throw new Exception("Controles de toque sobrepostos.");
                }
            }
            Debug.Log("NACAR_SAFE_AREA_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
