using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarShopChecks
{
    public static void RunFromCommandLine()
    {
        try
        {
            if(NacarShopRules.EnergyGranted(20,20,10)!=0 || NacarShopRules.EnergyGranted(18,20,10)!=2 ||
               NacarShopRules.EnergyGranted(0,20,10)!=10 || NacarShopRules.EnergyGranted(10,20,-1)!=0 ||
               NacarShopRules.CanReceiveEnergyOnly(20,20,10) || !NacarShopRules.CanReceiveEnergyOnly(19,20,10))
                throw new Exception("Limite de energia da compra inválido.");
            var offers=(Array)typeof(NacarGameBootstrap).GetField("ShopOffers",BindingFlags.NonPublic|BindingFlags.Static).GetValue(null);
            if(offers.Length!=8) throw new Exception("A loja deve conter oito ofertas.");
            int packed=0;
            for(int i=0;i<offers.Length;i++)
            {
                object offer=offers.GetValue(i);
                var type=offer.GetType();
                int cost=(int)type.GetField("cost").GetValue(offer);
                int limit=(int)type.GetField("limit").GetValue(offer);
                int kind=(int)type.GetField("bundleKind").GetValue(offer);
                if(cost<=0 || limit<1 || limit>15 || (i>=4 && kind!=i-4)) throw new Exception("Oferta inválida "+i);
                if(i>=4)
                {
                    int total=0;
                    foreach(string field in new[]{"energyAmount","coreAmount","mistAmount","sealAmount"})
                    {
                        int amount=(int)type.GetField(field).GetValue(offer);
                        if(amount<0) throw new Exception("Recurso negativo.");
                        total+=amount;
                    }
                    if(total==0) throw new Exception("Pacote vazio.");
                }
                if(NacarShopRules.CanBuy(packed,i,limit,cost-1,cost)) throw new Exception("Saldo insuficiente aceito.");
                for(int n=0;n<limit;n++) packed=NacarShopRules.Record(packed,i,limit,cost,cost);
                if(NacarShopRules.Count(packed,i)!=limit || NacarShopRules.CanBuy(packed,i,limit,cost,cost))
                    throw new Exception("Limite diário inválido "+i);
            }
            for(int i=0;i<offers.Length;i++)
                if(NacarShopRules.Count(packed,i)!=(int)offers.GetValue(i).GetType().GetField("limit").GetValue(offers.GetValue(i)))
                    throw new Exception("Contadores de ofertas interferem entre si.");
            if(NacarShopRules.CanBuy(0,8,1,10,1) || NacarShopRules.CanBuy(0,0,16,10,1))
                throw new Exception("Índice ou limite inválido aceito.");
            var grant=new NacarShopRules.Grant(10,1,2,3);
            if(!NacarShopRules.CanReceive(grant,89,0,0,0) ||
                NacarShopRules.CanReceive(grant,90,0,0,0) ||
                NacarShopRules.CanReceive(grant,0,int.MaxValue,0,0) ||
                NacarShopRules.CanReceive(new NacarShopRules.Grant(-1,1,0,0),0,0,0,0) ||
                NacarShopRules.CanReceive(new NacarShopRules.Grant(0,0,0,0),0,0,0,0))
                throw new Exception("Entrega parcial ou inválida aceita.");
            for(int i=0;i<offers.Length;i++)
            {
                object offer=offers.GetValue(i);
                var delivery=(NacarShopRules.Grant)offer.GetType().GetProperty("Grant").GetValue(offer);
                if(!delivery.Valid || !NacarShopRules.CanReceive(delivery,0,0,0,0))
                    throw new Exception("Entrega inválida na oferta "+i);
            }
            Debug.Log("NACAR_SHOP_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
    }
}
