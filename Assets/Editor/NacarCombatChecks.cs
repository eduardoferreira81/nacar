using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class NacarCombatChecks
{
    private static int checks;
    private static void Equal<T>(T expected,T actual,string context)
    {
        checks++;
        if(!EqualityComparer<T>.Default.Equals(expected,actual))
            throw new InvalidOperationException(context+": esperado "+expected+", recebido "+actual);
    }
    [MenuItem("Nácar/Produção/Validar regras de combate")]
    public static void Run()
    {
        checks=0;
        var history=new List<string>();
        NacarCombatRules.RecordHistory(history,null);
        NacarCombatRules.RecordHistory(history,"  ");
        Equal(0,history.Count,"Histórico vazio");
        for(int i=0;i<NacarCombatRules.HistoryLimit+5;i++) NacarCombatRules.RecordHistory(history,"Ação "+i);
        Equal(NacarCombatRules.HistoryLimit,history.Count,"Limite do histórico");
        Equal("Ação 5",history[0],"Entrada mais antiga descartada");
        Equal("Ação "+(NacarCombatRules.HistoryLimit+4),history[history.Count-1],"Ação recente preservada");
        Equal(true,NacarCombatRules.IsCritical(0f),"Crítico no limite inferior");
        Equal(true,NacarCombatRules.IsCritical(.0999f),"Crítico abaixo da chance");
        Equal(false,NacarCombatRules.IsCritical(.10f),"Golpe normal no limite");
        Equal(false,NacarCombatRules.IsCritical(-1f),"Sorteio inválido");
        Equal(false,NacarCombatRules.IsCritical(float.NaN),"Sorteio indefinido");
        Equal(150,NacarCombatRules.CriticalDamage(100),"Multiplicador crítico");
        Equal(0,NacarCombatRules.CriticalDamage(-10),"Dano crítico mínimo");
        Equal(20,NacarCombatRules.RevivalHealth(100,1),"Resgate inicial");
        Equal(30,NacarCombatRules.RevivalHealth(100,5),"Resgate aprimorado");
        Equal(20,NacarCombatRules.RevivalHealth(100,-1),"Grau mínimo de resgate");
        Equal(30,NacarCombatRules.RevivalHealth(100,99),"Grau máximo de resgate");
        Equal(0,NacarCombatRules.RevivalHealth(0,1),"Vida máxima inválida");
        Equal(1,NacarCombatRules.RevivalHealth(1,1),"Vida mínima de resgate");
        Equal(0,NacarCombatRules.TickCooldown(0),"Recarga pronta");
        Equal(0,NacarCombatRules.TickCooldown(-1),"Recarga inválida");
        Equal(1,NacarCombatRules.TickCooldown(2),"Primeiro turno do dono");
        Equal(0,NacarCombatRules.TickCooldown(NacarCombatRules.TickCooldown(2)),"Segundo turno do dono");
        Equal(2,NacarTechniqueRules.Cooldown(2,4),"Recarga antes do grau máximo");
        Equal(1,NacarTechniqueRules.Cooldown(2,5),"Recarga curta no grau máximo");
        Equal(2,NacarTechniqueRules.Cooldown(3,5),"Recarga longa no grau máximo");
        Equal(1,NacarTechniqueRules.Cooldown(1,5),"Recarga mínima");
        Equal(3,NacarTechniqueRules.BaseCooldown("revive-heal"),"Recarga de resgate");
        Equal(3,NacarTechniqueRules.BaseCooldown("relay-heal"),"Recarga de retransmissão");
        Equal(3,NacarTechniqueRules.BaseCooldown("tempo-strike"),"Recarga de ritmo");
        Equal(3,NacarTechniqueRules.BaseCooldown("ward-strike"),"Recarga de proteção");
        Equal(2,NacarTechniqueRules.BaseCooldown("strike"),"Recarga comum");
        string[] affinities={"Bruma","Nácar","Aurora","Vento"};
        for(int a=0;a<4;a++)
            for(int d=0;d<4;d++)
            {
                int delta=(d-a+4)%4;
                int relation=delta==1?1:delta==3?-1:0;
                Equal(relation,NacarCombatRules.AffinityRelation(affinities[a],affinities[d]),"Afinidade "+a+"/"+d);
                Equal(relation* -1,NacarCombatRules.AffinityRelation(affinities[d],affinities[a]),"Simetria "+a+"/"+d);
            }
        Equal(0,NacarCombatRules.AffinityRelation("desconhecida","Bruma"),"Afinidade inválida");
        Equal(120,NacarCombatRules.AdjustAffinityDamage(100,"Bruma","Nácar"),"Vantagem");
        Equal(85,NacarCombatRules.AdjustAffinityDamage(100,"Nácar","Bruma"),"Resistência");
        Equal(100,NacarCombatRules.AdjustAffinityDamage(100,"Bruma","Aurora"),"Neutro");
        Equal(210,NacarCombatRules.HitDamage(100,"Bruma","Nácar",true,true),"Afinidade, ruptura e marca");
        Equal(85,NacarCombatRules.HitDamage(100,"Nácar","Bruma",false,false),"Golpe resistido");
        Equal(0,NacarCombatRules.HitDamage(0,"Bruma","Nácar",true,true),"Golpe nulo");
        Equal(1,NacarCombatRules.SecondStrikeTarget(0,new[]{30,12}),"Segundo alvo vivo");
        Equal(0,NacarCombatRules.SecondStrikeTarget(0,new[]{30,0}),"Repetir alvo vivo");
        Equal(1,NacarCombatRules.SecondStrikeTarget(0,new[]{0,12}),"Primeiro derrotado");
        Equal(-1,NacarCombatRules.SecondStrikeTarget(0,new[]{0,0}),"Linha derrotada");
        Equal(-1,NacarCombatRules.SecondStrikeTarget(-1,new[]{10,20}),"Alvo inválido");
        int[] hp={40,90,0,100,80}, maximum={50,200,100,100,200};
        Equal(1,NacarCombatRules.HealingTarget(new[]{0,1,2,3},id=>hp[id],id=>maximum[id]),"Cura por proporção");
        Equal(4,NacarCombatRules.HealingTarget(new[]{1,4},id=>hp[id],id=>maximum[id]),"Aliado mais ferido");
        Equal(-1,NacarCombatRules.HealingTarget(new[]{2,3},id=>hp[id],id=>maximum[id]),"Sem alvo de cura");
        hp[1]=100; hp[4]=100;
        Equal(1,NacarCombatRules.HealingTarget(new[]{4,1},id=>hp[id],id=>maximum[id]),"Desempate estável");
        Equal(-1,NacarCombatRules.ScoutTarget(new int[0],id=>1f,id=>0,id=>0),"Batedor sem alvo");
        Equal(2,NacarCombatRules.ScoutTarget(new[]{0,2},id=>id==2?.2f:.9f,id=>0,id=>0),"Batedor busca feridos");
        Equal(82f,NacarCombatRules.DelayInitiative(100f,18f),"Arrasto de investida");
        Equal(0f,NacarCombatRules.DelayInitiative(8f,18f),"Ritmo mínimo");
        Equal(12f,NacarCombatRules.DelayInitiative(12f,-2f),"Atraso negativo");
        Equal(120,NacarCombatRules.ScaleHealth(120,1,1f,1f),"Vida inicial");
        Equal(172,NacarCombatRules.ScaleHealth(120,5,1.15f,.96f),"Vida composta");
        Equal(1,NacarCombatRules.ScaleHealth(0,1,1f,1f),"Vida mínima");
        Equal(-1,NacarCombatRules.SelectEnemyTarget(new int[0],id=>1f,id=>0,id=>0,1),"Sem alvo");
        Equal(2,NacarCombatRules.SelectEnemyTarget(new[]{0,2},id=>id==2?.2f:1f,id=>0,id=>0,1),"Alvo ferido");
        Equal(0,NacarCombatRules.SelectEnemyTarget(new[]{0,2},id=>1f,id=>id==0?1:-1,id=>0,1),"Vantagem elemental");
        Equal(1,NacarCombatRules.SelectEnemyTarget(new[]{3,1},id=>1f,id=>0,id=>0,0),"Desempate estável");
        Equal(2,NacarCombatRules.SelectEnemyTarget(new[]{0,2},id=>1f,id=>0,id=>id==2?10:0,0),"Sentinela busca barreira");
        var actors=new List<int>{0,1,-1};
        var meters=new Dictionary<int,float>();
        Func<int,int> speed=id=>id==0?30:id==1?20:25;
        Equal(0,NacarCombatRules.AdvanceInitiative(actors,meters,speed),"Mais rápido");
        Equal(-1,NacarCombatRules.AdvanceInitiative(actors,meters,speed),"Segundo mais rápido");
        Equal(1,NacarCombatRules.AdvanceInitiative(actors,meters,speed),"Mais lento");
        meters.Clear();
        Equal(0,NacarCombatRules.AdvanceInitiative(new List<int>{-1,0},meters,id=>25),"Desempate aliado");
        meters.Clear();
        Equal(int.MinValue,NacarCombatRules.AdvanceInitiative(new List<int>(),meters,id=>1),"Sem atores");
        meters.Clear(); meters[1]=100f; meters[0]=0f;
        Equal(1,NacarCombatRules.AdvanceInitiative(new List<int>{0,1},meters,id=>30),"Ritmo acumulado");
        meters.Clear();
        var counts=new Dictionary<int,int>{{0,0},{1,0},{-1,0}};
        for(int turn=0;turn<1100;turn++)
        {
            int actor=NacarCombatRules.AdvanceInitiative(actors,meters,speed);
            counts[actor]++;
            foreach(float meter in meters.Values)
            {
                checks++;
                if(float.IsNaN(meter) || float.IsInfinity(meter) || meter<0f)
                    throw new InvalidOperationException("Ritmo inválido na simulação.");
            }
        }
        Equal(true,Mathf.Abs(counts[0]-counts[1]*1.5f)<=2f,"Proporção rápida");
        Equal(true,Mathf.Abs(counts[-1]-counts[1]*1.25f)<=2f,"Proporção intermediária");
        meters.Clear();
        Equal(-2,NacarCombatRules.AdvanceInitiative(new List<int>{-1,-2},meters,id=>25),"Desempate inimigo estável");
        meters.Clear();
        int current=NacarCombatRules.AdvanceInitiative(actors,meters,speed);
        var before=new Dictionary<int,float>(meters);
        var forecast=NacarCombatRules.PredictTurns(actors,meters,speed,current,20);
        Equal(20,forecast.Count,"Quantidade prevista");
        Equal(current,forecast[0],"Turno atual");
        foreach(var entry in before) Equal(entry.Value,meters[entry.Key],"Previsão preserva o combate");
        for(int i=1;i<forecast.Count;i++)
            Equal(NacarCombatRules.AdvanceInitiative(actors,meters,speed),forecast[i],"Previsão "+i);
        Equal(0,NacarCombatRules.PredictTurns(new List<int>(),meters,speed,current,6).Count,"Sem previsão");
        Debug.Log("NACAR_COMBAT_CHECKS_PASSED "+checks);
    }
    public static void RunFromCommandLine()
    {
        try { Run(); EditorApplication.Exit(0); }
        catch(Exception exception){Debug.LogException(exception);EditorApplication.Exit(1);}
    }
}
