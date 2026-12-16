using System;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static class NacarBattleIconChecks
{
    public static void Run()
    {
        try
        {
            foreach(string name in new[]{"Strike","Skill","Tactic","Guard"})
            {
                var sprite=Resources.Load<Sprite>("UI/Battle/"+name);
                if(sprite==null || sprite.rect.width<64 || sprite.rect.height<64)
                    throw new Exception("Emblema de combate ausente: "+name);
            }
            Debug.Log("NACAR_BATTLE_ICONS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
