using System;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class NacarEquipmentChecks
{
    private static void Check(bool condition,string message)
    {
        if(!condition) throw new InvalidOperationException(message);
    }

    public static void RunFromCommandLine()
    {
        try
        {
            for(int tier=0;tier<4;tier++)
                Check(NacarEquipmentRules.SailingSpeedBonus(tier)==tier+1,"Velocidade por raridade");
            Check(NacarEquipmentRules.SailingSpeedBonus(-1)==0 && NacarEquipmentRules.SailingSpeedBonus(4)==0,"Raridade inválida");
            for(int count=0;count<=3;count++)
            {
                Check(NacarEquipmentRules.VitalityResonance(count)==(count>=2?3:0),"Ressonância de vida");
                Check(NacarEquipmentRules.AttackResonance(count)==(count>=3?6:0),"Ressonância de ataque");
            }
            var lens=new NacarEquipmentRules.Piece{slot="Lente",rarity="Maré",attack=8};
            var hull=new NacarEquipmentRules.Piece{slot="Casco",rarity="Maré",health=24};
            var seal=new NacarEquipmentRules.Piece{slot="Selo",rarity="Maré",attack=4,health=12,speed=3};
            var replacement=new NacarEquipmentRules.Piece{slot="Lente",rarity="Vela",attack=4};
            var equipped=new[]{lens,hull,seal};
            Check(NacarEquipmentRules.MatchingPieces(equipped)==3,"Ressonância completa");
            var replaced=NacarEquipmentRules.AfterEquip(equipped,replacement,false);
            Check(replaced.Count==3 && NacarEquipmentRules.MatchingPieces(replaced)==2,"Troca desfaz ressonância de ataque");
            Check(NacarEquipmentRules.MatchingPieces(NacarEquipmentRules.AfterEquip(equipped,seal,true))==2,"Remoção");
            Check(NacarEquipmentRules.WithBonus(100,4,6)==110 &&
                  NacarEquipmentRules.WithBonus(100,4,0)==104,"Prévia com bônus");
            var meters=new Dictionary<int,float>();
            int winner=NacarCombatRules.AdvanceInitiative(new[]{0,1},meters,
                id=>id==0?25+NacarEquipmentRules.SailingSpeedBonus(3):28);
            Check(winner==0,"O bônus de velocidade precisa alterar a iniciativa");
            string encoded=NacarEquipmentRules.Encode(3,"Astrolábio","Aurora",12,48,"Selo",2,4);
            Check(NacarEquipmentRules.TryDecode(encoded,out string name,out string rarity,out int attack,
                out int health,out string slot,out int owner,out int speed),"Leitura v4");
            Check(name=="Astrolábio" && rarity=="Aurora" && attack==12 && health==48 &&
                slot=="Selo" && owner==2 && speed==4,"Preservação v4");
            Check(NacarEquipmentRules.TryDecode("0:Bússola:Vela:3:0:Lente:-1",
                out name,out rarity,out attack,out health,out slot,out owner,out speed) && speed==0,
                "Migração v3");
            Check(!NacarEquipmentRules.TryDecode("0:Inválida:Vela:3:0:Lente:-1:99",
                out name,out rarity,out attack,out health,out slot,out owner,out speed),"Velocidade inválida");
            Debug.Log("NACAR_EQUIPMENT_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
