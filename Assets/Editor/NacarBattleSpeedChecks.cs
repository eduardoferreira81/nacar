using System;
using UnityEditor;
using UnityEngine;

public static class NacarBattleSpeedChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            int speed=1;
            for(int i=0;i<9;i++)
            {
                if(NacarBattleSpeed.TimeScale(false,true,speed)!=speed ||
                   NacarBattleSpeed.TimeScale(true,true,speed)!=0f ||
                   NacarBattleSpeed.TimeScale(false,false,speed)!=1f)
                    throw new Exception("Escala de tempo inválida.");
                speed=NacarBattleSpeed.Next(speed);
            }
            if(speed!=1 || NacarBattleSpeed.Normalize(-1)!=1 || NacarBattleSpeed.Normalize(4)!=1 ||
               NacarBattleSpeed.TimeScale(false,true,999)!=1f)
                throw new Exception("Ciclo de velocidade inválido.");
            Debug.Log("NACAR_BATTLE_SPEED_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
