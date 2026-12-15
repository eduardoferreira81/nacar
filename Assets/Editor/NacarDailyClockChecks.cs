using System;
using UnityEditor;
using UnityEngine;

public static class NacarDailyClockChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(NacarDailyClock.DayStamp(new DateTime(2026,12,15))!=20261215 ||
               NacarDailyClock.EffectiveDay(20261214,20261215)!=20261215 ||
               NacarDailyClock.EffectiveDay(20261216,20261215)!=20261216 ||
               NacarDailyClock.EffectiveDay(20270101,20261231)!=20270101)
                throw new Exception("Datas diárias inválidas.");
            int energy=4;
            long tick=1000;
            if(NacarDailyClock.Recharge(ref energy,ref tick,1599,20,600)!=0 || tick!=1000 || energy!=4)
                throw new Exception("Recarga antecipada.");
            if(NacarDailyClock.Recharge(ref energy,ref tick,2300,20,600)!=2 || tick!=2200 || energy!=6)
                throw new Exception("Recarga parcial.");
            if(NacarDailyClock.Recharge(ref energy,ref tick,1900,20,600)!=0 || tick!=2200 || energy!=6)
                throw new Exception("Relógio retrocedeu.");
            if(NacarDailyClock.Recharge(ref energy,ref tick,20000,20,600)!=14 || tick!=20000 || energy!=20)
                throw new Exception("Limite de energia.");
            energy-=3;
            if(NacarDailyClock.Recharge(ref energy,ref tick,20600,20,600)!=1 || energy!=18 || tick!=20600)
                throw new Exception("Recarga após gastar.");
            tick=0;
            if(NacarDailyClock.Recharge(ref energy,ref tick,21000,20,600)!=0 || tick!=21000)
                throw new Exception("Inicialização.");
            Debug.Log("NACAR_DAILY_CLOCK_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
