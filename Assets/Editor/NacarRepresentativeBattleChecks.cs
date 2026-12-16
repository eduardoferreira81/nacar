using System;
using System.Linq;
using System.Reflection;
using System.Collections;
using UnityEditor;
using UnityEditor.Animations;
using UnityEngine;

// Verify the representative battle uses real skinned models and working poses.
public static class NacarRepresentativeBattleChecks
{
    public static void Run()
    {
        GameObject host=null;
        try
        {
            var mobile=Resources.Load<GameObject>("Characters/Models/NemiFinal/NemiMobile");
            var desktop=Resources.Load<GameObject>("Characters/Models/NemiFinal/NemiPrototype");
            if(mobile==null || desktop==null) throw new Exception("Versão móvel ausente.");
            var mobileSkin=mobile.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(r=>r.sharedMesh.vertexCount).First();
            var desktopSkin=desktop.GetComponentsInChildren<SkinnedMeshRenderer>(true).OrderByDescending(r=>r.sharedMesh.vertexCount).First();
            if(mobileSkin.sharedMesh.vertexCount>=desktopSkin.sharedMesh.vertexCount || mobileSkin.bones.Length<15 ||
               mobile.GetComponentInChildren<Animator>(true).runtimeAnimatorController!=desktop.GetComponentInChildren<Animator>(true).runtimeAnimatorController)
                throw new Exception("Redução móvel ou controlador inválido.");
            var mobileNames=mobile.GetComponentsInChildren<Renderer>(true).Select(r=>r.name).ToArray();
            foreach(var renderer in desktop.GetComponentsInChildren<Renderer>(true))
                if(!mobileNames.Contains(renderer.name)) throw new Exception("Parte móvel ausente: "+renderer.name);
            host=new GameObject("Representative battle validation");
            var game=host.AddComponent<NacarGameBootstrap>();
            var type=typeof(NacarGameBootstrap);
            const BindingFlags instance=BindingFlags.Instance|BindingFlags.NonPublic;
            object Get(string name)=>type.GetField(name,instance).GetValue(game);
            void Set(string name,object value)=>type.GetField(name,instance).SetValue(game,value);
            void Call(string name)=>type.GetMethod(name,instance).Invoke(game,null);
            Set("armoryPreviewMode",true);
            Call("LoadGame");
            var camera=new GameObject("Validation camera",typeof(Camera));
            camera.transform.SetParent(host.transform);
            Set("gameCamera",camera.GetComponent<Camera>());
            Call("CreateWorld");
            if(Get("sharedArenaFallback")!=null || Get("arenaBackdrop")!=null)
                throw new Exception("A arena foi construída antes de entrar na batalha.");
            var crew=(System.Collections.Generic.List<int>)Get("crew");
            crew.Clear(); crew.AddRange(new[]{0,1,2});
            Set("enemyHp",new[]{120,135,0});
            type.GetMethod("SetWorldMode",instance).Invoke(game,new object[]{true,false});
            var fallback=(GameObject)Get("sharedArenaFallback");
            if(fallback==null) throw new Exception("A arena não foi construída ao entrar.");
            type.GetMethod("SetWorldMode",instance).Invoke(game,new object[]{false,true});
            type.GetMethod("SetWorldMode",instance).Invoke(game,new object[]{true,false});
            if(!ReferenceEquals(fallback,Get("sharedArenaFallback")))
                throw new Exception("A arena foi reconstruída ao retornar.");
            Call("CreateBattleActors");
            var actors=(IList)Get("actors");
            if(actors.Count!=5) throw new Exception("Formação de cinco atores ausente.");
            var actorType=type.GetNestedType("VisualActor",BindingFlags.NonPublic);
            int referenceCount=0, catalogCount=0;
            foreach(object actor in actors)
            {
                var root=(Transform)actorType.GetField("root").GetValue(actor);
                bool hostile=(bool)actorType.GetField("enemy").GetValue(actor);
                int actorId=(int)actorType.GetField("id").GetValue(actor);
                if(hostile || actorId!=0)
                {
                    if(root.GetComponentsInChildren<Renderer>(true).Length==0 ||
                       root.GetComponentsInChildren<Animator>(true).Length==0 ||
                       root.GetComponentsInChildren<Transform>(true).Any(t=>t.name=="NemiHair"))
                        throw new Exception("Modelo do catálogo ausente ou substituído pela Nemi: "+root.name);
                    catalogCount++;
                    continue;
                }
                referenceCount++;
                var skin=root.GetComponentInChildren<SkinnedMeshRenderer>(true);
                var animator=root.GetComponentInChildren<Animator>(true);
                if(skin==null || skin.sharedMesh==null || skin.bones.Length<15 ||
                   skin.sharedMaterial==null || Resources.Load<Texture2D>("Characters/Models/NemiFinal/NemiAlbedo")==null ||
                   animator==null || animator.runtimeAnimatorController==null)
                    throw new Exception("Ator "+root.name+" skin="+skin+" bones="+(skin==null?0:skin.bones.Length)+" material="+(skin==null?null:skin.sharedMaterial)+" animator="+animator+" controller="+(animator==null?null:animator.runtimeAnimatorController)+" vertices="+(skin==null?0:skin.sharedMesh.vertexCount)+" texture="+Resources.Load<Texture2D>("Characters/Models/NemiFinal/NemiAlbedo"));
                if(skin.sharedMesh.vertexCount>120000) throw new Exception("Orçamento de vértices excedido.");
                var controller=animator.runtimeAnimatorController as AnimatorController;
                foreach(string reaction in new[]{"Guard","Flinch"})
                {
                    if(controller==null || !controller.parameters.Any(p=>p.name==reaction && p.type==AnimatorControllerParameterType.Trigger) ||
                       !controller.layers[0].stateMachine.states.Any(s=>s.state.name==reaction && s.state.motion!=null && s.state.motion.name.Contains(reaction)))
                        throw new Exception("Animação de reação ausente: "+reaction);
                }
                var hairRenderer=root.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                    .FirstOrDefault(r=>r.gameObject.name=="NemiHair");
                if(hairRenderer!=null && hairRenderer.enabled==hostile)
                    throw new Exception("Silhueta inimiga não diferenciada.");
                if(root.GetComponentsInChildren<Renderer>(true).Length<2)
                    throw new Exception("Astrolábio ausente.");
                var cases=root.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                    .FirstOrDefault(r=>r.name=="NemiSurveyCases");
                if(cases==null || cases.sharedMesh.vertexCount<100 ||
                   cases.sharedMaterial==null || cases.sharedMaterial.name!="NemiChartLeather")
                    throw new Exception("Estojos de couro da cartógrafa ausentes.");
                foreach(string part in new[]{"NemiMantle","NemiMantleTrim","NemiMantleYoke","NemiMantleClasp","NemiMantleTidecoat","NemiMantleTidecoatTrim"})
                {
                    var cloth=root.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                        .FirstOrDefault(r=>r.gameObject.name==part);
                    if(cloth==null || cloth.sharedMesh==null || cloth.bones.Length==0 ||
                       cloth.sharedMaterial==null || cloth.sharedMaterial.name!=
                       ((part.Contains("Trim") || part.Contains("Clasp"))?"NemiMantleTrim":part.Contains("Tidecoat")?"NemiCoatIvory":"NemiMantle"))
                        throw new Exception("Parte do figurino ausente ou sem rig/material: "+part);
                }
                foreach(string part in new[]{"NemiShellArmor","NemiShellArmorTrim","NemiEnamelCuirass","NemiBraidBrass"})
                {
                    var armor=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).FirstOrDefault(r=>r.gameObject.name==part);
                    if(armor==null || armor.bones.Length==0 || armor.sharedMesh.vertexCount<100)
                        throw new Exception("Armadura sem malha ou rig: "+part);
                }
                foreach(string part in new[]{"NemiBrows","NemiEyeWhite","NemiIris","NemiPupil","NemiEyeLight"})
                {
                    var facial=root.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                        .FirstOrDefault(r=>r.gameObject.name.StartsWith(part));
                    if(facial==null || facial.bones.Length==0 || facial.sharedMaterial==null)
                        throw new Exception("Detalhe facial ausente: "+part);
                    string expected=part=="NemiBrows"?"NemiHair":part;
                    if(!facial.sharedMaterial.name.StartsWith(expected,StringComparison.Ordinal))
                        throw new Exception("Material facial substituído no combate: "+part+" / "+facial.sharedMaterial.name);
                }
                var shell=root.GetComponentsInChildren<SkinnedMeshRenderer>(true).First(r=>r.gameObject.name=="NemiShellArmor");
                if(!shell.sharedMaterial.name.StartsWith("NemiShellPearl",StringComparison.Ordinal))
                    throw new Exception("Material da madrepérola substituído no combate.");
                var hair=root.GetComponentsInChildren<SkinnedMeshRenderer>(true)
                    .FirstOrDefault(r=>r.gameObject.name=="NemiHair");
                if(hair==null || hair.sharedMesh.vertexCount<500 || hair.sharedMaterial==null ||
                   hair.sharedMaterial.name!="NemiHair" || hair.bones.Length==0)
                    throw new Exception("Cabelo da Nemi ausente ou sem rig.");
                actorType.GetField("attackWeight").SetValue(actor,1f);
                var flags=BindingFlags.Static|BindingFlags.NonPublic;
                var list=(IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(actorType));
                list.Add(actor);
                type.GetMethod("ApplyAttackPose",flags).Invoke(null,new object[]{list});
                if(!(bool)actorType.GetField("attackModified").GetValue(actor))
                    throw new Exception("Pose de ataque não aplicada. Ossos="+string.Join(",",skin.bones.Select(b=>b.name)));
                type.GetMethod("RestoreAttackPose",flags).Invoke(null,new object[]{list});
                if((bool)actorType.GetField("attackModified").GetValue(actor))
                    throw new Exception("Pose não restaurada.");
            }
            if(referenceCount!=1 || catalogCount!=4) throw new Exception("Seleção dos modelos incorreta.");
            Debug.Log("NACAR_REPRESENTATIVE_BATTLE_PASSED");
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); return; }
        finally { if(host!=null) UnityEngine.Object.DestroyImmediate(host); }
        EditorApplication.Exit(0);
    }
}






