using System;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarShopDeliveryChecks
{
    public static void Run()
    {
        GameObject host=null;
        try
        {
            host=new GameObject("Shop delivery validation");
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap);
            const BindingFlags flags=BindingFlags.Instance|BindingFlags.NonPublic;
            object Get(string key)=>type.GetField(key,flags).GetValue(game);
            void Set(string key,object value)=>type.GetField(key,flags).SetValue(game,value);
            void Call(string key,params object[] args)=>type.GetMethod(key,flags).Invoke(game,args);
            Set("armoryPreviewMode",true);
            Call("LoadGame");
            var camera=new GameObject("Shop camera",typeof(Camera));
            camera.transform.SetParent(host.transform);
            Set("gameCamera",camera.GetComponent<Camera>());
            Call("CreateWorld"); Call("CreateInterface");
            var offers=(Array)type.GetField("ShopOffers",BindingFlags.Static|BindingFlags.NonPublic).GetValue(null);
            for(int i=0;i<offers.Length;i++)
            {
                object offer=offers.GetValue(i);
                var offerType=offer.GetType();
                int cost=(int)offerType.GetField("cost").GetValue(offer);
                var grant=(NacarShopRules.Grant)offerType.GetProperty("Grant").GetValue(offer);
                Set("pearls",cost*2); Set("energy",0); Set("echoCores",0);
                Set("tideMist",0); Set("skillSeals",0); Set("shopPurchases",0);
                Call("ConfirmShopOffer",i);
                if((int)Get("pearls")!=cost || (int)Get("energy")!=grant.Energy ||
                   (int)Get("echoCores")!=grant.Cores || (int)Get("tideMist")!=grant.Mist ||
                   (int)Get("skillSeals")!=grant.Seals ||
                   NacarShopRules.Count((int)Get("shopPurchases"),i)!=1)
                    throw new Exception("Entrega divergente na oferta "+i);
                Set("pearls",0);
                Call("ConfirmShopOffer",i);
                if((int)Get("pearls")!=0 || (int)Get("energy")!=grant.Energy ||
                   NacarShopRules.Count((int)Get("shopPurchases"),i)!=1)
                    throw new Exception("Compra sem saldo na oferta "+i);
            }
            Debug.Log("NACAR_SHOP_DELIVERY_PASSED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally { if(host!=null) UnityEngine.Object.DestroyImmediate(host); }
        EditorApplication.Exit(0);
    }
}
