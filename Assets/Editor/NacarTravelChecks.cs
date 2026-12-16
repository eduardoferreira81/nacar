using System;
using System.Collections;
using System.Reflection;
using UnityEditor;
using UnityEngine;

public static class NacarTravelChecks
{
    public static void RunFromCommandLine()
    {
        GameObject root=null;
        try
        {
            root=new GameObject("Teste das velas de Vigília");
            NacarVigiliaSails.Build(root.transform);
            var sails=root.GetComponentInChildren<NacarVigiliaSails>();
            if(sails==null || sails.GetComponentsInChildren<MeshFilter>().Length!=3)
                throw new Exception("Velas ambientais ausentes.");
            var cloth=sails.GetComponentsInChildren<MeshFilter>()[0].sharedMesh;
            if(cloth.uv.Length!=cloth.vertexCount || cloth.tangents.Length!=cloth.vertexCount ||
               sails.GetComponentsInChildren<MeshRenderer>()[0].sharedMaterial.GetTexture("_BumpMap")==null)
                throw new Exception("A vela precisa de UVs, tangentes e textura normal.");
            var bend=typeof(NacarVigiliaSails).GetMethod("Bend",BindingFlags.Instance|BindingFlags.NonPublic);
            var clock=typeof(NacarVigiliaSails).GetField("clock",BindingFlags.Instance|BindingFlags.NonPublic);
            var rest=cloth.vertices; var moved=new Vector3[rest.Length];
            clock.SetValue(sails,1.2f); bend.Invoke(sails,new object[]{rest,moved});
            bool motion=false;
            for(int i=0;i<rest.Length;i++)
            {
                if(rest[i].y>3.14f && Vector3.Distance(rest[i],moved[i])>.0001f)
                    throw new Exception("A borda presa da vela se deslocou.");
                if(Vector3.Distance(rest[i],moved[i])>.01f) motion=true;
            }
            if(!motion) throw new Exception("As velas precisam reagir ao vento.");
            var normalMethod=typeof(NacarVigiliaSails).GetMethod("BendNormals",BindingFlags.Instance|BindingFlags.NonPublic);
            var normals=cloth.normals; var bentNormals=new Vector3[normals.Length];
            normalMethod.Invoke(sails,new object[]{rest,normals,bentNormals});
            for(int i=0;i<normals.Length;i++)
                if(Mathf.Abs(bentNormals[i].magnitude-1f)>.001f ||
                   (rest[i].y>3.14f && Vector3.Distance(normals[i],bentNormals[i])>.001f))
                    throw new Exception("Normais da vela inválidas.");
            UnityEngine.Object.DestroyImmediate(root); root=null;
            var skyTexture=Resources.Load<Texture2D>("Environments/Vigilia/vigilia-sky-panorama");
            Material sky=NacarRegionalSky.Create(skyTexture);
            if(sky==null || sky.mainTexture!=skyTexture || !sky.shader.isSupported)
                throw new Exception("O céu regional precisa de panorama e shader disponíveis.");
            var skyCameraObject=new GameObject("Câmera de teste do céu",typeof(Camera));
            try
            {
                var skyCamera=skyCameraObject.GetComponent<Camera>();
                NacarRegionalSky.Apply(skyCamera,sky);
                if(skyCamera.GetComponent<Skybox>().material!=sky || skyCamera.clearFlags!=CameraClearFlags.Skybox)
                    throw new Exception("O céu precisa estar associado à câmera.");
                NacarRegionalSky.Apply(skyCamera,null);
                if(skyCamera.GetComponent<Skybox>().enabled || skyCamera.clearFlags!=CameraClearFlags.SolidColor)
                    throw new Exception("O céu regional permaneceu ativo após a troca de cena.");
            }
            finally { UnityEngine.Object.DestroyImmediate(skyCameraObject); UnityEngine.Object.DestroyImmediate(sky); }
            Vector3 start=new Vector3(2,7,-12), cameraRight=Vector3.right;
            var focus=NacarBattleCamera.Focus(0,0);
            var position=NacarBattleCamera.Position(0,0);
            var forward=(focus-position).normalized;
            if(forward.y>=0 || forward.x>=0 || forward.z<=0 ||
               NacarBattleCamera.Position(2,8)-position!=new Vector3(2,0,8) ||
               NacarBattleCamera.Focus(2,8)-focus!=new Vector3(2,0,8))
                throw new Exception("A câmera de batalha precisa acompanhar o percurso em três quartos.");
            var bossBounds=new Bounds(new Vector3(0,3,5),new Vector3(6,5,4));
            if(bossBounds.Contains(NacarBossPresentation.ClosePosition(bossBounds)) ||
               NacarBossPresentation.Letterbox(0)!=0 || NacarBossPresentation.Letterbox(1)!=0 ||
               NacarBossPresentation.Letterbox(.5f)<=0 || NacarBossPresentation.Smooth(1)!=1)
                throw new Exception("A apresentação do chefe precisa retornar à câmera de combate.");
            for(int i=1;i<3;i++)
                if(NacarFormation.Crew(i).z<=NacarFormation.Crew(i-1).z ||
                   Vector3.Distance(NacarFormation.Crew(i),NacarFormation.Crew(i-1))<2f)
                    throw new Exception("A formação precisa de profundidade e espaço entre navegantes.");
            if(NacarFormation.Enemy(0).z<=NacarFormation.Crew(2).z ||
               Vector3.Distance(NacarFormation.Enemy(0),NacarFormation.Enemy(1))<2f)
                throw new Exception("A linha inimiga precisa manter distância da tripulação.");
            for(int i=0;i<3;i++)
            {
                var original=NacarFormation.Crew(i);
                var narrow=NacarFormation.FitCauseway(original,.5f);
                if(Mathf.Abs(narrow.x)>2.5f || narrow.z!=original.z ||
                   NacarFormation.FitCauseway(original,1f)!=original)
                    throw new Exception("A formação deve caber na passagem e preservar a profundidade.");
            }
            var facing=typeof(NacarGameBootstrap).GetMethod("BattleFacing",BindingFlags.NonPublic|BindingFlags.Static);
            foreach(Vector3 direction in new[]{Vector3.forward,Vector3.back,Vector3.right})
            {
                var rotation=(Quaternion)facing.Invoke(null,new object[]{direction});
                if(Vector3.Dot(rotation*Vector3.back,direction)<.999f)
                    throw new Exception("A orientação de combate não aponta para o alvo.");
            }
            if(Vector3.Distance(NacarTravelCamera.Position(start,cameraRight,8,0),start)>.001f ||
               Vector3.Distance(NacarTravelCamera.Position(start,cameraRight,8,1),start+Vector3.forward*8)>.001f ||
               NacarTravelCamera.Position(start,cameraRight,8,.5f).y<=start.y ||
               NacarTravelCamera.Duration(8)<=NacarTravelCamera.Duration(2))
                throw new Exception("A trajetória da câmera não preservou os pontos de encontro.");
            Vector3 displacement=new Vector3(1.3f,0,4f);
            foreach(Vector3 route in new[]{displacement,new Vector3(-3,0,18),Vector3.zero})
            {
                float previous=0f;
                for(int sample=1;sample<=20;sample++)
                {
                    float progress=sample/20f;
                    float distance=NacarTravelCamera.TravelDistance(route,.6f,progress);
                    var heading=NacarTravelCamera.TravelHeading(route,.6f,progress);
                    var delta=NacarTravelCamera.RouteOffset(route,.6f,progress)-NacarTravelCamera.RouteOffset(route,.6f,progress-.001f);
                    if(distance+0.0001f<previous || (delta.sqrMagnitude>.000001f && Vector3.Dot(heading,delta.normalized)<.99f))
                        throw new Exception("Passos e orientação precisam acompanhar a curva.");
                    previous=distance;
                }
                if(previous+.001f<route.magnitude || NacarTravelCamera.TravelDistance(route,.6f,0)!=0f)
                    throw new Exception("Distância percorrida inválida.");
            }
            if(NacarTravelCamera.TravelHeading(Vector3.zero,0,.5f)!=Vector3.zero)
                throw new Exception("Percurso parado não deve orientar a caminhada.");
            Quaternion framing=Quaternion.Euler(24,12,0);
            Quaternion straightLead=NacarTravelCamera.Rotation(framing,Vector3.forward*8f,0f,.5f);
            if(Vector3.Dot(straightLead*Vector3.forward,Vector3.forward)<=
               Vector3.Dot(framing*Vector3.forward,Vector3.forward) ||
               Quaternion.Angle(framing,NacarTravelCamera.Rotation(framing,Vector3.forward*8f,0f,1f))>.01f)
                throw new Exception("A câmera precisa antecipar a próxima área e retornar ao enquadramento.");
            if(Quaternion.Angle(framing,NacarTravelCamera.Rotation(framing,displacement,-.4f,0))>.01f ||
               Quaternion.Angle(framing,NacarTravelCamera.Rotation(framing,displacement,-.4f,1))>.01f ||
               Quaternion.Angle(framing,NacarTravelCamera.Rotation(framing,Vector3.zero,0,.5f))>.01f ||
               Quaternion.Angle(framing,NacarTravelCamera.Rotation(framing,displacement,-.4f,.5f))<.1f)
                throw new Exception("A câmera precisa revelar o percurso e recuperar o enquadramento.");
            if(NacarTravelCamera.RouteOffset(displacement,-.4f,0).sqrMagnitude>.0001f ||
               Vector3.Distance(NacarTravelCamera.RouteOffset(displacement,-.4f,1),displacement)>.001f ||
               Mathf.Abs(NacarTravelCamera.RouteOffset(displacement,-.4f,.5f).x-.25f)>.001f ||
               Vector3.Distance(NacarTravelCamera.Position(start,cameraRight,displacement,-.4f,1),start+displacement)>.001f)
                throw new Exception("A curva lateral não preservou os pontos do percurso.");
            var catalog=Resources.Load<TextAsset>("Campaign/regions");
            if(catalog==null) throw new Exception("Catálogo de regiões ausente.");
            var regionType=typeof(NacarGameBootstrap).GetNestedType("CampaignRegionCatalog",BindingFlags.NonPublic);
            var regions=(Array)regionType.GetField("regions").GetValue(JsonUtility.FromJson(catalog.text,regionType));
            foreach(object region in regions)
            {
                var regionRecordType=region.GetType();
                var lateral=(float[])regionRecordType.GetField("encounterLateralOffsets").GetValue(region);
                var bends=(float[])regionRecordType.GetField("travelBends").GetValue(region);
                bool advances=(bool)regionRecordType.GetField("arenaAdvancesBetweenWaves").GetValue(region);
                var modules=(Array)regionRecordType.GetField("sceneryModules").GetValue(region);
                if(modules!=null) foreach(object module in modules)
                {
                    var mt=module.GetType();
                    int count=(int)mt.GetField("repeatCount").GetValue(module);
                    Vector3 step=(Vector3)mt.GetField("repeatOffset").GetValue(module);
                    Vector3 origin=(Vector3)mt.GetField("position").GetValue(module);
                    int seed=(int)mt.GetField("variationSeed").GetValue(module);
                    float yaw=(float)mt.GetField("yawVariation").GetValue(module);
                    float scale=(float)mt.GetField("scaleVariation").GetValue(module);
                    if(!NacarSceneryPlacement.ValidVariation(yaw,scale)) throw new Exception("Variação de cenário inválida.");
                    for(int i=0;i<count;i++)
                    {
                        var rotation=NacarSceneryPlacement.Rotation(Vector3.zero,seed,i,yaw);
                        float size=NacarSceneryPlacement.Scale(1f,seed,i,scale);
                        if(Quaternion.Angle(rotation,NacarSceneryPlacement.Rotation(Vector3.zero,seed,i,yaw))>.01f ||
                           Quaternion.Angle(Quaternion.identity,rotation)>yaw+.01f || size<1f-scale-.001f || size>1f+scale+.001f)
                            throw new Exception("Variação de cenário fora dos limites.");
                    }
                    if(!NacarSceneryPlacement.IsValid(count,step) ||
                       Vector3.Distance(NacarSceneryPlacement.Position(origin,step,count-1),origin+step*(count-1))>.001f)
                        throw new Exception("Repetição de cenário inválida no catálogo.");
                }
                if(lateral==null || lateral.Length!=3 || lateral[0]!=0 || bends==null || bends.Length!=2 ||
                   Array.Exists(lateral,v=>float.IsNaN(v) || float.IsInfinity(v) || Mathf.Abs(v)>2f) ||
                   Array.Exists(bends,v=>float.IsNaN(v) || float.IsInfinity(v) || Mathf.Abs(v)>1f) ||
                   (!advances && (Array.Exists(lateral,v=>v!=0) || Array.Exists(bends,v=>v!=0))))
                    throw new Exception("Percurso lateral inválido no catálogo.");
            }
            if(NacarSceneryPlacement.ValidVariation(float.NaN,0) || NacarSceneryPlacement.ValidVariation(0,.51f) ||
               NacarSceneryPlacement.IsValid(0,Vector3.forward) ||
               NacarSceneryPlacement.IsValid(33,Vector3.forward) ||
               NacarSceneryPlacement.IsValid(2,Vector3.zero) ||
               NacarSceneryPlacement.IsValid(1,new Vector3(float.NaN,0,0)))
                throw new Exception("Repetição inválida aceita.");
            foreach(string path in new[]{"Campaign/Scenery/BalizaVigilia","Campaign/Scenery/CondutorTormentas","Campaign/Scenery/MarcoOrbital"})
                if(Resources.Load<GameObject>(path)==null) throw new Exception("Marco de percurso ausente: "+path);
            var stepKey=typeof(NacarGameBootstrap).GetMethod("TravelFootstepKey",BindingFlags.Static|BindingFlags.NonPublic);
            foreach(string surface in new[]{"pearlstone","slate","storm"})
            {
                string key=(string)stepKey.Invoke(null,new object[]{surface});
                var clip=Resources.Load<AudioClip>("Audio/"+key);
                if(clip==null || clip.length<.1f || clip.length>.5f)
                    throw new Exception("Som de passos ausente ou inválido: "+surface);
            }
            var orbital=Resources.Load<GameObject>("Campaign/Scenery/MarcoOrbital");
            var renderers=orbital.GetComponentsInChildren<MeshRenderer>(true);
            if(renderers.Length!=3 || orbital.GetComponentsInChildren<Collider>(true).Length!=0)
                throw new Exception("Marco orbital deve usar três malhas sem colisores.");
            foreach(var renderer in renderers)
                if(renderer.sharedMaterial==null || renderer.GetComponent<MeshFilter>().sharedMesh==null ||
                   renderer.GetComponent<MeshFilter>().sharedMesh.vertexCount<4)
                    throw new Exception("Marco orbital sem geometria ou material.");
            var flags=BindingFlags.NonPublic|BindingFlags.Static;
            var type=typeof(NacarGameBootstrap);
            var blend=type.GetMethod("TravelBlend",flags);
            foreach(float endpoint in new[]{0f,1f})
                if((float)blend.Invoke(null,new object[]{endpoint})!=0f)
                    throw new Exception("A caminhada precisa terminar na pose de combate.");
            if((float)blend.Invoke(null,new object[]{.5f})<.99f)
                throw new Exception("A caminhada não atingiu a intensidade esperada.");

            var actorType=type.GetNestedType("VisualActor",BindingFlags.NonPublic);
            object actor=Activator.CreateInstance(actorType);
            var list=(IList)Activator.CreateInstance(typeof(System.Collections.Generic.List<>).MakeGenericType(actorType));
            root=new GameObject("Travel check");
            void Set(string field,object value) { actorType.GetField(field).SetValue(actor,value); }
            Transform Bone(string name,Transform parent)
            {
                var bone=new GameObject(name).transform;
                bone.SetParent(parent,false);
                return bone;
            }
            foreach(string side in new[]{"L","R"})
            {
                var thigh=Bone("thigh."+side,root.transform);
                var shin=Bone("shin."+side,thigh);
                Bone("foot."+side,shin);
            }
            Set("root",root.transform);
            Set("travelStride",.5f);
            Set("travelDistance",.3f);
            Set("home",new Vector3(0,0,.3f));
            list.Add(actor);
            type.GetMethod("ApplyTravelLegs",flags).Invoke(null,new object[]{list});
            var left=(Transform)actorType.GetField("thighLeft").GetValue(actor);
            var right=(Transform)actorType.GetField("thighRight").GetValue(actor);
            if(Quaternion.Angle(left.localRotation,Quaternion.identity)<1f ||
               Quaternion.Angle(right.localRotation,Quaternion.identity)<1f)
                throw new Exception("As pernas não receberam o passo alternado.");
            type.GetMethod("RestoreTravelLegs",flags).Invoke(null,new object[]{list});
            if(Quaternion.Angle(left.localRotation,Quaternion.identity)>.01f ||
               Quaternion.Angle(right.localRotation,Quaternion.identity)>.01f)
                throw new Exception("A pose original não foi restaurada.");
            Debug.Log("NACAR_TRAVEL_CHECKS_PASSED");
            EditorApplication.Exit(0);
        }
        catch(Exception e) { Debug.LogException(e); EditorApplication.Exit(1); }
        finally { if(root!=null) UnityEngine.Object.DestroyImmediate(root); }
    }
}
