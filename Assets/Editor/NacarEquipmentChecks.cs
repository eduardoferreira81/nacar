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
            double attackGain=NacarEquipmentRecommendation.Score(10,0,0,100,200,25);
            double speedGain=NacarEquipmentRecommendation.Score(0,0,2,100,200,25);
            Check(NacarEquipmentRecommendation.Better(attackGain,speedGain) &&
                  !NacarEquipmentRecommendation.Better(0,0) &&
                  !NacarEquipmentRecommendation.Better(NacarEquipmentRecommendation.Score(-5,-10,-1,100,200,25),0) &&
                  NacarEquipmentRecommendation.Score(1,1,1,0,0,0)>0,"Recomendação de equipamento");
            var candidates=new[]{
                new NacarRelicInventory.Entry{index=0,owner=-1,slot="Lente",rarity="Maré",attack=8},
                new NacarRelicInventory.Entry{index=1,owner=-1,slot="Lente",rarity="Vela",attack=10},
                new NacarRelicInventory.Entry{index=2,owner=3,slot="Casco",rarity="Maré",health=20},
                new NacarRelicInventory.Entry{index=3,owner=-1,slot="Selo",rarity="Maré",attack=4},
                new NacarRelicInventory.Entry{index=4,owner=7,slot="Selo",rarity="Maré",attack=1000},
                new NacarRelicInventory.Entry{index=5,owner=-2,slot="Legado",attack=1000}};
            var bestSet=NacarEquipmentRecommendation.BestSet(candidates,3,set=>
            {
                int matching=0;
                foreach(var a in set)
                {
                    int count=0;
                    foreach(var b in set) if(a.rarity==b.rarity) count++;
                    matching=Math.Max(matching,count);
                }
                int attack=100;
                foreach(var e in set) attack+=e.attack;
                return NacarEquipmentRules.WithBonus(attack,0,NacarEquipmentRules.AttackResonance(matching));
            });
            Check(bestSet.Count==3 && bestSet.Contains(0) && bestSet.Contains(2) && bestSet.Contains(3),
                "Conjunto considera ressonância e preserva peças de terceiros");
            Check(NacarEquipmentRecommendation.BestSet(new NacarRelicInventory.Entry[0],3,set=>0).Count==0,
                "Conjunto vazio");
            var upgraded=NacarEquipmentRules.Upgrade(seal,0);
            Check(upgraded.attack==5 && upgraded.health==14 && upgraded.speed==3,"Aprimoramento preserva velocidade");
            Check(NacarEquipmentRules.UpgradeCost(0)==40 && NacarEquipmentRules.UpgradeCost(4)==200 &&
                  NacarEquipmentRules.UpgradeCost(5)==0,"Custos e limite");
            Check(NacarEquipmentRules.Upgrade(seal,5).attack==seal.attack,"Limite de aprimoramento");
            string[] tiers={"Vela","Cardume","Maré","Aurora"};
            for(int tier=0;tier<tiers.Length;tier++)
            {
                int previous=0;
                for(int salvageLevel=0;salvageLevel<=NacarEquipmentRules.MaxUpgrade;salvageLevel++)
                {
                    int value=NacarEquipmentRules.SalvageValue(tiers[tier],salvageLevel);
                    Check(value>previous && value<120+salvageLevel*40*(salvageLevel+1)/2,"Retorno de desmontagem");
                    previous=value;
                }
            }
            Check(NacarEquipmentRules.SalvageValue("Aurora",5)==215 &&
                  NacarEquipmentRules.SalvageValue("Desconhecida",0)==0 &&
                  NacarEquipmentRules.SalvageValue("Vela",-1)==0 &&
                  NacarEquipmentRules.SalvageValue("Vela",6)==0,"Limites de desmontagem");
            Check(NacarEquipmentRules.CanSalvage("Lente",-1) && NacarEquipmentRules.CanSalvage("Casco",-1) &&
                  NacarEquipmentRules.CanSalvage("Selo",-1) && !NacarEquipmentRules.CanSalvage("Selo",0) &&
                  !NacarEquipmentRules.CanSalvage("Legado",-2),"Proteção de peças equipadas e legadas");
            string upgradedSave=NacarEquipmentRules.EncodeUpgraded(1,"Selo","Maré",upgraded,2,1);
            string lockedSave=NacarEquipmentRules.EncodeLocked(1,"Selo","Maré",upgraded,2,1,true);
            Check(NacarEquipmentRules.TryDecodeLocked(lockedSave,out _,out _,out var lockedPiece,out int lockedOwner,out int lockedLevel,out bool locked) &&
                  locked && lockedOwner==2 && lockedLevel==1 && lockedPiece.attack==upgraded.attack,"Persistência da trava");
            Check(NacarEquipmentRules.TryDecodeLocked(upgradedSave,out _,out _,out _,out _,out _,out bool oldLocked) && !oldLocked,"Migração sem trava");
            Check(!NacarEquipmentRules.TryDecodeLocked(lockedSave+":erro",out _,out _,out _,out _,out _,out _),"Formato inválido");
            var entries=new[]{new NacarRelicInventory.Entry{index=0,owner=-1,slot="Selo",rarity="Vela",locked=true},
                new NacarRelicInventory.Entry{index=1,owner=-1,slot="Selo",rarity="Vela"}};
            Check(NacarRelicInventory.SalvageCandidates(entries,0).Count==1 && NacarRelicInventory.SalvageCandidates(entries,0)[0]==1 &&
                  NacarRelicInventory.View(entries,6,0,0).Count==1,"Filtro e proteção de peças travadas");
            Check(NacarEquipmentRules.TryDecodeUpgraded(upgradedSave,out string upgradedName,out string upgradedRarity,
                out var decoded,out int upgradedOwner,out int level) && level==1 && upgradedOwner==2 &&
                decoded.attack==5 && decoded.health==14 && decoded.speed==3,"Persistência v5");
            Check(NacarEquipmentRules.TryDecodeUpgraded("0:Bússola:Vela:3:0:Lente:-1:0",
                out _,out _,out _,out _,out level) && level==0,"Migração v4");
            Check(!NacarEquipmentRules.TryDecodeUpgraded(upgradedSave+":99",out _,out _,out _,out _,out _),"Formato inválido");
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
