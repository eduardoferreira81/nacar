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
            Debug.Log("NACAR_RELIC_INVENTORY_CHECKS_PASSED"); EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
