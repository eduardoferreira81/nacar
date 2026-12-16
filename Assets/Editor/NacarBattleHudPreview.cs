using System;
using System.IO;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarBattleHudPreview
{
    const BindingFlags Flags=BindingFlags.Instance|BindingFlags.NonPublic;
    public static void RenderFromCommandLine()
    {
        EditorApplication.delayCall+=Render;
    }
    public static void RenderCompactFromCommandLine()
    {
        compactPreview=true;
        EditorApplication.delayCall+=Render;
    }
    public static void RenderStatusesFromCommandLine()
    {
        statusPreview=true;
        EditorApplication.delayCall+=Render;
    }
    public static void RenderTargetPickerFromCommandLine()
    {
        compactPreview=true; pickerPreview=true;
        EditorApplication.delayCall+=Render;
    }
    public static void RenderSupportPickerFromCommandLine()
    {
        compactPreview=true; supportPreview=true; EditorApplication.delayCall+=Render;
    }
    public static void RenderHuntContractsFromCommandLine()
    {
        compactPreview=true; huntPreview=true; EditorApplication.delayCall+=Render;
    }
    public static void RenderIntentsFromCommandLine()
    {
        intentPreview=true; compactPreview=true; EditorApplication.delayCall+=Render;
    }
    public static void RenderRetreatFromCommandLine()
    {
        retreatPreview=true; compactPreview=true; EditorApplication.delayCall+=Render;
    }
    static bool retreatPreview;
    static bool intentPreview;
    static bool statusPreview;
    static bool compactPreview;
    static bool pickerPreview;
    static bool supportPreview;
    static bool huntPreview;
    static bool bastionPreview;
    public static void RenderBastionFromCommandLine()
    {
        bastionPreview=true;
        EditorApplication.delayCall+=Render;
    }
    static void Render()
    {
        GameObject host=null,camObject=null,canvasObject=null;
        RenderTexture target=null;
        Texture2D pixels=null;
        var previous=RenderTexture.active;
        try
        {
            camObject=new GameObject("Battle HUD proof camera",typeof(Camera));
            camObject.tag="MainCamera";
            var camera=camObject.GetComponent<Camera>();
            host=new GameObject("Battle HUD proof");
            var bootstrap=host.AddComponent<NacarGameBootstrap>();
            void Set(string field,object value) { typeof(NacarGameBootstrap).GetField(field,Flags).SetValue(bootstrap,value); }
            void Invoke(string method,params object[] args) { typeof(NacarGameBootstrap).GetMethod(method,Flags).Invoke(bootstrap,args); }
            Set("gameCamera",camera); Set("armoryPreviewMode",true);
            if(compactPreview) Set("forceCompactBattlePreview",true);
            else Set("forceWideBattlePreview",true);
            Invoke("LoadGame");
            if(supportPreview)
            {
                var crew=(System.Collections.Generic.List<int>)typeof(NacarGameBootstrap).GetField("crew",Flags).GetValue(bootstrap);
                crew.Clear(); crew.AddRange(new[]{0,1,4});
            }
            Invoke("CreateWorld");
            foreach(string field in new[]{"arenaWorld","hubWorld"})
                ((GameObject)typeof(NacarGameBootstrap).GetField(field,Flags).GetValue(bootstrap)).transform.SetParent(host.transform,true);
            foreach(var light in UnityEngine.Object.FindObjectsOfType<Light>())
                if(light.name.StartsWith("Sun -")) light.transform.SetParent(host.transform,true);
            Invoke("CreateInterface");
            canvasObject=GameObject.Find("Nacar Interface");
            var canvas=canvasObject.GetComponent<Canvas>();
            canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=camera; canvas.planeDistance=1f;
            var page=typeof(NacarGameBootstrap).GetField("page",Flags);
            page.SetValue(bootstrap,Enum.Parse(page.FieldType,bastionPreview?"Bastion":huntPreview?"Hunt":"Expedition"));
            if(bastionPreview) Invoke("SetWorldMode",false,true);
            else if(huntPreview) { Set("huntPreviewContract",2); Invoke("SetWorldMode",false,true); }
            else { Invoke("StartBattle"); Invoke("SetWorldMode",true,true); }
            if(intentPreview)
            {
                Set("campaignWave",2); Set("enemyPhase",false); Set("playerResolving",false);
            }
            if(pickerPreview)
            {
                Set("enemyPhase",false); Set("playerResolving",false); Set("autoBattle",false);
                Set("targetPickerOpen",true); Set("campaignWave",2);
                Set("markedEnemy",0); Set("enemyFractureTurns",new[]{2,0}); Set("enemyDragTurns",new[]{1,0});
            }
            if(supportPreview)
            {
                Set("enemyPhase",false); Set("playerResolving",false); Set("autoBattle",false); Set("activeTurnActor",0);
                var hp=(System.Collections.Generic.Dictionary<int,int>)typeof(NacarGameBootstrap).GetField("heroHp",Flags).GetValue(bootstrap);
                hp[1]=Math.Max(1,hp[1]-35); hp[4]=Math.Max(1,hp[4]-22);
                Invoke("RequestManualSpecial");
            }
            if(retreatPreview)
            {
                Set("battleStarted",false); Set("defeatPending",true);
                Set("defeatWave",2); Set("defeatRound",7);
            }
            Invoke("RenderPage");
            if(statusPreview)
            {
                Set("markedEnemy",0); Set("enemyFractureTurns",new[]{2,0}); Set("enemyDragTurns",new[]{1,2});
            }
            Invoke("UpdateBattleNameplates");
            int width=compactPreview?1024:1440, height=compactPreview?768:810;
            target=new RenderTexture(width,height,24); camera.targetTexture=target; camera.aspect=(float)width/height;
            pixels=new Texture2D(width,height,TextureFormat.RGB24,false);
            Canvas.ForceUpdateCanvases(); camera.Render();
            RenderTexture.active=target; pixels.ReadPixels(new Rect(0,0,width,height),0,0); pixels.Apply();
            string root=Directory.GetParent(Application.dataPath).FullName;
            string output=Path.GetFullPath(Path.Combine(root,"..","..","work","ArtProof","UI"));
            Directory.CreateDirectory(output);
            File.WriteAllBytes(Path.Combine(output,bastionPreview?"nacar-bastion-interface.png":retreatPreview?"nacar-retreat.png":intentPreview?"nacar-enemy-intents.png":huntPreview?"nacar-hunt-contracts.png":supportPreview?"nacar-support-picker.png":pickerPreview?"nacar-target-picker.png":statusPreview?"nacar-battle-statuses.png":compactPreview?"nacar-battle-hud-compact.png":"nacar-battle-hud.png"),pixels.EncodeToPNG());
            Debug.Log("NACAR_BATTLE_HUD_PREVIEW_READY");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally
        {
            RenderTexture.active=previous;
            if(canvasObject!=null) UnityEngine.Object.DestroyImmediate(canvasObject);
            if(host!=null) UnityEngine.Object.DestroyImmediate(host);
            if(camObject!=null) UnityEngine.Object.DestroyImmediate(camObject);
            if(pixels!=null) UnityEngine.Object.DestroyImmediate(pixels);
            if(target!=null) { target.Release(); UnityEngine.Object.DestroyImmediate(target); }
        }
        EditorApplication.Exit(0);
    }
}
