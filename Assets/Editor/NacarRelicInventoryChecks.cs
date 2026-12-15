using System;
using System.Linq;
using UnityEditor;
using UnityEngine;

public static class NacarRelicInventoryChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            void Check(bool condition,string message) { if(!condition) throw new Exception(message); }
            var entries=new[]{
                new NacarRelicInventory.Entry{index=4,owner=-1,slot="Lente",rarity="Vela",speed=0},
                new NacarRelicInventory.Entry{index=2,owner=1,slot="Selo",rarity="Aurora",speed=4,upgrade=2},
                new NacarRelicInventory.Entry{index=7,owner=-1,slot="Casco",rarity="Maré",upgrade=3}};
            Check(NacarRelicInventory.View(entries,1,0,1).SequenceEqual(new[]{7,4}),"Bolsa");
            Check(NacarRelicInventory.View(entries,2,0,1).SequenceEqual(new[]{2}),"Navegante");
            Check(NacarRelicInventory.View(entries,3,0,1).SequenceEqual(new[]{4}) &&
                NacarRelicInventory.View(entries,4,0,1).SequenceEqual(new[]{7}) &&
                NacarRelicInventory.View(entries,5,0,1).SequenceEqual(new[]{2}),"Espaços");
            Check(NacarRelicInventory.View(entries,0,1,1).SequenceEqual(new[]{2,7,4}) &&
                NacarRelicInventory.View(entries,0,2,1).SequenceEqual(new[]{7,2,4}) &&
                NacarRelicInventory.View(entries,0,3,1)[0]==2,"Ordenação preserva índices");
            Check(NacarRelicInventory.View(entries,2,0,9).Count==0,"Filtro vazio");
            var salvage=new[]{
                new NacarRelicInventory.Entry{index=8,owner=-1,slot="Lente",rarity="Vela"},
                new NacarRelicInventory.Entry{index=3,owner=-1,slot="Casco",rarity="Cardume"},
                new NacarRelicInventory.Entry{index=4,owner=-1,slot="Selo",rarity="Maré",upgrade=1},
                new NacarRelicInventory.Entry{index=5,owner=0,slot="Lente",rarity="Vela"},
                new NacarRelicInventory.Entry{index=6,owner=-2,slot="Legado",rarity="Vela"},
                new NacarRelicInventory.Entry{index=7,owner=-1,slot="Selo",rarity="Aurora"},
                new NacarRelicInventory.Entry{index=9,owner=-1,slot="Selo",rarity="Desconhecida"}};
            Check(NacarRelicInventory.SalvageCandidates(salvage,0).SequenceEqual(new[]{8}),"Limite Vela");
            Check(NacarRelicInventory.SalvageCandidates(salvage,1).SequenceEqual(new[]{3,8}),"Limite Cardume");
            Check(NacarRelicInventory.SalvageCandidates(salvage,3).SequenceEqual(new[]{3,7,8}),"Proteção de peças");
            Check(NacarRelicInventory.SalvageCandidates(salvage,-1).Count==0,"Limite inválido");
            Debug.Log("NACAR_RELIC_INVENTORY_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
