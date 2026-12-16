using System;
using System.Reflection;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public static class NacarCheckpointChecks
{
    public static void RunFromCommandLine()
    {
        GameObject host=null;
        try
        {
            host=new GameObject("Checkpoint validation");
            var game=host.AddComponent<NacarGameBootstrap>();
            var flags=BindingFlags.Instance|BindingFlags.NonPublic;
            var type=typeof(NacarGameBootstrap);
            var owned=(List<int>)type.GetField("owned",flags).GetValue(game);
            owned.AddRange(new[]{0,1,2});
            var checkpoint=type.GetNestedType("BattleCheckpoint",BindingFlags.NonPublic);
            var valid=type.GetMethod("ValidCheckpoint",flags);
            string json="{\"version\":1,\"stage\":1,\"wave\":2,\"round\":4,\"active\":0,\"crew\":[0,1,2],"+
                "\"heroHealth\":[80,0,100],\"wards\":[5,0,0],\"wardOwners\":[0,0,0],\"skills\":[2,0,1],\"tactics\":[0,0,1],"+
                "\"enemies\":[50,0],\"enemySkills\":[1,0],\"drag\":[0,0],\"fracture\":[1,0],\"actorsDone\":[-1],"+
                "\"chargeNeeded\":[],\"meterIds\":[0,2,-1],\"meters\":[0,20,10]}";
            object Read(string text)=>JsonUtility.FromJson(text,checkpoint);
            bool Valid(object data)=>(bool)valid.Invoke(game,new[]{data});
            object saved=Read(json);
            if(!Valid(saved) || !Valid(Read(JsonUtility.ToJson(saved)))) throw new Exception("Ponto de retomada válido rejeitado.");
            if(Valid(Read(json.Replace("\"stage\":1","\"stage\":2"))))
                throw new Exception("Uma fase ainda bloqueada não pode ser retomada.");
            type.GetField("highestUnlockedStage",flags).SetValue(game,2);
            if(!Valid(Read(json.Replace("\"stage\":1","\"stage\":2"))))
                throw new Exception("Uma fase liberada deve poder ser retomada.");
            type.GetField("highestUnlockedStage",flags).SetValue(game,1);
            object hunt=Read(json.Replace("\"version\":1","\"version\":1,\"hunt\":true,\"huntRegion\":2,\"huntTier\":3,\"huntContract\":1"));
            type.GetField("checkpoint",flags).SetValue(game,hunt);
            type.GetMethod("ApplyCheckpointSelection",flags).Invoke(game,null);
            if(!(bool)type.GetField("huntActive",flags).GetValue(game) ||
               (int)type.GetField("huntRegion",flags).GetValue(game)!=2 ||
               (int)type.GetField("huntTier",flags).GetValue(game)!=3 ||
               (int)type.GetField("huntContract",flags).GetValue(game)!=1)
                throw new Exception("A seleção de caçada não foi restaurada antes da cena.");
            type.GetField("checkpoint",flags).SetValue(game,null);
            object campaign=Read(json.Replace("\"version\":1","\"version\":1,\"difficulty\":2"));
            type.GetField("checkpoint",flags).SetValue(game,campaign);
            type.GetMethod("ApplyCheckpointSelection",flags).Invoke(game,null);
            if((int)type.GetField("campaignDifficulty",flags).GetValue(game)!=2 ||
               (bool)type.GetField("huntActive",flags).GetValue(game))
                throw new Exception("A dificuldade da campanha não foi restaurada antes da cena.");
            type.GetField("checkpoint",flags).SetValue(game,null);
            type.GetField("campaignDifficulty",flags).SetValue(game,0);
            string encoded=NacarCheckpointCodec.Encode(json);
            if(!NacarCheckpointCodec.TryDecode(encoded,out string decoded) || decoded!=json ||
               !NacarCheckpointCodec.TryDecode(json,out decoded) || decoded!=json ||
               NacarCheckpointCodec.TryDecode(encoded.Replace("\"wave\":2","\"wave\":3"),out _) ||
               NacarCheckpointCodec.TryDecode("invalid",out _))
                throw new Exception("Verificação de integridade do ponto de retomada falhou.");
            if(Valid(Read(json.Replace("\"wave\":2","\"wave\":4"))) ||
               Valid(Read(json.Replace("\"crew\":[0,1,2]","\"crew\":[0,0,2]"))) ||
               Valid(Read(json.Replace("\"active\":0","\"active\":999"))) ||
               Valid(Read(json.Replace("\"active\":0","\"active\":1"))) ||
               Valid(Read(json.Replace("[0,20,10]","[0,200,10]"))) ||
               Valid(Read(json.Replace("\"actorsDone\":[-1]","\"actorsDone\":[-1,-1]"))) ||
               Valid(Read(json.Replace("\"chargeNeeded\":[]","\"chargeNeeded\":[0,0]"))) ||
               Valid(Read(json.Replace("\"meterIds\":[0,2,-1]","\"meterIds\":[0,1,-1]"))) ||
               Valid(Read(json.Replace("\"meterIds\":[0,2,-1]","\"meterIds\":[0,2,-2]"))) ||
               Valid(Read(json.Replace("\"meters\":[0,20,10]","\"guards\":[1],\"meters\":[0,20,10]"))) ||
               Valid(Read(json.Replace("\"meters\":[0,20,10]","\"guards\":[0,0],\"meters\":[0,20,10]"))) ||
               Valid(Read(json.Replace("\"enemies\":[50,0]","\"enemies\":[0,0]"))) || Valid(null))
                throw new Exception("Ponto de retomada inválido aceito.");
            // Exercise capture and scene reconstruction without touching the progress files.
            bool hadCheckpoint=PlayerPrefs.HasKey("nacar_battle_checkpoint");
            string oldCheckpoint=PlayerPrefs.GetString("nacar_battle_checkpoint","");
            try
            {
                void Set(string field,object value)=>type.GetField(field,flags).SetValue(game,value);
                object Get(string field)=>type.GetField(field,flags).GetValue(game);
                void Call(string method)=>type.GetMethod(method,flags).Invoke(game,null);
                Set("armoryPreviewMode",true);
                Call("LoadGame");
                var cameraObject=new GameObject("Checkpoint camera",typeof(Camera));
                cameraObject.transform.SetParent(host.transform);
                cameraObject.tag="MainCamera";
                Set("gameCamera",cameraObject.GetComponent<Camera>());
                Call("CreateWorld");
                Call("CreateInterface");
                Call("StartBattle");
                Set("activeTurnActor",0);
                var hp=(Dictionary<int,int>)Get("heroHp");
                var wards=(Dictionary<int,int>)Get("wardPoints");
                var cooldown=(Dictionary<int,int>)Get("skillCooldown");
                int remaining=hp[0]-15;
                hp[0]=remaining; wards[0]=9; cooldown[0]=2;
                var guards=(HashSet<int>)Get("guarding"); guards.Add(0);
                ((int[])Get("enemyHp"))[0]=37;
                // Preview checkpoints exist in memory only, even when a real
                // checkpoint already exists in PlayerPrefs.
                PlayerPrefs.SetString("nacar_battle_checkpoint","existing-save");
                Call("SaveBattleCheckpoint");
                if(PlayerPrefs.GetString("nacar_battle_checkpoint")!="existing-save")
                    throw new Exception("Prévia alterou o ponto de retomada real.");
                Call("ClearBattleCheckpoint");
                if(PlayerPrefs.GetString("nacar_battle_checkpoint")!="existing-save")
                    throw new Exception("Prévia apagou o ponto de retomada real.");
                Call("SaveBattleCheckpoint");
                string captured=JsonUtility.ToJson(Get("checkpoint"));
                if(!Valid(Read(captured)))
                    throw new Exception("Ponto salvo não passou na verificação de integridade.");
                hp[0]=1; wards[0]=0; cooldown[0]=0; guards.Clear();
                ((int[])Get("enemyHp"))[0]=1;
                if(!(bool)type.GetMethod("RestoreBattleCheckpoint",flags).Invoke(game,null) ||
                   hp[0]!=remaining || wards[0]!=9 || cooldown[0]!=2 || ((int[])Get("enemyHp"))[0]!=37 ||
                   (int)Get("activeTurnActor")!=0 || !guards.Contains(0) || ((System.Collections.IList)Get("actors")).Count!=5)
                    throw new Exception("Reconstrução do combate divergente.");
                var actors=(System.Collections.IList)Get("actors");
                var actorType=type.GetNestedType("VisualActor",BindingFlags.NonPublic);
                var rootField=actorType.GetField("root");
                var crewRoot=(Transform)rootField.GetValue(actors[0]);
                var enemyRoot=(Transform)rootField.GetValue(actors[actors.Count-1]);
                type.GetMethod("ReplaceWaveEnemies",flags).Invoke(game,null);
                if(actors.Count!=5 || (Transform)rootField.GetValue(actors[0])!=crewRoot ||
                   (Transform)rootField.GetValue(actors[actors.Count-1])==enemyRoot || enemyRoot.gameObject.activeSelf)
                    throw new Exception("A troca de onda precisa preservar a tripulação e substituir os inimigos.");
                foreach(int id in (List<int>)Get("crew")) hp[id]=0;
                Call("AdvanceTurn");
                if(Get("checkpoint")!=null || !(bool)Get("defeatPending") || (bool)Get("battleStarted"))
                    throw new Exception("A retirada deve descartar o ponto de retomada.");
                Call("ClearBattleCheckpoint");
                if(PlayerPrefs.GetString("nacar_battle_checkpoint")!="existing-save" || Get("checkpoint")!=null)
                    throw new Exception("Prévia alterou o ponto persistente ou manteve o ponto em memória.");
            }
            finally
            {
                if(hadCheckpoint) PlayerPrefs.SetString("nacar_battle_checkpoint",oldCheckpoint);
                else PlayerPrefs.DeleteKey("nacar_battle_checkpoint");
            }
            Debug.Log("NACAR_CHECKPOINT_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(host!=null) UnityEngine.Object.DestroyImmediate(host); }
    }
}
