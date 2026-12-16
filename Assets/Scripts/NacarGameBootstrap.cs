using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public sealed class NacarGameBootstrap : MonoBehaviour
{
#if UNITY_EDITOR || DEVELOPMENT_BUILD
    // Visual production review only. Combat statistics still use the roster IDs.
    [SerializeField] private bool useReferenceActorsForVisualReview;
#endif
    private enum Page { Bastion, Crew, Summon, Armory, Expedition, Codex, Journey, Settings, Campaign, Shop, Hunt }
    private enum Role { Vanguarda, Vigia, Tecela, Guardiao }
    private enum AutomaticTargetPolicy { Brecha, MenorVida, ProximoTurno, Finalizar }
#if UNITY_EDITOR
    private static readonly HashSet<string> ValidSkillProfiles = new HashSet<string>(StringComparer.Ordinal)
    {
        "strike", "barrier", "salt-ward", "heal-single", "heal-team", "relay-heal", "revive-heal", "sweep", "double-strike", "drag-strike", "recoil-strike", "fracture-strike", "mark-strike", "heavy-strike", "resonance-strike", "tempo-strike", "ward-strike"
    };
    private static readonly HashSet<string> ValidAffinities = new HashSet<string>(StringComparer.Ordinal) { "Bruma", "Nácar", "Aurora", "Vento" };
#endif

    private sealed class Hero
    {
        public int id;
        public string name;
        public string title;
        public string rarity;
        public Role role;
        public string faction;
        public string affinity;
        public Color color;
        public string portraitResource;
        public string battleArtResource;
        public string riggedModelResource;
        public string skillAnimationTrigger;
        public float riggedModelScale;
        public string skillProfile;
        public string passive;
        public int barrierBonus;
        public string skill;
        public string biography;
        public int hp;
        public int attack;
        public int speed;
        public Hero(int id, string name, string title, string rarity, Role role, string faction, string affinity, Color color, string portraitResource, string battleArtResource, string skillProfile, int barrierBonus, string skill, string biography, int hp, int attack, int speed, string riggedModelResource, string skillAnimationTrigger, float riggedModelScale)
        {
            this.id = id; this.name = name; this.title = title; this.rarity = rarity; this.role = role; this.faction = faction; this.affinity = affinity;
            this.color = color; this.portraitResource = portraitResource; this.battleArtResource = battleArtResource; this.skillProfile = skillProfile; this.barrierBonus = barrierBonus; this.skill = skill; this.biography = biography; this.hp = hp; this.attack = attack; this.speed = speed;
            this.riggedModelResource=riggedModelResource; this.skillAnimationTrigger=skillAnimationTrigger;
            this.riggedModelScale=riggedModelScale>0f?riggedModelScale:1.5f;
        }
    }

    [Serializable]
    private sealed class HeroCatalog
    {
        public HeroRecord[] heroes;
        public RarityRecord[] rarities;
    }

    [Serializable]
    private sealed class RarityRecord
    {
        public string name;
        public float chance;
        public bool guaranteeEligible;
    }

    [Serializable]
    private sealed class CampaignRegionCatalog
    {
        public CampaignRegionRecord[] regions;
    }

    [Serializable]
    private sealed class CampaignRegionRecord
    {
        public CampaignWaveRecord[] waves;
        public string[] story;
        public string key;
        public string name;
        public string shortName;
        public string backdropResource;
        public string arenaPrefabResource;
        public string skyResource;
        public string horizonStyle;
        public string horizonPrefabResource;
        public string footstepSurface;
        public bool arenaAdvancesBetweenWaves;
        public float waveAdvanceDistance;
        public float[] encounterOffsets;
        public float[] encounterLateralOffsets;
        public float[] travelBends;
        public float formationWidthScale;
        public CampaignSceneryModule[] sceneryModules;
        public string enemy0Name;
        public string enemy0Affinity;
        public string enemy0SkillName;
        public string enemy0SkillType;
        public int enemy0SkillDamage;
        public string enemy1Name;
        public string enemy1Affinity;
        public string enemy1BossName;
        public string enemyBossAffinity;
        public string bossAttackName;
        public string bossTelegraphText;
        public int bossDamage;
        public string enemy0ArtResource;
        public string enemy1ArtResource;
        public string enemy0ModelResource;
        public string enemy1ModelResource;
        public string bossModelResource;
        public float enemy0ModelScale;
        public float enemy1ModelScale;
        public float bossModelScale;
        public float enemy0Scale;
        public float enemy1Scale;
        public float enemyBossScale;
        public int enemy0PixelsPerUnit;
        public int enemy1PixelsPerUnit;
    }

    [Serializable]
    private sealed class CampaignSceneryModule
    {
        public string resource;
        public Vector3 position;
        public Vector3 rotation;
        public float scale = 1f;
        // Zero uses arena coordinates. Values 1–3 use the encounter's local origin.
        public int encounter;
        public int repeatCount = 1;
        public Vector3 repeatOffset;
        public int variationSeed;
        public float yawVariation;
        public float scaleVariation;
    }

    [Serializable]
    private sealed class CampaignWaveRecord
    {
        public string name;
        public int firstArchetype;
        public int secondArchetype;
        public float firstHealth;
        public float secondHealth;
    }

    [Serializable]
    private sealed class HeroRecord
    {
        public int id;
        public string name;
        public string title;
        public string rarity;
        public string role;
        public string faction;
        public string affinity;
        public Color color;
        public string portraitResource;
        public string battleArtResource;
        public string riggedModelResource;
        public string skillAnimationTrigger;
        public float riggedModelScale;
        public string skillProfile;
        public string passive;
        public int barrierBonus;
        public string skill;
        public string biography;
        public int hp;
        public int attack;
        public int speed;
    }

    private sealed class VisualActor
    {
        public Transform root;
        public Vector3 home;
        public Vector3 baseScale;
        public Quaternion baseRotation;
        public float phase;
        public int id;
        public bool enemy;
        public bool billboard;
        public Transform focusAura;
        public Vector3 motionOffset;
        public int motionSequence;
        public float travelStride;
        public float travelDistance;
        public Vector3 travelHeading;
        public Transform thighLeft,thighRight,shinLeft,shinRight,footLeft,footRight;
        public bool checkedLegBones;
        public Quaternion[] savedLegRotations;
        public bool legsModified;
        public Transform impactSpine,impactChest,impactHead;
        public bool impactBonesChecked,impactModified,heavyImpact;
        public float impactWeight;
        public Vector3 impactDirection;
        public Quaternion[] savedImpactRotations;
        public float fallStarted=-1f;
        public Vector3 fallDirection;
        public float attackWeight;
        public NacarAttackPose.Style attackStyle;
        public Vector3 attackDirection;
        public bool attackBonesChecked,attackModified;
        public Transform attackChest,attackSpine,attackHead,attackArm,attackForearm,attackCounterArm,attackCounterForearm;
        public Quaternion[] savedAttackRotations;
    }

    private sealed class Relic
    {
        public int id;
        public string name;
        public string rarity;
        public string detail;
        public int attack;
        public int health;
        public int speed;
        public string slot;
        public int upgrade;
        public bool locked;
        // -1 means bag, -2 preserves account-wide bonuses from older saves.
        public int equippedHero = -1;
    }

    private static Hero[] roster;
    private static RarityRecord[] rarityRates;
    private static CampaignRegionRecord[] campaignRegions;
    private static readonly Dictionary<string,GameObject> heroModelCache=new Dictionary<string,GameObject>(StringComparer.Ordinal);
    private readonly Dictionary<string,GameObject> enemyModelCache=new Dictionary<string,GameObject>();
    private static string GuaranteeRarityLabel
    {
        get { return rarityRates==null?string.Empty:string.Join("+",rarityRates.Where(rate=>rate!=null && rate.guaranteeEligible).Select(rate=>rate.name)); }
    }
    private static Hero[] Roster
    {
        get
        {
            if (roster == null) roster = LoadRoster();
            return roster;
        }
    }

    private static CampaignRegionRecord[] CampaignRegions
    {
        get
        {
            if(campaignRegions==null)
            {
                TextAsset source=Resources.Load<TextAsset>("Campaign/regions");
                CampaignRegionCatalog catalog=source==null?null:UnityEngine.JsonUtility.FromJson<CampaignRegionCatalog>(source.text);
                campaignRegions=catalog==null || catalog.regions==null?new CampaignRegionRecord[0]:catalog.regions;
                if(source==null) Debug.LogError("Catálogo de regiões ausente: Assets/Resources/Campaign/regions.json");
            }
            return campaignRegions;
        }
    }

    private CampaignRegionRecord CurrentBattleRegion()
    {
        CampaignRegionRecord[] regions=CampaignRegions;
        if(regions.Length==0) return null;
        int index=BattleRegionIndex();
        return regions[index];
    }

    private static Hero[] LoadRoster()
    {
        TextAsset source = Resources.Load<TextAsset>("Characters/roster");
        if (source == null)
        {
            Debug.LogError("Catálogo de navegantes ausente: Assets/Resources/Characters/roster.json");
            return new Hero[0];
        }

        HeroCatalog catalog = UnityEngine.JsonUtility.FromJson<HeroCatalog>(source.text);
        if (catalog == null || catalog.heroes == null)
        {
            Debug.LogError("Catálogo de navegantes inválido: campo 'heroes' ausente ou JSON malformado.");
            return new Hero[0];
        }

        rarityRates = catalog.rarities ?? new RarityRecord[0];

        var heroes = new List<Hero>(catalog.heroes.Length);
        foreach (HeroRecord record in catalog.heroes)
        {
            Role role;
            if (record == null || !Enum.TryParse(record.role, true, out role) || !Enum.IsDefined(typeof(Role), role))
            {
                Debug.LogError("Função inválida no catálogo de navegantes para " + (record == null ? "entrada vazia" : record.name) + ".");
                continue;
            }
            var hero=new Hero(record.id, record.name, record.title, record.rarity, role, record.faction, record.affinity, record.color, record.portraitResource, record.battleArtResource, record.skillProfile, record.barrierBonus, record.skill, record.biography, record.hp, record.attack, record.speed,record.riggedModelResource,record.skillAnimationTrigger,record.riggedModelScale);
            hero.passive=record.passive;
            heroes.Add(hero);
        }
        return heroes.ToArray();
    }

#if UNITY_EDITOR
    [UnityEditor.MenuItem("Nácar/Produção/Validar elenco")]
    public static void ValidateRosterForProduction()
    {
        var errors = new List<string>();
        var seenNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenSkills = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenPortraits = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenBattleArt = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var seenModels = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var presentRarities = new HashSet<string>(StringComparer.Ordinal);
        for (int i = 0; i < Roster.Length; i++)
        {
            Hero hero = Roster[i];
            if (hero == null)
            {
                errors.Add("Entrada vazia na posição " + i + ".");
                continue;
            }

            if (hero.id != i) errors.Add("ID de " + hero.name + " deve corresponder à posição " + i + ".");
            string normalizedName = NormalizeRosterName(hero.name);
            if (string.IsNullOrEmpty(normalizedName)) errors.Add("Nome ausente na posição " + i + ".");
            else if (!seenNames.Add(normalizedName)) errors.Add("Nome duplicado no elenco: " + hero.name + ".");

            string normalizedSkill = NormalizeRosterName(hero.skill);
            if (string.IsNullOrEmpty(normalizedSkill)) errors.Add(hero.name + ": habilidade ausente.");
            else if (!seenSkills.Add(normalizedSkill)) errors.Add("Nome de habilidade duplicado: " + hero.skill + ".");
            if (string.IsNullOrWhiteSpace(hero.title)) errors.Add(hero.name + ": título ausente.");
            if (string.IsNullOrWhiteSpace(hero.rarity) || !rarityRates.Any(rate=>rate!=null && rate.name==hero.rarity)) errors.Add(hero.name + ": raridade ausente ou fora do catálogo.");
            else presentRarities.Add(hero.rarity);
            if (string.IsNullOrWhiteSpace(hero.faction)) errors.Add(hero.name + ": facção ausente.");
            if (string.IsNullOrWhiteSpace(hero.affinity) || !ValidAffinities.Contains(hero.affinity)) errors.Add(hero.name + ": afinidade ausente ou fora do catálogo.");
            if (string.IsNullOrWhiteSpace(hero.biography)) errors.Add(hero.name + ": biografia ausente.");
            if (hero.hp <= 0 || hero.attack <= 0 || hero.speed <= 0) errors.Add(hero.name + ": atributos devem ser maiores que zero.");
            if (string.IsNullOrWhiteSpace(hero.skillProfile) || !ValidSkillProfiles.Contains(hero.skillProfile)) errors.Add(hero.name + ": perfil de habilidade inválido.");
            if(!NacarPassiveRules.Valid(hero.passive)) errors.Add(hero.name+": passiva inválida.");
            if (hero.role == Role.Guardiao && hero.skillProfile != "barrier" && hero.skillProfile!="salt-ward") errors.Add(hero.name + ": Guardião deve usar um perfil de barreira.");
            if (hero.skillProfile=="salt-ward" && hero.role!=Role.Guardiao) errors.Add(hero.name+": muralha exige Guardião.");
            if (hero.skillProfile == "barrier" && hero.role != Role.Guardiao) errors.Add(hero.name + ": perfil de barreira exige a função Guardião.");
            if (hero.role == Role.Tecela && hero.skillProfile != "heal-single" && hero.skillProfile != "heal-team" && hero.skillProfile != "relay-heal" && hero.skillProfile != "revive-heal") errors.Add(hero.name + ": Tecelã deve usar um perfil de cura nesta versão.");
            if (hero.skillProfile=="revive-heal" && hero.role!=Role.Tecela) errors.Add(hero.name+": resgate exige Tecelã.");
            if ((hero.skillProfile == "heal-single" || hero.skillProfile == "heal-team") && hero.role != Role.Tecela) errors.Add(hero.name + ": perfil de cura exige a função Tecelã.");
            if (hero.barrierBonus < 0) errors.Add(hero.name + ": bônus de barreira não pode ser negativo.");
            if (hero.barrierBonus > 0 && hero.role != Role.Guardiao) errors.Add(hero.name + ": bônus de barreira exige a função Guardião.");
            if (hero.color.r < 0 || hero.color.r > 1 || hero.color.g < 0 || hero.color.g > 1 || hero.color.b < 0 || hero.color.b > 1 || hero.color.a < 0 || hero.color.a > 1) errors.Add(hero.name + ": cor deve usar valores entre 0 e 1.");
            if (string.IsNullOrWhiteSpace(hero.portraitResource) || Resources.Load<Texture2D>(hero.portraitResource) == null) errors.Add(hero.name + ": retrato ausente ou não encontrado em Resources.");
            else if (!seenPortraits.Add(hero.portraitResource)) errors.Add("Retrato reutilizado por mais de um navegante: " + hero.portraitResource + ".");
            if (string.IsNullOrWhiteSpace(hero.battleArtResource) || Resources.Load<Texture2D>(hero.battleArtResource) == null) errors.Add(hero.name + ": arte de combate ausente ou não encontrada em Resources.");
            else if (!seenBattleArt.Add(hero.battleArtResource)) errors.Add("Arte de combate reutilizada por mais de um navegante: " + hero.battleArtResource + ".");
            if(!string.IsNullOrWhiteSpace(hero.riggedModelResource))
            {
                if(!seenModels.Add(hero.riggedModelResource))
                    errors.Add(hero.name+": modelo 3D reutilizado por outro navegante: "+hero.riggedModelResource+".");
                if(float.IsNaN(hero.riggedModelScale) || float.IsInfinity(hero.riggedModelScale) || hero.riggedModelScale<=0f)
                    errors.Add(hero.name+": escala do modelo 3D inválida.");
                GameObject model=Resources.Load<GameObject>(hero.riggedModelResource);
                if(model==null) errors.Add(hero.name+": modelo 3D configurado não encontrado.");
                else
                {
                    var animator=model.GetComponentInChildren<Animator>(true);
                    if(animator==null || animator.avatar==null || !animator.avatar.isValid || model.GetComponentInChildren<SkinnedMeshRenderer>(true)==null)
                        errors.Add(hero.name+": modelo 3D sem esqueleto válido.");
                    else
                    {
                        var controller=animator.runtimeAnimatorController as UnityEditor.Animations.AnimatorController;
                        if(controller==null || string.IsNullOrWhiteSpace(hero.skillAnimationTrigger) || !controller.parameters.Any(p=>p.name==hero.skillAnimationTrigger && p.type==AnimatorControllerParameterType.Trigger))
                            errors.Add(hero.name+": gatilho de animação não encontrado no modelo 3D.");
                        else
                        {
                            var states=controller.layers.SelectMany(layer=>layer.stateMachine.states).Select(state=>state.state).ToArray();
                            var idle=states.FirstOrDefault(state=>state.name=="Idle");
                            var action=states.FirstOrDefault(state=>state.name==hero.skillAnimationTrigger);
                            if(idle==null || !(idle.motion is AnimationClip) || idle.motion.averageDuration<=0f ||
                               action==null || !(action.motion is AnimationClip) || action.motion.averageDuration<=0f)
                                errors.Add(hero.name+": clips Idle e de ação precisam conter animação.");
                        }
                        var skin=model.GetComponentInChildren<SkinnedMeshRenderer>(true);
                        if(skin!=null && (skin.sharedMesh==null || skin.bones.Length==0 || skin.sharedMesh.boneWeights.Length==0))
                            errors.Add(hero.name+": malha sem pesos ou ossos de deformação.");
                    }
                }
            }
            else errors.Add(hero.name+": modelo 3D obrigatório para a coleção jogável.");
        }

        if(rarityRates.Length==0) errors.Add("O catálogo de chances de raridade está ausente.");
        if(Mathf.Abs(rarityRates.Where(rate=>rate!=null).Sum(rate=>rate.chance)-1f)>.0001f) errors.Add("As chances das raridades devem somar 100%.");
        if(!rarityRates.Any(rate=>rate!=null && rate.guaranteeEligible)) errors.Add("Configure pelo menos uma raridade elegível à garantia.");
        var seenRarities=new HashSet<string>(StringComparer.Ordinal);
        foreach(RarityRecord rate in rarityRates)
        {
            if(rate==null || string.IsNullOrWhiteSpace(rate.name)) { errors.Add("Há uma configuração de raridade sem nome."); continue; }
            if(!seenRarities.Add(rate.name)) errors.Add("Raridade configurada mais de uma vez: " + rate.name + ".");
            if(rate.chance<0f || rate.chance>1f) errors.Add("Chance fora do intervalo 0–1 para " + rate.name + ".");
            if(rate.guaranteeEligible && rate.chance<=0f) errors.Add("Raridade elegível à garantia precisa ter chance maior que zero: " + rate.name + ".");
            if(rate.chance>0f && !presentRarities.Contains(rate.name)) errors.Add("A raridade " + rate.name + " tem chance publicada, mas nenhum navegante cadastrado.");
        }
        foreach(RarityRecord rarity in rarityRates)
            if(rarity!=null && rarity.guaranteeEligible && !presentRarities.Contains(rarity.name)) errors.Add("A raridade garantida " + rarity.name + " não tem navegantes cadastrados.");
        ValidateCampaignRegions(errors);
        ValidateAudioResources(errors);
        ValidateRiggedNemiAsset(errors);
        ValidateRiggedEshiraAsset(errors);
        ValidateRiggedSalineGuardianAsset(errors);
        ValidateRiggedBrannAsset(errors);

        if (errors.Count > 0)
        {
            throw new InvalidOperationException("Validação do elenco encontrou " + errors.Count + " problema(s):\n• " + string.Join("\n• ", errors));
        }

        Debug.Log("Conteúdo validado: " + Roster.Length + " navegantes e " + CampaignRegions.Length + " regiões de campanha com cenários e inimigos encontrados.");
    }

    private static void ValidateAudioResources(List<string> errors)
    {
        string[] keys={
            "music-bastion-tides-v02","music-expedition-current-v01","music-expedition-needles-v01",
            "music-expedition-storm-v01","music-expedition-spiral-v01","music-summon-aurora-v01",
            "ambience-bastion-v01","ambience-needles-v01","ambience-storm-v01","ambience-spiral-v01",
            "music-victory-sail-v01","ui-shell-click-v01","ui-recruit-reveal-v01",
            "combat-shell-impact-v01","combat-wake-sweep-v01","skill-current-burst-v01",
            "skill-nacre-heal-v01","skill-shell-ward-v01","combat-wave-arrival-v01",
            "combat-blade-air-v02","combat-heavy-hit-v02","combat-glass-hit-v02",
            "skill-tide-rise-v02","skill-ward-ring-v02","skill-heal-chime-v02",
            "skill-tempo-pulse-v02","skill-fracture-crack-v02",
            "combat-defeat-v01","combat-fracture-v01","combat-initiative-v01"
        };
        foreach(string key in keys)
        {
            AudioClip clip=Resources.Load<AudioClip>("Audio/"+key);
            if(clip==null || clip.length<=.05f || clip.channels<1 || clip.frequency<22050)
                errors.Add("Áudio ausente ou inválido: "+key+".");
        }
    }

    private static void ValidateRiggedBrannAsset(List<string> errors)
    {
        var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Resources/Characters/Models/BrannRigged.prefab");
        if(prefab==null) { errors.Add("Prefab 3D de Brann ausente."); return; }
        var animator=prefab.GetComponentInChildren<Animator>(true);
        var skin=prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
        if(animator==null || animator.avatar==null || !animator.avatar.isValid) errors.Add("Avatar de Brann inválido.");
        if(skin==null || skin.sharedMesh==null || skin.bones.Length<15 || skin.sharedMesh.boneWeights.Length==0) errors.Add("Malha de Brann sem skinning.");
        var controller=animator==null?null:animator.runtimeAnimatorController as UnityEditor.Animations.AnimatorController;
        if(controller==null) { errors.Add("Controller de Brann ausente."); return; }
        var states=controller.layers.SelectMany(layer=>layer.stateMachine.states).Select(item=>item.state).ToArray();
        if(!controller.parameters.Any(p=>p.name=="Attack" && p.type==AnimatorControllerParameterType.Trigger) ||
            !states.Any(s=>s.name=="Idle" && s.motion!=null) || !states.Any(s=>s.name=="Attack" && s.motion!=null)) errors.Add("Animações de Brann incompletas.");
    }

    private static void ValidateRiggedEshiraAsset(List<string> errors)
    {
        const string path="Assets/Resources/Characters/Models/EshiraRigged.prefab";
        var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(prefab==null) { errors.Add("Prefab 3D rigado de Eshira ausente: "+path+"."); return; }
        var animator=prefab.GetComponentInChildren<Animator>(true);
        if(animator==null || animator.avatar==null || !animator.avatar.isValid) errors.Add("Avatar/Animator 3D de Eshira inválido.");
        var skin=prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
        if(skin==null || skin.sharedMesh==null || skin.bones==null || skin.bones.Length<15) errors.Add("Malha 3D de Eshira sem rig esquelético suficiente.");
        else if(skin.sharedMesh.boneWeights==null || skin.sharedMesh.boneWeights.Length==0 || !skin.sharedMesh.boneWeights.Any(weight=>weight.weight0>0f || weight.weight1>0f || weight.weight2>0f || weight.weight3>0f)) errors.Add("Malha 3D de Eshira não tem pesos de skinning.");
        var controller=animator==null?null:animator.runtimeAnimatorController as UnityEditor.Animations.AnimatorController;
        if(controller==null) { errors.Add("Controller de animação de Eshira ausente."); return; }
        if(!controller.parameters.Any(parameter=>parameter.name=="Cast" && parameter.type==UnityEngine.AnimatorControllerParameterType.Trigger)) errors.Add("Controller de Eshira sem gatilho de habilidade Cast.");
        var states=controller.layers.SelectMany(layer=>layer.stateMachine.states).Select(item=>item.state).ToArray();
        if(!states.Any(state=>state.name=="Idle" && state.motion!=null)) errors.Add("Animação Idle de Eshira ausente.");
        if(!states.Any(state=>state.name=="Cast" && state.motion!=null)) errors.Add("Animação Cast de Eshira ausente.");
    }

    private static void ValidateRiggedNemiAsset(List<string> errors)
    {
        const string path="Assets/Resources/Characters/Models/NemiRigged.prefab";
        var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(prefab==null) { errors.Add("Prefab 3D rigado de Nemi ausente: "+path+"."); return; }
        var animator=prefab.GetComponentInChildren<Animator>(true);
        if(animator==null || animator.avatar==null || !animator.avatar.isValid) errors.Add("Avatar/Animator 3D de Nemi inválido.");
        var skin=prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
        if(skin==null || skin.sharedMesh==null || skin.bones==null || skin.bones.Length<15) errors.Add("Malha 3D de Nemi sem rig esquelético suficiente.");
        else if(skin.sharedMesh.boneWeights==null || skin.sharedMesh.boneWeights.Length==0 || !skin.sharedMesh.boneWeights.Any(weight=>weight.weight0>0f || weight.weight1>0f || weight.weight2>0f || weight.weight3>0f)) errors.Add("Malha 3D de Nemi não tem pesos de skinning.");
        var controller=animator==null?null:animator.runtimeAnimatorController as UnityEditor.Animations.AnimatorController;
        if(controller==null) { errors.Add("Controller de animação de Nemi ausente."); return; }
        if(!controller.parameters.Any(parameter=>parameter.name=="Cast" && parameter.type==UnityEngine.AnimatorControllerParameterType.Trigger)) errors.Add("Controller de Nemi sem gatilho de habilidade Cast.");
        var states=controller.layers.SelectMany(layer=>layer.stateMachine.states).Select(item=>item.state).ToArray();
        if(!states.Any(state=>state.name=="Idle" && state.motion!=null)) errors.Add("Animação Idle de Nemi ausente.");
        if(!states.Any(state=>state.name=="Cast" && state.motion!=null)) errors.Add("Animação Cast de Nemi ausente.");
    }

    private static void ValidateRiggedSalineGuardianAsset(List<string> errors)
    {
        const string path="Assets/Resources/Characters/Models/SalineGuardianRigged.prefab";
        var prefab=UnityEditor.AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if(prefab==null) { errors.Add("Prefab 3D rigado do Guardião de Sal ausente: "+path+"."); return; }
        var animator=prefab.GetComponentInChildren<Animator>(true);
        if(animator==null || animator.avatar==null || !animator.avatar.isValid) errors.Add("Avatar/Animator 3D do Guardião de Sal inválido.");
        var skin=prefab.GetComponentInChildren<SkinnedMeshRenderer>(true);
        if(skin==null || skin.sharedMesh==null || skin.bones==null || skin.bones.Length<15) errors.Add("Malha 3D do Guardião de Sal sem rig esquelético suficiente.");
        else if(skin.sharedMesh.boneWeights==null || skin.sharedMesh.boneWeights.Length==0 || !skin.sharedMesh.boneWeights.Any(weight=>weight.weight0>0f || weight.weight1>0f || weight.weight2>0f || weight.weight3>0f)) errors.Add("Malha 3D do Guardião de Sal não tem pesos de skinning.");
        var controller=animator==null?null:animator.runtimeAnimatorController as UnityEditor.Animations.AnimatorController;
        if(controller==null) { errors.Add("Controller de animação do Guardião de Sal ausente."); return; }
        if(!controller.parameters.Any(parameter=>parameter.name=="Attack" && parameter.type==UnityEngine.AnimatorControllerParameterType.Trigger)) errors.Add("Controller do Guardião de Sal sem gatilho Attack.");
        var states=controller.layers.SelectMany(layer=>layer.stateMachine.states).Select(item=>item.state).ToArray();
        if(!states.Any(state=>state.name=="Idle" && state.motion!=null)) errors.Add("Animação Idle do Guardião de Sal ausente.");
        if(!states.Any(state=>state.name=="Attack" && state.motion!=null)) errors.Add("Animação Attack do Guardião de Sal ausente.");
    }

    private static void ValidateCampaignRegions(List<string> errors)
    {
        var keys=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var names=new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        CampaignRegionRecord[] regions=CampaignRegions;
        if(regions.Length==0) errors.Add("O catálogo de regiões de campanha está vazio.");
        foreach(CampaignRegionRecord region in regions)
        {
            if(region==null) { errors.Add("Há uma região vazia no catálogo de campanha."); continue; }
            if(string.IsNullOrWhiteSpace(region.key) || !keys.Add(region.key)) errors.Add("Chave de região ausente ou duplicada: " + region.key + ".");
            if(string.IsNullOrWhiteSpace(region.name) || !names.Add(region.name)) errors.Add("Nome de região ausente ou duplicado: " + region.name + ".");
            if(string.IsNullOrWhiteSpace(region.shortName)) errors.Add(region.name + ": nome curto ausente.");
            if(!string.IsNullOrWhiteSpace(region.arenaPrefabResource) && Resources.Load<GameObject>(region.arenaPrefabResource)==null) errors.Add(region.name + ": prefab 3D de arena não encontrado em Resources/"+region.arenaPrefabResource+".");
            if(region.sceneryModules!=null)
                foreach(var module in region.sceneryModules)
                    if(module==null || string.IsNullOrWhiteSpace(module.resource) || Resources.Load<GameObject>(module.resource)==null || module.scale<=0f || module.encounter<0 || module.encounter>3 ||
                       !NacarSceneryPlacement.IsValid(module.repeatCount,module.repeatOffset) ||
                       !NacarSceneryPlacement.ValidVariation(module.yawVariation,module.scaleVariation))
                        errors.Add(region.name+": módulo de cenário inválido.");
            if(region.waveAdvanceDistance<=0f) errors.Add(region.name + ": distância de avanço entre ondas inválida.");
            if(float.IsNaN(region.formationWidthScale) || float.IsInfinity(region.formationWidthScale) ||
               region.formationWidthScale<0f || region.formationWidthScale>1f)
                errors.Add(region.name+": escala lateral da formação inválida.");
            ValidateEnemyModel(region.name+" / primeiro",region.enemy0ModelResource,region.enemy0ModelScale,errors);
            ValidateEnemyModel(region.name+" / segundo",region.enemy1ModelResource,region.enemy1ModelScale,errors);
            ValidateEnemyModel(region.name+" / chefe",region.bossModelResource,region.bossModelScale,errors);
            if(region.encounterOffsets==null || region.encounterOffsets.Length!=3 ||
               region.encounterOffsets.Any(v=>float.IsNaN(v) || float.IsInfinity(v)) ||
               region.encounterOffsets[0]!=0f ||
               (region.arenaAdvancesBetweenWaves
                   ? region.encounterOffsets[1]<=0f || region.encounterOffsets[2]<=region.encounterOffsets[1]
                   : region.encounterOffsets.Any(v=>v!=0f)))
                errors.Add(region.name+": configure três posições de encontro coerentes com o percurso.");
            if(region.encounterLateralOffsets!=null &&
               (region.encounterLateralOffsets.Length!=3 || region.encounterLateralOffsets[0]!=0f ||
                region.encounterLateralOffsets.Any(v=>float.IsNaN(v) || float.IsInfinity(v)) ||
                (!region.arenaAdvancesBetweenWaves && region.encounterLateralOffsets.Any(v=>v!=0f))))
                errors.Add(region.name+": deslocamentos laterais inválidos.");
            if(region.travelBends!=null &&
               (region.travelBends.Length!=2 || region.travelBends.Any(v=>float.IsNaN(v) || float.IsInfinity(v)) ||
                (!region.arenaAdvancesBetweenWaves && region.travelBends.Any(v=>v!=0f))))
                errors.Add(region.name+": curvas de percurso inválidas.");
            if(region.waves==null || region.waves.Length!=3) errors.Add(region.name+": configure três ondas.");
            else for(int i=0;i<region.waves.Length;i++)
            {
                var wave=region.waves[i];
                if(wave==null || string.IsNullOrWhiteSpace(wave.name) || wave.firstArchetype<0 || wave.firstArchetype>1 ||
                   wave.secondArchetype<0 || wave.secondArchetype>(i==2?2:1) ||
                   (i==2 && wave.secondArchetype!=2) || wave.firstHealth<=0f || wave.secondHealth<=0f)
                    errors.Add(region.name+": composição inválida na onda "+(i+1)+".");
            }
            if(string.IsNullOrWhiteSpace(region.skyResource) || Resources.Load<Texture2D>(region.skyResource)==null) errors.Add(region.name + ": céu regional ausente.");
            if(!string.IsNullOrWhiteSpace(region.horizonPrefabResource))
            {
                if(Resources.Load<GameObject>(region.horizonPrefabResource)==null) errors.Add(region.name+": prefab do horizonte 3D não encontrado em Resources/"+region.horizonPrefabResource+".");
            }
            else if(!string.IsNullOrWhiteSpace(region.horizonStyle) && region.horizonStyle!="vigilia" && region.horizonStyle!="agulhas" && region.horizonStyle!="tormentas" && region.horizonStyle!="espiral") errors.Add(region.name + ": estilo de horizonte inválido.");
            if(string.IsNullOrWhiteSpace(region.enemy0Name) || string.IsNullOrWhiteSpace(region.enemy1Name) || string.IsNullOrWhiteSpace(region.enemy1BossName)) errors.Add(region.name + ": nomes de inimigos ou chefe ausentes.");
            if(!ValidAffinities.Contains(region.enemy0Affinity) || !ValidAffinities.Contains(region.enemy1Affinity) || !ValidAffinities.Contains(region.enemyBossAffinity)) errors.Add(region.name + ": afinidade ausente ou fora do catálogo para um inimigo.");
            if(string.IsNullOrWhiteSpace(region.enemy0SkillName) || (region.enemy0SkillType!="pierce" && region.enemy0SkillType!="delay" && region.enemy0SkillType!="sweep") || region.enemy0SkillDamage<=0) errors.Add(region.name + ": técnica do primeiro inimigo inválida.");
            if(string.IsNullOrWhiteSpace(region.bossAttackName) || string.IsNullOrWhiteSpace(region.bossTelegraphText) || region.bossDamage<=0) errors.Add(region.name + ": habilidade de chefe incompleta.");
            if(region.enemy0Scale<=0f || region.enemy1Scale<=0f || region.enemyBossScale<=0f || region.enemy0PixelsPerUnit<=0 || region.enemy1PixelsPerUnit<=0) errors.Add(region.name + ": escala ou densidade das figuras inimigas inválida.");
            if(string.IsNullOrWhiteSpace(region.backdropResource) || Resources.Load<Texture2D>(region.backdropResource)==null) errors.Add(region.name + ": panorama ausente ou não encontrado em Resources.");
            if(string.IsNullOrWhiteSpace(region.enemy0ArtResource) || Resources.Load<Texture2D>(region.enemy0ArtResource)==null) errors.Add(region.name + ": arte do primeiro inimigo ausente em Resources.");
            if(string.IsNullOrWhiteSpace(region.enemy1ArtResource) || Resources.Load<Texture2D>(region.enemy1ArtResource)==null) errors.Add(region.name + ": arte do segundo inimigo ausente em Resources.");
        }
    }

    private static void ValidateEnemyModel(string label,string path,float scale,List<string> errors)
    {
        if(string.IsNullOrWhiteSpace(path)) { errors.Add(label+": modelo 3D de inimigo não configurado."); return; }
        if(float.IsNaN(scale) || float.IsInfinity(scale) || scale<=0f)
            errors.Add(label+": escala do inimigo 3D inválida.");
        var prefab=Resources.Load<GameObject>(path);
        if(prefab==null) { errors.Add(label+": modelo de inimigo ausente: "+path+"."); return; }
        var animator=prefab.GetComponentInChildren<Animator>(true);
        var controller=animator==null?null:animator.runtimeAnimatorController as UnityEditor.Animations.AnimatorController;
        if(animator==null || animator.avatar==null || !animator.avatar.isValid ||
           prefab.GetComponentInChildren<SkinnedMeshRenderer>(true)==null ||
           controller==null ||
           !controller.parameters.Any(p=>p.name=="Attack" && p.type==AnimatorControllerParameterType.Trigger) ||
           !controller.layers.SelectMany(layer=>layer.stateMachine.states)
               .Any(state=>state.state.name=="Attack" && state.state.motion is AnimationClip && state.state.motion.averageDuration>0f))
            errors.Add(label+": rig ou animação Attack inválidos: "+path+".");
    }

    private static string NormalizeRosterName(string value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        string decomposed = value.Trim().Normalize(NormalizationForm.FormD);
        var normalized = new StringBuilder(decomposed.Length);
        foreach (char character in decomposed)
        {
            if (CharUnicodeInfo.GetUnicodeCategory(character) != UnicodeCategory.NonSpacingMark)
                normalized.Append(char.ToUpperInvariant(character));
        }
        return normalized.ToString().Normalize(NormalizationForm.FormC);
    }
#endif

    private readonly Color ink = new Color(.91f,.89f,.81f);
    private readonly Color muted = new Color(.57f,.62f,.61f);
    private readonly Color gold = new Color(.83f,.69f,.40f);
    private readonly Color deep = new Color(.035f,.10f,.12f,.96f);
    private readonly Color pane = new Color(.055f,.16f,.18f,.91f);
    private readonly List<VisualActor> actors = new List<VisualActor>();
    private readonly List<VisualActor> hubActors = new List<VisualActor>();
    private readonly List<int> owned = new List<int>();
    private readonly List<int> favoriteHeroes = new List<int>();
    private bool favoritesOnly;
    private readonly List<int>[] formationPresets={new List<int>(),new List<int>(),new List<int>()};
    private bool formationPresetsOpen;
    private int comparisonCandidate=-1,comparisonSlot;
    private int pendingTraining=-1,trainingCount=1;
    private readonly List<int> crew = new List<int>();
    private readonly List<Relic> relics = new List<Relic>();
    private readonly Dictionary<int,int> equipmentResonanceCache=new Dictionary<int,int>();
    private readonly Dictionary<int,int> levels = new Dictionary<int,int>();
    private readonly Dictionary<int,int> xp = new Dictionary<int,int>();
    private readonly Dictionary<int,int> ranks = new Dictionary<int,int>();
    private readonly Dictionary<int,int> ascensions = new Dictionary<int,int>();
    private readonly Dictionary<int,int> skillRanks = new Dictionary<int,int>();
    private int pendingSkillUpgrade=-1;
    private int pendingPromotion=-1;
    private int pendingAscension=-1;
    private readonly Dictionary<int,int> heroHp = new Dictionary<int,int>();
    private readonly Dictionary<int,int> skillCooldown = new Dictionary<int,int>();
    private readonly Dictionary<int,int> tacticalCooldown = new Dictionary<int,int>();
    private readonly Dictionary<int,int> wardPoints = new Dictionary<int,int>();
    private readonly Dictionary<int,int> wardSources = new Dictionary<int,int>();
    private readonly HashSet<int> guarding = new HashSet<int>();
    private readonly Dictionary<int,GameObject> wardVisuals = new Dictionary<int,GameObject>();
    private readonly Dictionary<int,Texture2D> heroPortraits = new Dictionary<int,Texture2D>();
    private Texture2D illustratedShadowTexture;
    private Material crewContactMaterial, enemyContactMaterial;
    private bool gameInitialized, suspensionSaved;

    private void OnApplicationQuit()
    {
        if(gameInitialized && !armoryPreviewMode && !suspensionSaved) SaveGame();
    }

    private void OnApplicationPause(bool paused)
    {
        if(paused)
        {
            if(gameInitialized && !armoryPreviewMode && !suspensionSaved)
            {
                // Keep the last committed turn checkpoint while combat animations finish.
                SaveGame();
                suspensionSaved=true;
            }
        }
        else if(suspensionSaved)
        {
            suspensionSaved=false;
            int before=energy;
            int taskDay=dailyTaskDayStamp, offerDay=shopDay;
            RefreshEnergy();
            EnsureDailyTaskProgressIsCurrent();
            RefreshShopDay();
            if(before!=energy || taskDay!=dailyTaskDayStamp || offerDay!=shopDay) SaveGame();
            if(content!=null) RenderPage();
        }
    }

    private void OnDestroy()
    {
        ReleaseShowcase();
        foreach(Material sky in regionalSkies.Values) if(sky!=null) Destroy(sky);
        if(crewContactMaterial!=null) Destroy(crewContactMaterial);
        if(enemyContactMaterial!=null) Destroy(enemyContactMaterial);
        if(illustratedShadowTexture!=null) Destroy(illustratedShadowTexture);
    }
    private readonly Dictionary<int,Texture2D> heroBattleArt = new Dictionary<int,Texture2D>();
    private readonly Dictionary<int,Sprite> battleSprites = new Dictionary<int,Sprite>();
    private readonly Dictionary<string,AudioClip> audioClips = new Dictionary<string,AudioClip>();
    private readonly Dictionary<string,float> lastSfxTime = new Dictionary<string,float>();
    private static Sprite revealBurstSprite;
    private static Sprite revealRingSprite;

    private Canvas canvas;
    private GameObject showcaseWorld;
    private RenderTexture showcaseTexture;
    private Camera showcaseCamera;
    private int showcaseHero=-1;
    private const int ShowcaseLayer=31;
    private RectTransform uiSafeRoot;
    private Rect lastSafeArea;
    private bool lastCompactBattleLayout;
#if UNITY_EDITOR
    private bool forceCompactBattlePreview;
    private bool forceWideBattlePreview;
#endif
    private Vector2Int lastScreenSize;
    private RectTransform content;
    private RectTransform battleTopLayer;
    private GameObject hubWorld;
    private Transform hubCrewRoot;
    private GameObject arenaWorld;
    private readonly Dictionary<string,GameObject> regionalArenaDressing=new Dictionary<string,GameObject>(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string,GameObject> regionalArenaModels=new Dictionary<string,GameObject>(StringComparer.OrdinalIgnoreCase);
    private readonly Dictionary<string,GameObject> regionalHorizons=new Dictionary<string,GameObject>(StringComparer.OrdinalIgnoreCase);
    private string loadedArenaRegionKey;
    private readonly Dictionary<string,Material> regionalSkies=new Dictionary<string,Material>(StringComparer.OrdinalIgnoreCase);
    private GameObject sharedArenaFallback;
    private GameObject summonAltarRoot;
    private Transform summonAltarSpin;
    private Transform summonAltarOrbit;
    private Transform summonAltarCore;
    private GameObject hubBackdrop;
    private GameObject arenaBackdrop;
    private Texture2D loadedBattleBackdrop;
    private Camera gameCamera;
    private Light sun;
    private Light actorRimLight;
    private bool orthographicCameraPreview;
    private Font displayFont;
    private Font bodyFont;
    private Font bodyBoldFont;
    private Sprite uiPanelFrame;
    private Coroutine cameraShakeRoutine;
    private Coroutine cameraFocusRoutine;
    private float bossLetterbox;

    private void OnGUI()
    {
        if(bossLetterbox<=0f) return;
        Color previous=GUI.color;
        GUI.color=Color.black;
        float height=Screen.height*bossLetterbox;
        GUI.DrawTexture(new Rect(0,0,Screen.width,height),Texture2D.whiteTexture);
        GUI.DrawTexture(new Rect(0,Screen.height-height,Screen.width,height),Texture2D.whiteTexture);
        GUI.color=previous;
    }
    private Vector3 cameraImpactOffset;
    private Vector3 appliedCameraImpact;
    private bool reducedCameraMotion;
    private AudioSource musicSource;
    private AudioSource ambienceSource;
    private AudioSource fadingAmbienceSource;
    private Coroutine ambienceFade;
    private string activeAmbienceKey;
    private AudioSource fadingMusicSource;
    private AudioSource musicCueSource;
    private AudioSource sfxSource;
    private string activeMusicKey;
    private Coroutine musicFade;
    private float musicMix=1f;
    private float sfxMix=1f;
    private float skillMix=1f;
    private bool battleColorEnabled=true;
    private bool batteryRendering;
    private AudioSource skillSource;
    private Page pageBeforeSettings=Page.Bastion;
    private int journeyGuideStep;
    private readonly List<Button> footerButtons=new List<Button>();
    private readonly List<Image> footerMarkers=new List<Image>();
    private readonly List<RawImage> resourceIcons=new List<RawImage>();
    private readonly List<Text> currencyLabels=new List<Text>();
    private GameObject headerBar,footerBar;
    private Text hintText;
    private Page page = Page.Bastion;
    private int revealHeroId = -1;
    private int revealRelicId = -1;
    private bool revealDuplicate;
    private bool revealFromPearlExchange;
    [Serializable]
    private sealed class PendingReveal
    {
        public int hero=-1;
        public int relic=-1;
        public bool exchange;
        public bool duplicate;
        public bool direct;
        public bool fragments;
        public int[] batch;
        public bool[] duplicates;
    }
    private PendingReveal savedReveal;

    private void PersistReveal()
    {
        if(savedReveal==null) PlayerPrefs.DeleteKey("nacar_pending_reveal");
        else PlayerPrefs.SetString("nacar_pending_reveal",JsonUtility.ToJson(savedReveal));
        SaveGame();
    }

    private void RestoreReveal()
    {
        string raw=PlayerPrefs.GetString("nacar_pending_reveal","");
        if(string.IsNullOrEmpty(raw)) return;
        try { savedReveal=JsonUtility.FromJson<PendingReveal>(raw); }
        catch(ArgumentException) { savedReveal=null; }
        if(savedReveal==null) return;
        if(savedReveal.relic>=0 && savedReveal.relic<relics.Count)
        { revealRelicId=savedReveal.relic; page=Page.Summon; }
        else if(savedReveal.hero>=0 && savedReveal.hero<Roster.Length)
        {
            page=Page.Summon;
            revealHeroId=savedReveal.hero; selectedHero=revealHeroId;
            revealDuplicate=savedReveal.duplicate; revealFromPearlExchange=savedReveal.exchange;
            revealDirectRecruit=savedReveal.direct; revealFromFragments=savedReveal.fragments;
            revealBatchIds.Clear(); revealBatchDuplicates.Clear(); revealBatchSelected=-1;
            if(savedReveal.batch!=null && savedReveal.duplicates!=null &&
               savedReveal.batch.Length==savedReveal.duplicates.Length &&
               savedReveal.batch.All(id=>id>=0 && id<Roster.Length))
            {
                revealBatchIds.AddRange(savedReveal.batch);
                revealBatchDuplicates.AddRange(savedReveal.duplicates);
                revealBatchSelected=NacarRevealRules.FirstNew(revealBatchDuplicates);
            }
        }
        else savedReveal=null;
    }
    private readonly List<int> revealBatchIds = new List<int>();
    private readonly List<bool> revealBatchDuplicates = new List<bool>();
    private int revealBatchSelected=-1;
    private bool revealBatchAnimated;
    private bool revealBatchDetail;
    private bool revealBatchSkip;
    private GameObject crewRevealRoot;
    private int selectedHero;
    private int crewDetailTab;
    private int pendingRelic=-1;
    private int pendingRelicUpgrade=-1;
    private int pendingRelicSalvage=-1;
    private bool bulkSalvageOpen;
    private bool bestSetOpen;
    private int bulkSalvageRarity;
    private int relicFilter,relicOrder;
    private float relicScrollPosition=1f;
    private GameObject equipmentDialog;
    private GameObject recruitDialog;
    private int crewRoleFilter=-1;
    private string crewSearch="",codexSearch="";
    private int crewSort,codexSort;
    private float crewScrollPosition=1f;
    private int codexRoleFilter=-1;
    private int codexOwnershipFilter=0;
    private int codexSelected=-1;
    private int pendingRecruit=-1;
    private int fragmentTarget=-1;
    private bool revealFromFragments;
    private readonly Dictionary<int,int> fragmentCounts=new Dictionary<int,int>();
    private bool revealDirectRecruit;
    private float codexScrollPosition=1f;
    private int selectedTarget;
    private GameObject targetMarker;
    private bool targetPickerOpen;
    private bool supportPickerOpen;
    private int supportTarget=-1;
    private AutomaticTargetPolicy automaticTargetPolicy;
    private readonly List<int> roundTurnOrder = new List<int>();
    private readonly Dictionary<int,BattleNameplate> battleNameplates=new Dictionary<int,BattleNameplate>();
    private sealed class BattleNameplate
    {
        public RectTransform root,fill,ward;
        public Text label,status;
        public Image frame;
        public int seen,hp=-1,max=-1,shield=-1;
        public bool active;
    }
    private readonly Dictionary<int,float> combatTurnMeters = new Dictionary<int,float>();
    private readonly HashSet<int> actorsThisRound = new HashSet<int>();
    private int activeTurnActor = int.MinValue;
    private int round = 1;
    private int campaignWave = 1;
    private int stage = 1;
    private bool huntActive;
    private int huntRegion;
    private int huntTier=1;
    private int huntPreviewRegion;
    private int huntPreviewTier=1;
    private int huntContract, huntPreviewContract;
    private int CombatStage { get { return huntActive?huntRegion*StagesPerRegion+1:stage; } }
    private int CombatRoute { get { return huntActive?CombatStage+Mathf.Clamp(huntTier-1,0,StagesPerRegion-1):stage; } }
    private int HuntBest(int region) { return Mathf.Clamp(PlayerPrefs.GetInt("nacar_hunt_best_"+region,0),0,NacarExpeditionRules.MaxTier); }
    private bool HuntRegionUnlocked(int region) { return region>=0 && region<CampaignRegions.Length && highestUnlockedStage>=region*StagesPerRegion+1; }
    private const int StagesPerRegion=7;
    private sealed class RouteCondition
    {
        public string name,description;
        public float health,damage;
        public RouteCondition(string name,string description,float health,float damage)
        { this.name=name; this.description=description; this.health=health; this.damage=damage; }
    }
    private static readonly RouteCondition[] RouteConditions={
        new RouteCondition("Rota livre","Condições normais.",1f,1f),
        new RouteCondition("Casco reforçado","Inimigos têm 15% mais vida.",1.15f,1f),
        new RouteCondition("Vento cortante","Inimigos causam 12% mais dano.",1f,1.12f),
        new RouteCondition("Maré espessa","Inimigos têm 22% mais vida e 5% mais dano.",1.22f,1.05f),
        new RouteCondition("Corrente hostil","Inimigos causam 20% mais dano.",1f,1.20f),
        new RouteCondition("Cerco","Inimigos têm 15% mais vida e 15% mais dano.",1.15f,1.15f),
        new RouteCondition("Travessia extrema","Inimigos têm 25% mais vida e 20% mais dano.",1.25f,1.20f)
    };
    private int previewRoute;
    private bool sweepConfirmation;
    private bool campaignStoryOpen;
    private int storyWave;
    private int sweepCount=1;
    private int victoryBatchCount=1;
    private float campaignAtlasScroll=1f;
    private RouteCondition CurrentRouteCondition { get { return RouteConditions[Mathf.Clamp((CombatRoute-1)%StagesPerRegion,0,RouteConditions.Length-1)]; } }
    private int RouteEnemyDamage(int damage) { return Mathf.RoundToInt(damage*CurrentRouteCondition.damage*(huntActive?NacarExpeditionRules.Damage(huntTier):NacarCampaignDifficulty.Damage(campaignDifficulty))); }
    private int highestUnlockedStage=1;
    private int campaignDifficulty, previewDifficulty;
    private readonly int[] difficultyProgress={1,1,1};
    private int DifficultyProgress(int difficulty) { return difficulty==0?highestUnlockedStage:difficultyProgress[NacarCampaignDifficulty.Clamp(difficulty)]; }
    private bool DifficultyUnlocked(int difficulty)
    {
        if(difficulty==0) return true;
        if(difficulty<0 || difficulty>=NacarCampaignDifficulty.Count) return false;
        return NacarCampaignDifficulty.Unlocked(difficulty,PlayerPrefs.GetInt(NacarCampaignDifficulty.StarsKey(CampaignStageCount,difficulty-1),0)>0);
    }
    private int CampaignStageCount { get { return CampaignRegions.Length*StagesPerRegion; } }
    private readonly int[] enemySkillCooldown=new int[NacarRouteRules.EnemySlots];
    private const int MaxEnergy=20;
    private const int ExpeditionEnergyCost=3;
    private const long EnergyRechargeSeconds=600;
    private int energy=18;
    private long energyLastRechargeUnix;
    private int highestObservedDay;
    private int journeyContractClaimedDay;
    private int dailyTaskDayStamp;
    private int dailySummonCount;
    private int dailyImprovementCount;
    private int dailyTaskClaimedMask;
    private int loginCalendarClaims, loginCalendarDay;
    private bool loginCalendarOpen;
    private int shopDay;
    private int shopPurchases;
    private int pendingShopOffer=-1;
    private bool shopBundles;
    private int pendingSummonAction=-1;
    private bool summonOddsOpen;
    private bool summonOddsGuaranteed;
    private bool summonRelicOdds;
    private bool summonBundleOdds;
    private float summonOddsScroll=1f;
    private GameObject summonDialog;
    private sealed class ShopOffer
    {
        public string name,description;
        public int cost,limit,amount;
        public int bundleKind=-1, energyAmount, coreAmount, mistAmount, sealAmount;
        private NacarShopRules.Grant grant;
        public ShopOffer(string name,string description,int cost,int limit,int amount,int resource)
        {
            this.name=name; this.description=description; this.cost=cost; this.limit=limit; this.amount=amount;
            grant=new NacarShopRules.Grant(resource==0?amount:0,resource==1?amount:0,
                resource==2?amount:0,resource==3?amount:0);
        }
        public ShopOffer(string name,string description,int cost,int limit,int bundleKind,int energy,int cores,int mist,int seals)
        {
            this.name=name; this.description=description; this.cost=cost; this.limit=limit;
            this.bundleKind=bundleKind; energyAmount=energy; coreAmount=cores; mistAmount=mist; sealAmount=seals;
            grant=new NacarShopRules.Grant(energy,cores,mist,seals);
        }
        public NacarShopRules.Grant Grant => grant;
    }
    private static readonly ShopOffer[] ShopOffers={
        new ShopOffer("Carga de Energia","Adiciona 10 à reserva de energia.",160,2,10,0),
        new ShopOffer("Núcleos de Eco","Materiais para promover navegantes.",180,3,2,1),
        new ShopOffer("Bruma de Ascensão","Materiais para ascender navegantes.",160,3,2,2),
        new ShopOffer("Selos de Técnica","Materiais para aprimorar habilidades.",140,3,2,3),
        new ShopOffer("Pacote de Expedição","10 Energia, 1 Núcleo de Eco e 1 Selo de Técnica.",260,2,0,10,1,0,1),
        new ShopOffer("Pacote de Ascensão","3 Brumas de Ascensão e 2 Núcleos de Eco.",390,2,1,0,2,3,0),
        new ShopOffer("Pacote de Técnicas","4 Selos de Técnica e 1 Bruma de Ascensão.",320,2,2,0,0,1,4),
        new ShopOffer("Reserva da Tripulação","10 Energia, 2 Brumas e 2 Selos de Técnica.",420,1,3,10,0,2,2)
    };
    private bool victoryDailyContractReward;
    private int victoryRelicId=-1;
    private int relicMilestoneStage;
    private bool armoryPreviewMode;
    private int shells = 420;
    private int pearls = 8;
    private int echoCores = 2;
    private int tideMist = 3;
    private int skillSeals = 4;
    private int summons = 0;
    private int enemiesAlive = 2;
    private int[] enemyHp = { 120, 135 };
    private int[] enemyDragTurns = new int[NacarRouteRules.EnemySlots];
    private int[] enemyFractureTurns = new int[NacarRouteRules.EnemySlots];
    private int markedEnemy = -1;
    private bool bossAttackCharged;
    private readonly HashSet<int> bossChargeActorsNeeded = new HashSet<int>();
    private GameObject bossChargeVisual;
    private Transform bossChargeOuter;
    private Transform bossChargeInner;
    private bool enemyPhase;
    private bool playerResolving;
    private bool autoBattle;
    private int battleSpeed=1;
    private Coroutine autoBattleRoutine;
    private int battleSession;
    private NacarBattlePerformance performance=new NacarBattlePerformance();
    private readonly List<string> combatHistory=new List<string>();
    private bool combatHistoryOpen;
    private bool battleOptionsOpen;
    private int combatHistoryPage;
    [Serializable]
    private sealed class BattleCheckpoint
    {
        public int version=1,stage,huntRegion,huntTier,huntContract,wave,round,active,selected,marked,difficulty;
        public bool hunt,bossCharged,revivalUsed;
        public int[] crew,heroHealth,wards,wardOwners,skills,tactics,enemies,enemySkills,drag,fracture,actorsDone,chargeNeeded,meterIds,guards;
        public float[] meters;
        public string[] history;
        public NacarBattlePerformance performance;
    }
    private BattleCheckpoint checkpoint;
    private bool revivalUsed;

    private bool ValidCheckpoint(BattleCheckpoint c)
    {
        if(c!=null && c.version==1 && c.enemies!=null && c.enemies.Length==2 &&
           c.enemySkills!=null && c.enemySkills.Length==2 && c.drag!=null && c.drag.Length==2 && c.fracture!=null && c.fracture.Length==2)
        {
            Array.Resize(ref c.enemies,NacarRouteRules.EnemySlots);
            Array.Resize(ref c.enemySkills,NacarRouteRules.EnemySlots);
            Array.Resize(ref c.drag,NacarRouteRules.EnemySlots);
            Array.Resize(ref c.fracture,NacarRouteRules.EnemySlots);
        }
        if(c==null || c.version!=1 || c.stage<1 || c.stage>CampaignStageCount || c.wave<1 || c.wave>3 || c.round<1 ||
           c.crew==null || c.crew.Length<1 || c.crew.Length>3 || c.crew.Distinct().Count()!=c.crew.Length ||
           c.crew.Any(id=>id<0 || id>=Roster.Length || !owned.Contains(id)) || c.heroHealth==null || c.heroHealth.Length!=c.crew.Length ||
           c.wards==null || c.wards.Length!=c.crew.Length || c.wardOwners==null || c.wardOwners.Length!=c.crew.Length ||
           c.skills==null || c.skills.Length!=c.crew.Length || c.tactics==null || c.tactics.Length!=c.crew.Length ||
           c.enemies==null || c.enemies.Length!=NacarRouteRules.EnemySlots || c.enemySkills==null || c.enemySkills.Length!=NacarRouteRules.EnemySlots ||
           c.drag==null || c.drag.Length!=NacarRouteRules.EnemySlots || c.fracture==null || c.fracture.Length!=NacarRouteRules.EnemySlots ||
           c.actorsDone==null || c.chargeNeeded==null || c.meterIds==null || c.meters==null || c.meterIds.Length!=c.meters.Length ||
           c.meterIds.Distinct().Count()!=c.meterIds.Length || c.meters.Any(v=>float.IsNaN(v)||float.IsInfinity(v)||v<0 || v>100.01f) ||
           c.heroHealth.Any(v=>v<0) || c.enemies.Any(v=>v<0) || !c.heroHealth.Any(v=>v>0) || !c.enemies.Any(v=>v>0)) return false;
        bool Actor(int id)=>c.crew.Contains(id) || id<0 && id>=-NacarRouteRules.EnemySlots;
        bool Living(int id)=>id>=0 ? Array.IndexOf(c.crew,id)>=0 && c.heroHealth[Array.IndexOf(c.crew,id)]>0 :
            id<0 && id>=-NacarRouteRules.EnemySlots && c.enemies[-id-1]>0;
        return c.difficulty>=0 && c.difficulty<NacarCampaignDifficulty.Count && (c.hunt || DifficultyUnlocked(c.difficulty)) &&
               (c.hunt || c.stage<=DifficultyProgress(c.difficulty)) &&
               (!c.hunt || (HuntRegionUnlocked(c.huntRegion) && c.huntTier>=1 && c.huntTier<=NacarExpeditionRules.MaxTier && NacarHuntContracts.Valid(c.huntContract))) &&
               Actor(c.active) && Living(c.active) && c.meterIds.All(Actor) && c.meterIds.Contains(c.active) &&
               c.crew.Where(Living).All(c.meterIds.Contains) &&
               Enumerable.Range(0,NacarRouteRules.EnemySlots).Select(i=>-i-1).Where(Living).All(c.meterIds.Contains) &&
               c.actorsDone.Distinct().Count()==c.actorsDone.Length && c.actorsDone.All(Actor) &&
               c.chargeNeeded.Distinct().Count()==c.chargeNeeded.Length && c.chargeNeeded.All(c.crew.Contains) &&
               c.wardOwners.All(id=>id==0 || c.crew.Contains(id)) &&
               (c.guards==null || c.guards.Distinct().Count()==c.guards.Length && c.guards.All(id=>c.crew.Contains(id) && Living(id))) &&
               c.wards.All(v=>v>=0) && c.skills.All(v=>v>=0) && c.tactics.All(v=>v>=0) &&
               c.enemySkills.All(v=>v>=0) && c.drag.All(v=>v>=0) && c.fracture.All(v=>v>=0) &&
               (c.active>=0 ? c.heroHealth[Array.IndexOf(c.crew,c.active)]>0 : c.enemies[-c.active-1]>0) &&
               c.selected>=0 && c.selected<NacarRouteRules.EnemySlots && c.marked>=-1 && c.marked<NacarRouteRules.EnemySlots;
    }

    // Save only at turn boundaries, after initiative and cooldown ticks have been applied.
    private void SaveBattleCheckpoint()
    {
        if(!battleStarted || victoryPending || !crew.Any(id=>heroHp.ContainsKey(id) && heroHp[id]>0) || !enemyHp.Any(h=>h>0)) return;
        int[] ids=crew.ToArray();
        var meters=combatTurnMeters.OrderBy(p=>p.Key).ToArray();
        checkpoint=new BattleCheckpoint {stage=stage,difficulty=campaignDifficulty,hunt=huntActive,huntRegion=huntRegion,huntTier=huntTier,huntContract=huntContract,wave=campaignWave,
            round=round,active=activeTurnActor,selected=selectedTarget,marked=markedEnemy,bossCharged=bossAttackCharged,revivalUsed=revivalUsed,
            crew=ids,guards=guarding.ToArray(),heroHealth=ids.Select(id=>heroHp[id]).ToArray(),wards=ids.Select(id=>wardPoints[id]).ToArray(),
            wardOwners=ids.Select(id=>wardSources.ContainsKey(id)?wardSources[id]:0).ToArray(),
            skills=ids.Select(id=>skillCooldown[id]).ToArray(),tactics=ids.Select(id=>tacticalCooldown[id]).ToArray(),
            enemies=(int[])enemyHp.Clone(),enemySkills=(int[])enemySkillCooldown.Clone(),drag=(int[])enemyDragTurns.Clone(),
            fracture=(int[])enemyFractureTurns.Clone(),actorsDone=actorsThisRound.ToArray(),chargeNeeded=bossChargeActorsNeeded.ToArray(),
            meterIds=meters.Select(p=>p.Key).ToArray(),meters=meters.Select(p=>p.Value).ToArray(),history=combatHistory.ToArray(),performance=performance};
        if(!armoryPreviewMode)
            PlayerPrefs.SetString("nacar_battle_checkpoint",NacarCheckpointCodec.Encode(JsonUtility.ToJson(checkpoint)));
        SaveGame();
    }

    private void ClearBattleCheckpoint()
    {
        checkpoint=null;
        if(!armoryPreviewMode) PlayerPrefs.DeleteKey("nacar_battle_checkpoint");
    }

    private void ApplyCheckpointSelection()
    {
        if(checkpoint==null) return;
        stage=checkpoint.stage;
        campaignDifficulty=checkpoint.difficulty;
        huntActive=checkpoint.hunt;
        huntRegion=checkpoint.huntRegion;
        huntTier=checkpoint.huntTier;
        huntContract=checkpoint.huntContract;
    }

    private bool RestoreBattleCheckpoint()
    {
        var c=checkpoint;
        if(!ValidCheckpoint(c)) { ClearBattleCheckpoint(); return false; }
        performance=c.performance ?? new NacarBattlePerformance();
        if(performance.scores==null || performance.wards==null ||
           performance.scores.Any(v=>v==null || !c.crew.Contains(v.id) || v.damage<0 || v.healing<0 || v.protection<0) ||
           performance.wards.Any(v=>v==null || !c.crew.Contains(v.recipient) || !c.crew.Contains(v.source) || v.amount<=0))
            performance=new NacarBattlePerformance();
        combatHistory.Clear(); combatHistoryOpen=false;
        if(c.history!=null) foreach(string entry in c.history.Skip(Math.Max(0,c.history.Length-NacarCombatRules.HistoryLimit)))
            NacarCombatRules.RecordHistory(combatHistory,entry);
        ApplyCheckpointSelection();
        crew.Clear(); crew.AddRange(c.crew);
        campaignWave=c.wave; round=c.round; activeTurnActor=c.active; selectedTarget=c.selected; markedEnemy=c.marked;
        battleSession++; battleStarted=true; victoryPending=false; playerResolving=false;
        enemyHp=(int[])c.enemies.Clone(); enemiesAlive=enemyHp.Count(h=>h>0);
        Array.Copy(c.enemySkills,enemySkillCooldown,NacarRouteRules.EnemySlots); Array.Copy(c.drag,enemyDragTurns,NacarRouteRules.EnemySlots); Array.Copy(c.fracture,enemyFractureTurns,NacarRouteRules.EnemySlots);
        wardSources.Clear();
        guarding.Clear(); if(c.guards!=null) foreach(int id in c.guards) guarding.Add(id);
        for(int i=0;i<crew.Count;i++)
        {
            int id=crew[i]; heroHp[id]=Mathf.Min(c.heroHealth[i],HeroMaxHp(id)); wardPoints[id]=c.wards[i];
            if(c.wards[i]>0) wardSources[id]=c.wardOwners[i];
            skillCooldown[id]=c.skills[i]; tacticalCooldown[id]=c.tactics[i];
        }
        combatTurnMeters.Clear();
        for(int i=0;i<c.meterIds.Length;i++) combatTurnMeters[c.meterIds[i]]=c.meters[i];
        actorsThisRound.Clear(); foreach(int id in c.actorsDone) actorsThisRound.Add(id);
        bossChargeActorsNeeded.Clear(); foreach(int id in c.chargeNeeded) bossChargeActorsNeeded.Add(id);
        bossAttackCharged=c.bossCharged;
        revivalUsed=c.revivalUsed;
        roundTurnOrder.Clear(); roundTurnOrder.AddRange(combatTurnMeters.OrderByDescending(p=>p.Value).Select(p=>p.Key));
        enemyPhase=activeTurnActor<0;
        CreateBattleActors();
        foreach(int id in crew) SyncWardVisual(id);
        if(bossAttackCharged && CurrentBattleRegion()!=null)
        {
            for(int i=0;i<enemyHp.Length;i++)
                if(enemyHp[i]>0 && EnemyArchetype(i,campaignWave)==2) { ShowBossChargeVisual(i,CurrentBattleRegion()); break; }
        }
        notice="Expedição retomada no início do turno salvo.";
        if(enemyPhase) StartCoroutine(EnemyTurn(-activeTurnActor-1));
        return true;
    }
    private string notice = "";
    private readonly int[] teamOrder = { 0, 1, 2 };

    private IEnumerator Start()
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if(System.Array.IndexOf(System.Environment.GetCommandLineArgs(), "--reference-formation")>=0)
            useReferenceActorsForVisualReview=true;
#endif
        batteryRendering=PlayerPrefs.GetInt("nacar_battery_rendering",0)!=0;
        if(CanChangeDesktopDisplay() && PlayerPrefs.HasKey("nacar_fullscreen"))
            ApplyDesktopDisplay(PlayerPrefs.GetInt("nacar_fullscreen",1)!=0);
        NacarRenderBudget.Apply(Application.isMobilePlatform,batteryRendering);
        Screen.orientation = ScreenOrientation.LandscapeLeft;
#if DEVELOPMENT_BUILD
        bool relicRevealPreview=Environment.GetEnvironmentVariable("NACAR_PREVIEW_RELIC")=="1";
        armoryPreviewMode=Environment.GetEnvironmentVariable("NACAR_PREVIEW_ARMORY")=="1" || relicRevealPreview;
#endif
        LoadGame();
        if(!armoryPreviewMode) RestoreReveal();
        if(!armoryPreviewMode)
        {
            string saved=PlayerPrefs.GetString("nacar_battle_checkpoint","");
            if(!string.IsNullOrEmpty(saved))
            {
                try { if(NacarCheckpointCodec.TryDecode(saved,out string json)) checkpoint=JsonUtility.FromJson<BattleCheckpoint>(json); }
                catch(ArgumentException) { checkpoint=null; }
                if(!ValidCheckpoint(checkpoint)) { checkpoint=null; PlayerPrefs.DeleteKey("nacar_battle_checkpoint"); }
                else ApplyCheckpointSelection();
            }
        }
        StartCoroutine(EnergyRechargeLoop());
#if DEVELOPMENT_BUILD
        // Visual preview only: it neither spends currency nor changes the save.
        if(armoryPreviewMode)
        {
            relics.Clear();
            if(Environment.GetEnvironmentVariable("NACAR_PREVIEW_RELIC")=="1")
            {
                relics.Add(new Relic { id=0,name="Astrolábio de Maré",rarity="Aurora",slot="Selo",attack=18,health=72,equippedHero=-1,detail=RelicDetail(18,72) });
                revealRelicId=0;
                page=Page.Summon;
                notice="";
            }
            else
            {
            string[] slots={"Lente","Casco","Selo"};
            string[] rarities={"Vela","Cardume","Maré","Aurora"};
            for(int i=0;i<12;i++)
            {
                int atk=i%3==1?0:3+(i%4)*3;
                int hp=i%3==0?0:18+(i%5)*12;
                int owner=i<3?(i==0?0:i):-1;
                string slot=slots[i%3];
                relics.Add(new Relic { id=i,name="Peça de demonstração "+(i+1),rarity=rarities[i%4],slot=slot,attack=atk,health=hp,equippedHero=owner,detail=RelicDetail(atk,hp) });
            }
            selectedHero=owned.Contains(0)?0:owned[0];
            page=Page.Armory;
            notice="";
            }
        }
        else if(Environment.GetEnvironmentVariable("NACAR_PREVIEW_VICTORY")=="1")
        {
            victoryPending=true;
            battleStarted=true;
            victoryStage=stage;
            victoryRounds=6;
        victoryStars=3;
        victoryStarPearls=9;
            campaignWave=3;
            victoryDailyContractReward=Environment.GetEnvironmentVariable("NACAR_PREVIEW_CONTRACT_REWARD")=="1";
            page=Page.Expedition;
            notice="";
        }
        else if(Environment.GetEnvironmentVariable("NACAR_PREVIEW_CONTRACT")=="1")
        {
            // UI-only daily contract preview; this date is never saved.
            journeyContractClaimedDay=CurrentLocalDayStamp();
        }
        else if(Environment.GetEnvironmentVariable("NACAR_PREVIEW_BATCH")=="1")
        {
            int[] previewIds={0,1,2,3,4,5,6,7,8,9};
            bool[] previewDuplicates={false,true,false,false,true,false,true,false,true,false};
            revealBatchIds.AddRange(previewIds);
            revealBatchDuplicates.AddRange(previewDuplicates);
            revealHeroId=previewIds[0];
            selectedHero=previewIds[0];
            revealDuplicate=false;
            revealFromPearlExchange=false;
            notice="";
        }
        else if(Environment.GetEnvironmentVariable("NACAR_PREVIEW_REVEAL")=="1")
        {
            revealHeroId=5;
            revealDuplicate=false;
            notice="";
        }
#endif
        GameObject loading=null;
        if(Application.isMobilePlatform)
        {
            loading=new GameObject("Nácar - loading",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler));
            loading.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
            loading.GetComponent<Canvas>().sortingOrder=100;
            var background=MakePanel(loading.transform,"Loading background",new Color(.025f,.075f,.085f,1f));
            Stretch(background.rectTransform,0,0,0,0);
            var label=MakeText(background.transform,"Loading label",28,Color.white,TextAnchor.MiddleCenter,FontStyle.Bold);
            label.text="NÁCAR  ·  Preparando o Bastião";
            Stretch(label.rectTransform,0,0,0,0);
            yield return null;
            yield return null;
        }
        InitializeAudio();
        if(Application.isMobilePlatform)
        {
            yield return StartCoroutine(CreateWorldIncrementally());
            CreateInterface();
        }
        else
        {
            CreateWorld();
            CreateInterface();
        }
        RenderPage();
        gameInitialized=true;
        if(loading!=null) Destroy(loading);
    }

    private void Update()
    {
        RemoveCameraImpact();
        RefreshSafeArea();
        HandleKeyboardNavigation();
        bool compact=CompactBattleLayout();
        if(compact!=lastCompactBattleLayout)
        {
            lastCompactBattleLayout=compact;
            if(page==Page.Expedition && content!=null) RenderPage();
        }
        HandleBattleTargetInput();
        RestoreTravelLegs(actors);
        RestoreTravelLegs(hubActors);
        RestoreImpactPose(actors);
        RestoreImpactPose(hubActors);
        RestoreAttackPose(actors);
        float t = Time.time;
        AnimateActors(actors,t);
        AnimateActors(hubActors,t);
        UpdateTargetMarker(t);
        UpdateBattleNameplates();
        if(summonAltarRoot!=null && summonAltarRoot.activeInHierarchy)
        {
            if(summonAltarSpin!=null) summonAltarSpin.localRotation=Quaternion.Euler(0f,Mathf.Sin(t*.32f)*8f,Mathf.Sin(t*.23f)*3f);
            if(summonAltarOrbit!=null) summonAltarOrbit.localRotation=Quaternion.Euler(0f,0f,t*24f);
            if(summonAltarCore!=null)
            {
                float pulse=1f+Mathf.Sin(t*1.7f)*.035f;
                summonAltarCore.localScale=Vector3.one*(.56f*pulse);
            }
        }
    }

    private void HandleKeyboardNavigation()
    {
        var input=EventSystem.current==null?null:EventSystem.current.currentSelectedGameObject;
        bool editing=input!=null && input.GetComponent<InputField>()!=null;
        bool modal=loginCalendarOpen || revealRelicId>=0 || revealHeroId>=0 || summonOddsOpen || pendingSummonAction>=0 || sweepConfirmation ||
            pendingShopOffer>=0 || pendingRecruit>=0 || pendingRelic>=0 || pendingRelicUpgrade>=0 ||
            pendingRelicSalvage>=0 || bulkSalvageOpen || bestSetOpen || sweepConfirmation || formationPresetsOpen ||
            pendingTraining>=0 || pendingPromotion>=0 || pendingAscension>=0 || pendingSkillUpgrade>=0 || comparisonCandidate>=0 || campaignStoryOpen ||
            targetPickerOpen || supportPickerOpen || combatHistoryOpen || battleOptionsOpen || codexSelected>=0;
        if(!Input.GetKeyDown(KeyCode.Escape))
        {
            if(!NacarNavigationRules.CanUseBattleShortcut(page==Page.Expedition && battleStarted,modal,autoBattle,
                enemyPhase,playerResolving,victoryPending || defeatPending || enemiesAlive<=0,editing)) return;
            int id=CurrentHero();
            if(Input.GetKeyDown(KeyCode.Tab))
            {
                int next=NacarNavigationRules.NextLivingTarget(selectedTarget,enemyHp);
                if(next>=0) { selectedTarget=next; PlaySfx("ui-shell-click-v01"); RenderPage(); }
            }
            else if(Input.GetKeyDown(KeyCode.Alpha1)) PlayerAction(false);
            else if(Input.GetKeyDown(KeyCode.Alpha2) && (!skillCooldown.ContainsKey(id) || skillCooldown[id]==0)) RequestManualSpecial();
            else if(Input.GetKeyDown(KeyCode.Alpha3) && (!tacticalCooldown.ContainsKey(id) || tacticalCooldown[id]==0)) UseTacticalAction();
            else if(Input.GetKeyDown(KeyCode.Alpha4)) UseGuard();
            return;
        }
        if(editing) { EventSystem.current.SetSelectedGameObject(null); return; }
        switch(NacarNavigationRules.EscapeAction(modal,page==Page.Settings,page==Page.Expedition,page==Page.Bastion))
        {
            case 1:
                if(loginCalendarOpen) { loginCalendarOpen=false; RenderPage(); return; }
                if(revealRelicId>=0) { DismissRelicReveal(false); return; }
                if(revealHeroId>=0 && revealBatchDetail) { revealBatchDetail=false; RenderPage(); return; }
                if(revealHeroId>=0) { DismissCrewReveal(); return; }
                if(pendingRecruit>=0) { pendingRecruit=-1; RenderPage(); return; }
                summonOddsOpen=false; pendingSummonAction=-1; pendingShopOffer=-1; pendingRecruit=-1;
                pendingRelic=-1; pendingRelicUpgrade=-1; pendingRelicSalvage=-1; bulkSalvageOpen=false; bestSetOpen=false;
                sweepConfirmation=false; formationPresetsOpen=false; pendingTraining=-1; pendingPromotion=-1; pendingAscension=-1;
                pendingSkillUpgrade=-1; comparisonCandidate=-1; targetPickerOpen=false; supportPickerOpen=false;
                supportTarget=-1; combatHistoryOpen=false; battleOptionsOpen=false; codexSelected=-1; campaignStoryOpen=false;
                RenderPage(); return;
            case 2: ChangePage(pageBeforeSettings); return;
            case 3: OpenAudioSettings(); return;
            case 4: ChangePage(Page.Bastion); return;
        }
    }

    private void HandleBattleTargetInput()
    {
        if(page!=Page.Expedition || !battleStarted || victoryPending || enemyPhase || playerResolving || targetPickerOpen || supportPickerOpen || combatHistoryOpen || battleOptionsOpen || gameCamera==null) return;
        Vector2 point;
        if(Input.touchCount>0)
        {
            Touch touch=Input.GetTouch(0);
            if(touch.phase!=TouchPhase.Began) return;
            if(EventSystem.current!=null && EventSystem.current.IsPointerOverGameObject(touch.fingerId)) return;
            point=touch.position;
        }
        else
        {
            if(!Input.GetMouseButtonDown(0)) return;
            if(EventSystem.current!=null && EventSystem.current.IsPointerOverGameObject()) return;
            point=Input.mousePosition;
        }
        int target=-1;
        float nearest=float.PositiveInfinity;
        float minimum=NacarTargetPicking.MinimumSize(Screen.height,Application.isMobilePlatform?Screen.dpi:0f);
        foreach(var actor in actors)
        {
            if(!actor.enemy || actor.root==null || !actor.root.gameObject.activeInHierarchy ||
                actor.id<0 || actor.id>=enemyHp.Length || enemyHp[actor.id]<=0) continue;
            var skin=actor.root.GetComponentInChildren<SkinnedMeshRenderer>();
            Bounds bounds=skin!=null?skin.bounds:new Bounds(actor.root.position+Vector3.up*1.05f,new Vector3(1.1f,2.1f,1.1f));
            if(!NacarTargetPicking.Project(gameCamera,bounds,out Rect body)) continue;
            float score=NacarTargetPicking.Score(point,body,minimum);
            if(score<nearest) { nearest=score; target=actor.id; }
        }
        if(target>=0 && target!=selectedTarget)
        {
            selectedTarget=target;
            PlaySfx("ui-shell-click-v01");
            RenderPage();
        }
    }

    private void UpdateTargetMarker(float time)
    {
        VisualActor target=page==Page.Expedition && battleStarted && !victoryPending
            ?actors.FirstOrDefault(a=>a.enemy && a.id==selectedTarget && a.root!=null &&
                a.root.gameObject.activeInHierarchy && a.id<enemyHp.Length && enemyHp[a.id]>0):null;
        if(target==null)
        {
            if(targetMarker!=null) targetMarker.SetActive(false);
            return;
        }
        if(targetMarker==null)
        {
            targetMarker=CreateTorus("Alvo selecionado",arenaWorld.transform,Vector3.zero,.72f,.025f,48,
                new Color(.95f,.53f,.23f),.8f,false);
            AddWorldGlow(targetMarker.GetComponent<Renderer>(),new Color(.35f,.12f,.025f));
        }
        targetMarker.SetActive(true);
        targetMarker.transform.position=target.root.position+Vector3.up*.065f;
        float pulse=1f+Mathf.Sin(time*3f)*.035f;
        targetMarker.transform.localScale=new Vector3(pulse,1f,pulse);
    }

    private readonly List<Rect> occupiedNameplates=new List<Rect>();
    private void UpdateBattleNameplates()
    {
        if(canvas==null || gameCamera==null) return;
        bool visible=page==Page.Expedition && battleStarted && !victoryPending && !targetPickerOpen && !supportPickerOpen && !battleOptionsOpen;
        if(!visible)
        {
            foreach(var plate in battleNameplates.Values)
                if(plate.root!=null && plate.root.gameObject.activeSelf) plate.root.gameObject.SetActive(false);
            return;
        }
        occupiedNameplates.Clear();
        // Reserve the header and initiative area in canvas coordinates before
        // placing world labels. The safe area may be inset on mobile devices.
        if(uiSafeRoot!=null)
        {
            RectTransform canvasRect=canvas.transform as RectTransform;
            Vector3[] corners=new Vector3[4];
            uiSafeRoot.GetWorldCorners(corners);
            Vector3 lo=canvasRect.InverseTransformPoint(corners[0]);
            Vector3 hi=canvasRect.InverseTransformPoint(corners[2]);
            occupiedNameplates.Add(Rect.MinMaxRect(lo.x,Mathf.Lerp(lo.y,hi.y,.75f),hi.x,hi.y));
        }
        foreach(var actor in actors)
        {
            if(actor.root==null || !actor.root.gameObject.activeInHierarchy) continue;
            int key=actor.enemy?-actor.id-1:actor.id;
            int hp,max;
            string name;
            if(actor.enemy)
            {
                if(actor.id<0 || actor.id>=enemyHp.Length || enemyHp[actor.id]<=0) continue;
                hp=enemyHp[actor.id]; max=GetWaveEnemyHealth(campaignWave)[actor.id]; name=EnemyName(actor.id);
            }
            else
            {
                if(!heroHp.ContainsKey(actor.id) || heroHp[actor.id]<=0) continue;
                hp=heroHp[actor.id]; max=HeroMaxHp(actor.id); name=Roster[actor.id].name;
            }
            Vector3 viewport=gameCamera.WorldToViewportPoint(actor.root.position+Vector3.up*(actor.billboard?2.65f:3.45f));
            if(viewport.z<=0 || viewport.x<0 || viewport.x>1 || viewport.y<0 || viewport.y>1) continue;
            var canvasRect=canvas.transform as RectTransform;
            Rect bounds=canvasRect.rect;
            Vector2 point=new Vector2(Mathf.Lerp(bounds.xMin,bounds.xMax,viewport.x),Mathf.Lerp(bounds.yMin,bounds.yMax,viewport.y));
            if(!battleNameplates.TryGetValue(key,out BattleNameplate plate) || plate.root==null)
            {
                var frame=MakePanel(canvas.transform,"Combat nameplate",new Color(.018f,.055f,.065f,.92f));
                frame.raycastTarget=false;
                plate=new BattleNameplate{root=frame.rectTransform,frame=frame};
                plate.root.anchorMin=plate.root.anchorMax=new Vector2(.5f,.5f);
                plate.root.sizeDelta=new Vector2(134,32);
                var label=MakeText(frame.transform,"Name",12,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
                Position(label.rectTransform,new Vector2(.02f,.40f),new Vector2(.98f,1),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
                plate.label=label;
                var statusPanel=MakePanel(frame.transform,"Fundo dos estados",new Color(.018f,.055f,.065f,.96f));
                statusPanel.raycastTarget=false;
                Position(statusPanel.rectTransform,new Vector2(0,0),new Vector2(1,0),new Vector2(.5f,1),new Vector2(0,-17),new Vector2(0,-1));
                var status=MakeText(statusPanel.transform,"Estados do alvo",10,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
                status.supportRichText=true; status.raycastTarget=false;
                Stretch(status.rectTransform,2,0,2,0);
                status.resizeTextForBestFit=true; status.resizeTextMinSize=8; status.resizeTextMaxSize=10;
                plate.status=status;
                var fill=MakePanel(frame.transform,"Health",Color.white);
                fill.raycastTarget=false; plate.fill=fill.rectTransform;
                var ward=MakePanel(frame.transform,"Barrier",new Color(.43f,.84f,.98f));
                ward.raycastTarget=false; plate.ward=ward.rectTransform;
                battleNameplates[key]=plate;
            }
            plate.seen=Time.frameCount;
            if(!plate.root.gameObject.activeSelf) plate.root.gameObject.SetActive(true);
            if(plate.label.text!=name) plate.label.text=name;
            string states=actor.enemy?NacarStatusLabels.Enemy(markedEnemy==actor.id,enemyFractureTurns[actor.id],enemyDragTurns[actor.id]):
                guarding.Contains(actor.id)?"<color=#80DDF2>EM GUARDA</color>":string.Empty;
            if(plate.status.text!=states) plate.status.text=states;
            plate.status.transform.parent.gameObject.SetActive(states.Length>0);
            float extra=states.Length>0?17f:0f;
            Vector2 offset=Vector2.down*(extra*.5f);
            plate.root.anchoredPosition=NacarNameplateLayout.Place(point+offset,plate.root.sizeDelta+Vector2.up*extra,bounds,occupiedNameplates)-offset;
            bool active=key==activeTurnActor;
            if(plate.active!=active || plate.hp<0)
            {
                plate.frame.color=active?new Color(.24f,.19f,.09f,.96f):new Color(.018f,.055f,.065f,.92f);
                plate.active=active;
            }
            if(plate.hp!=hp || plate.max!=max)
            {
                plate.fill.GetComponent<Image>().color=actor.enemy?new Color(.90f,.30f,.20f):new Color(.28f,.80f,.61f);
                float fraction=Mathf.Clamp01(hp/(float)Mathf.Max(1,max));
                Position(plate.fill,new Vector2(.04f,.10f),new Vector2(.04f+.92f*fraction,.31f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
                plate.hp=hp; plate.max=max;
            }
            int shield=!actor.enemy && wardPoints.ContainsKey(actor.id)?wardPoints[actor.id]:0;
            if(plate.shield!=shield)
            {
                plate.ward.gameObject.SetActive(shield>0);
                Position(plate.ward,new Vector2(.04f,.32f),new Vector2(.04f+.92f*Mathf.Clamp01(shield/(float)Mathf.Max(1,max)),.39f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
                plate.shield=shield;
            }
        }
        foreach(var plate in battleNameplates.Values)
            if(plate.root!=null && plate.seen!=Time.frameCount && plate.root.gameObject.activeSelf) plate.root.gameObject.SetActive(false);
    }

    private void AnimateActors(List<VisualActor> collection,float time)
    {
        for (int i = 0; i < collection.Count; i++)
        {
            var actor = collection[i];
            if (actor.root == null || !actor.root.gameObject.activeInHierarchy) continue;
            float bob = Mathf.Sin(time * (actor.enemy ? 1.45f : 1.1f) + actor.phase) * (actor.billboard ? .052f : .045f);
            // A small step rhythm keeps the formation alive while its world position advances.
            float stride=actor.travelStride;
            float stepLift=Mathf.Abs(Mathf.Sin(actor.travelDistance*5.6f+actor.phase*.25f))*.065f*TravelBlend(stride);
            actor.root.localPosition = actor.home + Vector3.up*(bob+stepLift) + actor.motionOffset;
            if(actor.billboard)
            {
                float breath=1f+Mathf.Sin(time*(actor.enemy?1.52f:1.27f)+actor.phase*.71f)*.012f;
                float sway=Mathf.Sin(time*(actor.enemy?.78f:.66f)+actor.phase)* (actor.enemy?1.55f:1.2f);
                actor.root.localScale=actor.baseScale*breath;
                actor.root.rotation=actor.baseRotation*Quaternion.Euler(0f,0f,sway);
            }
            else
            {
                float turn=TravelBlend(actor.travelStride);
                Quaternion walkFacing=actor.travelHeading.sqrMagnitude>.0001f?BattleFacing(actor.travelHeading):actor.baseRotation;
                actor.root.rotation=Quaternion.Slerp(actor.baseRotation,walkFacing,turn);
            }
            if(actor.fallStarted>=0f)
            {
                float fall=Mathf.Clamp01((Time.time-actor.fallStarted)/NacarFallMotion.Duration);
                actor.root.rotation=NacarFallMotion.Rotation(actor.fallDirection,fall)*actor.root.rotation;
                actor.root.localPosition-=Vector3.up*(NacarFallMotion.Drop(fall)*.12f);
                if(fall>=1f) actor.root.gameObject.SetActive(false);
            }
            if(actor.focusAura!=null)
                actor.focusAura.localRotation=Quaternion.Euler(0f,0f,time*.28f+actor.phase*.25f);
        }
    }

    private static float TravelBlend(float progress)
    {
        return Mathf.SmoothStep(0f,1f,Mathf.Clamp01(progress*7f))*
               Mathf.SmoothStep(0f,1f,Mathf.Clamp01((1f-progress)*7f));
    }

    // Apply after Animator evaluation so the walk blends with the authored idle.
    private void LateUpdate()
    {
        if(gameCamera!=null && cameraImpactOffset!=Vector3.zero)
        {
            appliedCameraImpact=gameCamera.transform.rotation*cameraImpactOffset;
            gameCamera.transform.position+=appliedCameraImpact;
        }
        ApplyTravelLegs(actors);
        ApplyTravelLegs(hubActors);
        ApplyAttackPose(actors);
        ApplyImpactPose(actors);
        ApplyImpactPose(hubActors);
    }

    private void RemoveCameraImpact()
    {
        if(gameCamera!=null && appliedCameraImpact!=Vector3.zero)
            gameCamera.transform.position-=appliedCameraImpact;
        appliedCameraImpact=Vector3.zero;
    }

    private static void ApplyAttackPose(List<VisualActor> collection)
    {
        foreach(var actor in collection)
        {
            if(actor.billboard || actor.root==null || !actor.root.gameObject.activeInHierarchy || actor.attackWeight==0f) continue;
            if(!actor.attackBonesChecked)
            {
                actor.attackBonesChecked=true;
                foreach(Transform bone in actor.root.GetComponentsInChildren<Transform>(true))
                {
                    switch(bone.name)
                    {
                        case "chest": case "Spine02": actor.attackChest=bone; break;
                        case "spine": case "Spine": actor.attackSpine=bone; break;
                        case "head": case "Head": actor.attackHead=bone; break;
                        case "upper_arm.R": case "RightArm": actor.attackArm=bone; break;
                        case "forearm.R": case "RightForeArm": actor.attackForearm=bone; break;
                        case "upper_arm.L": case "LeftArm": actor.attackCounterArm=bone; break;
                        case "forearm.L": case "LeftForeArm": actor.attackCounterForearm=bone; break;
                    }
                }
            }
            if(actor.attackChest==null || actor.attackArm==null) continue;
            Transform[] bones={actor.attackSpine,actor.attackChest,actor.attackHead,actor.attackArm,actor.attackForearm,actor.attackCounterArm,actor.attackCounterForearm};
            if(actor.savedAttackRotations==null) actor.savedAttackRotations=new Quaternion[bones.Length];
            for(int i=0;i<bones.Length;i++) if(bones[i]!=null) actor.savedAttackRotations[i]=bones[i].localRotation;
            actor.attackModified=true;
            Vector3 axis=NacarAttackPose.Axis(actor.attackDirection);
            float weight=actor.attackWeight;
            var style=actor.attackStyle;
            float[] angles={10f,16f,-7f,NacarAttackPose.ArmDegrees(style,false),12f,NacarAttackPose.ArmDegrees(style,true),style==NacarAttackPose.Style.Bow?24f:0f};
            for(int i=0;i<bones.Length;i++) if(bones[i]!=null)
                bones[i].rotation=Quaternion.AngleAxis(angles[i]*weight,axis)*bones[i].rotation;
            float twist=NacarAttackPose.Twist(style,weight);
            if(actor.attackSpine!=null) actor.attackSpine.rotation=Quaternion.AngleAxis(twist*.35f,Vector3.up)*actor.attackSpine.rotation;
            if(actor.attackChest!=null) actor.attackChest.rotation=Quaternion.AngleAxis(twist*.65f,Vector3.up)*actor.attackChest.rotation;
        }
    }

    private static void RestoreAttackPose(List<VisualActor> collection)
    {
        foreach(var actor in collection)
        {
            if(!actor.attackModified || actor.savedAttackRotations==null) continue;
            Transform[] bones={actor.attackSpine,actor.attackChest,actor.attackHead,actor.attackArm,actor.attackForearm,actor.attackCounterArm,actor.attackCounterForearm};
            for(int i=0;i<bones.Length;i++) if(bones[i]!=null) bones[i].localRotation=actor.savedAttackRotations[i];
            actor.attackModified=false;
        }
    }

    private static void ApplyImpactPose(List<VisualActor> collection)
    {
        foreach(var actor in collection)
        {
            if(actor.billboard || actor.root==null || !actor.root.gameObject.activeInHierarchy || actor.impactWeight==0f) continue;
            if(!actor.impactBonesChecked)
            {
                actor.impactBonesChecked=true;
                foreach(Transform bone in actor.root.GetComponentsInChildren<Transform>(true))
                {
                    if(bone.name=="spine" || bone.name=="Spine") actor.impactSpine=bone;
                    else if(bone.name=="chest" || bone.name=="Spine02") actor.impactChest=bone;
                    else if(bone.name=="head" || bone.name=="Head") actor.impactHead=bone;
                }
            }
            if(actor.impactSpine==null || actor.impactChest==null) continue;
            if(actor.savedImpactRotations==null) actor.savedImpactRotations=new Quaternion[3];
            var saved=actor.savedImpactRotations;
            saved[0]=actor.impactSpine.localRotation;
            saved[1]=actor.impactChest.localRotation;
            if(actor.impactHead!=null) saved[2]=actor.impactHead.localRotation;
            actor.impactModified=true;
            float angle=NacarImpactPose.RecoilDegrees(actor.impactWeight,actor.heavyImpact);
            Vector3 axis=NacarImpactPose.RecoilAxis(actor.impactDirection);
            actor.impactSpine.rotation=Quaternion.AngleAxis(angle*.40f,axis)*actor.impactSpine.rotation;
            actor.impactChest.rotation=Quaternion.AngleAxis(angle*.60f,axis)*actor.impactChest.rotation;
            if(actor.impactHead!=null)
                actor.impactHead.rotation=Quaternion.AngleAxis(-angle*.30f,axis)*actor.impactHead.rotation;
        }
    }

    private static void RestoreImpactPose(List<VisualActor> collection)
    {
        foreach(var actor in collection)
        {
            if(!actor.impactModified || actor.savedImpactRotations==null) continue;
            if(actor.impactSpine!=null) actor.impactSpine.localRotation=actor.savedImpactRotations[0];
            if(actor.impactChest!=null) actor.impactChest.localRotation=actor.savedImpactRotations[1];
            if(actor.impactHead!=null) actor.impactHead.localRotation=actor.savedImpactRotations[2];
            actor.impactModified=false;
        }
    }

    private static void ApplyTravelLegs(List<VisualActor> collection)
    {
        foreach(var actor in collection)
        {
            if(actor.billboard || actor.root==null || !actor.root.gameObject.activeInHierarchy) continue;
            if(!actor.checkedLegBones)
            {
                actor.checkedLegBones=true;
                foreach(Transform bone in actor.root.GetComponentsInChildren<Transform>(true))
                {
                    switch(bone.name)
                    {
                        case "thigh.L": case "LeftUpLeg": actor.thighLeft=bone; break;
                        case "thigh.R": case "RightUpLeg": actor.thighRight=bone; break;
                        case "shin.L": case "LeftLeg": actor.shinLeft=bone; break;
                        case "shin.R": case "RightLeg": actor.shinRight=bone; break;
                        case "foot.L": case "LeftFoot": actor.footLeft=bone; break;
                        case "foot.R": case "RightFoot": actor.footRight=bone; break;
                    }
                }
            }
            float blend=TravelBlend(actor.travelStride);
            if(blend<=0f || actor.thighLeft==null || actor.thighRight==null ||
               actor.shinLeft==null || actor.shinRight==null) continue;
            if(actor.savedLegRotations==null) actor.savedLegRotations=new Quaternion[6];
            var saved=actor.savedLegRotations;
            saved[0]=actor.thighLeft.localRotation; saved[1]=actor.shinLeft.localRotation;
            saved[2]=actor.footLeft!=null?actor.footLeft.localRotation:Quaternion.identity;
            saved[3]=actor.thighRight.localRotation; saved[4]=actor.shinRight.localRotation;
            saved[5]=actor.footRight!=null?actor.footRight.localRotation:Quaternion.identity;
            actor.legsModified=true;
            float phase=actor.travelDistance*5.6f+actor.phase*.25f;
            ApplyWalkLeg(actor.thighLeft,actor.shinLeft,actor.footLeft,phase,blend,actor.root.right);
            ApplyWalkLeg(actor.thighRight,actor.shinRight,actor.footRight,phase+Mathf.PI,blend,actor.root.right);
        }
    }

    private static void RestoreTravelLegs(List<VisualActor> collection)
    {
        foreach(var actor in collection)
        {
            var saved=actor.savedLegRotations;
            if(saved==null || !actor.legsModified) continue;
            if(actor.thighLeft!=null) actor.thighLeft.localRotation=saved[0];
            if(actor.shinLeft!=null) actor.shinLeft.localRotation=saved[1];
            if(actor.footLeft!=null) actor.footLeft.localRotation=saved[2];
            if(actor.thighRight!=null) actor.thighRight.localRotation=saved[3];
            if(actor.shinRight!=null) actor.shinRight.localRotation=saved[4];
            if(actor.footRight!=null) actor.footRight.localRotation=saved[5];
            actor.legsModified=false;
        }
    }

    private static void ApplyWalkLeg(Transform thigh,Transform shin,Transform foot,float phase,float blend,Vector3 axis)
    {
        float swing=Mathf.Sin(phase)*24f*blend;
        float bend=Mathf.Max(0f,Mathf.Cos(phase))*30f*blend;
        thigh.rotation=Quaternion.AngleAxis(swing,axis)*thigh.rotation;
        shin.rotation=Quaternion.AngleAxis(-bend,axis)*shin.rotation;
        if(foot!=null) foot.rotation=Quaternion.AngleAxis(bend-swing,axis)*foot.rotation;
    }

    private void LoadGame()
    {
        journeyGuideStep=Mathf.Clamp(PlayerPrefs.GetInt("nacar_journey_guide",0),0,NacarJourneyGuide.Complete);
        equipmentResonanceCache.Clear();
        if(!armoryPreviewMode) RestoreProgressSnapshot();
        bool firstLaunch=PlayerPrefs.GetInt("nacar_initialized",0)==0;
        automaticTargetPolicy=(AutomaticTargetPolicy)Mathf.Clamp(PlayerPrefs.GetInt("nacar_auto_target_policy",0),0,3);
        battleSpeed=NacarBattleSpeed.Normalize(PlayerPrefs.GetInt("nacar_battle_speed",1));
        if (PlayerPrefs.GetInt("nacar_initialized", 0) == 0)
        {
            owned.AddRange(new[] { 0, 1, 2 });
            crew.AddRange(new[] { 0, 1, 2 });
            if(!armoryPreviewMode)
            {
                PlayerPrefs.SetInt("nacar_shells", shells);
                PlayerPrefs.SetInt("nacar_pearls", pearls);
                PlayerPrefs.SetInt("nacar_initialized", 1);
            }
        }
        else
        {
            shells = Mathf.Max(0,PlayerPrefs.GetInt("nacar_shells", 420));
            pearls = Mathf.Max(0,PlayerPrefs.GetInt("nacar_pearls", 8));
            echoCores = Mathf.Max(0,PlayerPrefs.GetInt("nacar_echo_cores", 2));
            tideMist = Mathf.Max(0,PlayerPrefs.GetInt("nacar_tide_mist", 3));
            skillSeals = Mathf.Max(0,PlayerPrefs.GetInt("nacar_skill_seals", 4));
            stage = Mathf.Clamp(PlayerPrefs.GetInt("nacar_stage",1),1,Mathf.Max(1,CampaignStageCount));
            highestUnlockedStage=Mathf.Clamp(PlayerPrefs.GetInt("nacar_unlocked_stage",stage),1,Mathf.Max(1,CampaignStageCount));
            for(int d=1;d<NacarCampaignDifficulty.Count;d++)
                difficultyProgress[d]=Mathf.Clamp(PlayerPrefs.GetInt("nacar_difficulty_"+d+"_progress",1),1,Mathf.Max(1,CampaignStageCount));
            campaignDifficulty=NacarCampaignDifficulty.Clamp(PlayerPrefs.GetInt("nacar_campaign_difficulty",0));
            if(!DifficultyUnlocked(campaignDifficulty)) campaignDifficulty=0;
            stage=Mathf.Min(stage,DifficultyProgress(campaignDifficulty));
            summons = Mathf.Max(0,PlayerPrefs.GetInt("nacar_summons", 0));
            ParseIds(PlayerPrefs.GetString("nacar_owned", "0,1,2"), owned);
            ParseIds(PlayerPrefs.GetString("nacar_favorites", ""), favoriteHeroes);
            favoriteHeroes.RemoveAll(id=>!owned.Contains(id));
            ParseIds(PlayerPrefs.GetString("nacar_crew", "0,1,2"), crew);
        }
        if (owned.Count == 0) owned.AddRange(new[] { 0, 1, 2 });
        fragmentTarget=PlayerPrefs.GetInt("nacar_fragment_target",-1);
        if(fragmentTarget<0 || fragmentTarget>=Roster.Length || owned.Contains(fragmentTarget)) fragmentTarget=-1;
        foreach(Hero h in Roster)
            fragmentCounts[h.id]=Mathf.Clamp(PlayerPrefs.GetInt("nacar_fragments_"+h.id,0),0,NacarFragmentHunt.Required(h.rarity));
        crew.RemoveAll(id=>!owned.Contains(id));
        if(crew.Count>3) crew.RemoveRange(3,crew.Count-3);
        if (crew.Count == 0) crew.AddRange(owned.Take(3));
        for(int i=0;i<formationPresets.Length;i++)
            formationPresets[i]=NacarFormationPresets.Decode(PlayerPrefs.GetString("nacar_formation_"+i,""),owned);
        energy=Mathf.Clamp(PlayerPrefs.GetInt("nacar_energy",18),0,NacarShopRules.EnergyStorageLimit);
        journeyContractClaimedDay=PlayerPrefs.GetInt("nacar_journey_contract_day",0);
        dailyTaskDayStamp=PlayerPrefs.GetInt("nacar_daily_task_day",CurrentLocalDayStamp());
        dailySummonCount=Mathf.Max(0,PlayerPrefs.GetInt("nacar_daily_summons",0));
        dailyImprovementCount=Mathf.Max(0,PlayerPrefs.GetInt("nacar_daily_improvements",0));
        dailyTaskClaimedMask=PlayerPrefs.GetInt("nacar_daily_claimed",0)&6;
        loginCalendarClaims=Mathf.Max(0,PlayerPrefs.GetInt("nacar_login_claims",0));
        loginCalendarDay=PlayerPrefs.GetInt("nacar_login_day",0);
        shopDay=PlayerPrefs.GetInt("nacar_shop_day",CurrentLocalDayStamp());
        shopPurchases=PlayerPrefs.GetInt("nacar_shop_purchases",0);
        highestObservedDay=Math.Max(PlayerPrefs.GetInt("nacar_observed_day",0),
            Math.Max(loginCalendarDay,Math.Max(journeyContractClaimedDay,Math.Max(dailyTaskDayStamp,shopDay))));
        RefreshShopDay();
        relicMilestoneStage=PlayerPrefs.GetInt("nacar_relic_milestone_stage",Mathf.Max(0,((stage-1)/3)*3));
        long.TryParse(PlayerPrefs.GetString("nacar_energy_tick","0"),out energyLastRechargeUnix);
        if(energyLastRechargeUnix<=0) energyLastRechargeUnix=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        RefreshEnergy();
        selectedHero = owned[0];
        foreach (var h in Roster)
        {
            levels[h.id] = Mathf.Clamp(PlayerPrefs.GetInt("nacar_level_" + h.id, 1),1,60);
            xp[h.id] = Mathf.Clamp(PlayerPrefs.GetInt("nacar_xp_" + h.id, 0),0,99);
            ranks[h.id] = Mathf.Clamp(PlayerPrefs.GetInt("nacar_rank_" + h.id, Mathf.CeilToInt(levels[h.id] / 10f)),1,6);
            ascensions[h.id] = Mathf.Clamp(PlayerPrefs.GetInt("nacar_ascension_" + h.id, 0),0,ranks[h.id]);
            skillRanks[h.id] = Mathf.Clamp(PlayerPrefs.GetInt("nacar_skill_" + h.id, 1),1,5);
            levels[h.id] = Mathf.Clamp(levels[h.id], 1, ranks[h.id] * 10);
            heroHp[h.id] = h.hp;
            skillCooldown[h.id] = 0;
            wardPoints[h.id] = 0;
        }
        string savedRelicsV6 = PlayerPrefs.GetString("nacar_relics_v6", "");
        string savedRelicsV5 = PlayerPrefs.GetString("nacar_relics_v5", "");
        string savedRelicsV4 = PlayerPrefs.GetString("nacar_relics_v4", "");
        string savedRelicsV3 = string.IsNullOrEmpty(savedRelicsV4)?PlayerPrefs.GetString("nacar_relics_v3", ""):savedRelicsV4;
        string savedRelics = PlayerPrefs.GetString("nacar_relics_v2", "");
        if (PlayerPrefs.HasKey("nacar_relics_v6"))
        {
            foreach(string entry in savedRelicsV6.Split('|'))
            {
                if(!NacarEquipmentRules.TryDecodeLocked(entry,out string name,out string rarity,
                    out var piece,out int owner,out int upgrade,out bool locked) || !rarityRates.Any(r=>r.name==rarity)) continue;
                if(owner!=-2 && (!owned.Contains(owner) || relics.Any(r=>r.equippedHero==owner && r.slot==piece.slot))) owner=-1;
                relics.Add(new Relic{id=relics.Count,name=name,rarity=rarity,attack=piece.attack,health=piece.health,
                    speed=piece.speed,slot=piece.slot,equippedHero=owner,upgrade=upgrade,locked=locked,
                    detail=RelicDetail(piece.attack,piece.health,piece.speed)});
            }
        }
        else if (!string.IsNullOrEmpty(savedRelicsV5))
        {
            foreach(string entry in savedRelicsV5.Split('|'))
            {
                if(!NacarEquipmentRules.TryDecodeUpgraded(entry,out string name,out string rarity,
                    out var piece,out int owner,out int upgrade) || !rarityRates.Any(r=>r.name==rarity)) continue;
                if(owner!=-2 && (!owned.Contains(owner) || relics.Any(r=>r.equippedHero==owner && r.slot==piece.slot))) owner=-1;
                relics.Add(new Relic{id=relics.Count,name=name,rarity=rarity,attack=piece.attack,health=piece.health,
                    speed=piece.speed,slot=piece.slot,equippedHero=owner,upgrade=upgrade,
                    detail=RelicDetail(piece.attack,piece.health,piece.speed)});
            }
        }
        else if (!string.IsNullOrEmpty(savedRelicsV3))
        {
            foreach (string entry in savedRelicsV3.Split('|'))
            {
                if (NacarEquipmentRules.TryDecode(entry,out string relicName,out string rarity,out int atk,
                    out int hp,out string slot,out int owner,out int speed) && rarityRates.Any(r=>r.name==rarity))
                {
                    if(owner!=-2 && (!owned.Contains(owner) || relics.Any(r=>r.equippedHero==owner && r.slot==slot))) owner=-1;
                    relics.Add(new Relic { id = relics.Count, name = relicName, rarity = rarity, attack = atk, health = hp, speed=speed, slot = slot, equippedHero = owner, detail = RelicDetail(atk, hp,speed) });
                }
            }
        }
        else if (!string.IsNullOrEmpty(savedRelics))
        {
            foreach (string entry in savedRelics.Split('|'))
            {
                string[] fields = entry.Split(':'); int atk, hp;
                if (fields.Length == 4 && int.TryParse(fields[2], out atk) && int.TryParse(fields[3], out hp))
                    relics.Add(new Relic { id = relics.Count, name = fields[0], rarity = fields[1], attack = atk, health = hp, slot = "Legado", equippedHero = -2, detail = RelicDetail(atk, hp) });
            }
        }
        else
        {
            // Migrate the first prototype's attack-only relic list without losing save data.
            foreach (string part in PlayerPrefs.GetString("nacar_relic_attack", "").Split(','))
            {
                int atk;
                if (int.TryParse(part, out atk))
                    relics.Add(new Relic { id = relics.Count, name = "Bússola de Vento", rarity = "Vela", detail = RelicDetail(atk, 0), attack = atk, health = 0, slot = "Legado", equippedHero = -2 });
            }
        }
        if(dailyTaskDayStamp!=CurrentLocalDayStamp())
        {
            ResetDailyTaskProgress();
            SaveGame();
        }
        else if(firstLaunch && !armoryPreviewMode) SaveGame();
    }

    private void RefreshEnergy()
    {
        long now=DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        NacarDailyClock.Recharge(ref energy,ref energyLastRechargeUnix,now,MaxEnergy,EnergyRechargeSeconds);
    }

    private IEnumerator EnergyRechargeLoop()
    {
        while(true)
        {
            yield return new WaitForSecondsRealtime(5f);
            int before=energy;
            RefreshEnergy();
            if(before!=energy)
            {
                SaveGame(); UpdateResources();
                if(page==Page.Expedition && defeatPending) RenderPage();
            }
        }
    }

    private void ParseIds(string raw, List<int> target)
    {
        target.Clear();
        foreach (string part in raw.Split(','))
        {
            int value;
            if (int.TryParse(part, out value) && value >= 0 && value < Roster.Length && !target.Contains(value)) target.Add(value);
        }
    }

    [Serializable]
    private sealed class ProgressSnapshot
    {
        public string[] keys;
        public string[] values;
        public bool[] strings;
    }

    private static string ProgressChecksum(string value)
    {
        unchecked
        {
            uint hash=2166136261;
            foreach(char c in value) { hash^=c; hash*=16777619; }
            return hash.ToString("X8",CultureInfo.InvariantCulture);
        }
    }

    private static bool TryReadSnapshot(string key,out ProgressSnapshot snapshot)
    {
        string envelope=PlayerPrefs.GetString(key,"");
        return TryParseSnapshot(envelope,out snapshot);
    }

    private static bool TryParseSnapshot(string envelope,out ProgressSnapshot snapshot)
    {
        snapshot=null;
        if(string.IsNullOrEmpty(envelope)) return false;
        if(envelope.Length<10 || envelope[8]!=':') return false;
        string json=envelope.Substring(9);
        if(envelope.Substring(0,8)!=ProgressChecksum(json)) return false;
        try { snapshot=JsonUtility.FromJson<ProgressSnapshot>(json); }
        catch(ArgumentException) { return false; }
        ProgressSnapshot parsed=snapshot;
        return snapshot!=null && snapshot.keys!=null && snapshot.values!=null && snapshot.strings!=null &&
            snapshot.keys.Length>0 && snapshot.keys.Length==snapshot.values.Length && snapshot.keys.Length==snapshot.strings.Length &&
            snapshot.keys.All(k=>k!=null && k.StartsWith("nacar_",StringComparison.Ordinal) &&
                k!="nacar_progress_snapshot" && k!="nacar_progress_backup") &&
            snapshot.keys.Distinct().Count()==snapshot.keys.Length &&
            Enumerable.Range(0,parsed.keys.Length).All(i=>parsed.values[i]!=null &&
                (parsed.strings[i] || int.TryParse(parsed.values[i],NumberStyles.Integer,CultureInfo.InvariantCulture,out _)));
    }

    private void RestoreProgressSnapshot()
    {
        ProgressSnapshot snapshot;
        string filePayload;
        bool validPending=TryReadSnapshot("nacar_progress_snapshot",out snapshot);
        if(NacarProgressStore.PreferPendingSnapshot(PlayerPrefs.GetInt("nacar_progress_pending",0)==1,validPending))
        {
            // Preferences contain the last committed session when the disk slot was unavailable.
        }
        else if(NacarProgressStore.TryRead(ProgressDirectory(),s=>TryParseSnapshot(s,out _),out filePayload))
        {
            if(!TryParseSnapshot(filePayload,out snapshot)) return;
        }
        else if(!TryReadSnapshot("nacar_progress_snapshot",out snapshot) && !TryReadSnapshot("nacar_progress_backup",out snapshot)) return;
        var integerKeys=new List<string>();
        var stringKeys=new List<string>();
        ProgressKeys(integerKeys,stringKeys);
        var integers=new HashSet<string>(integerKeys,StringComparer.Ordinal);
        var strings=new HashSet<string>(stringKeys,StringComparer.Ordinal);
        var accepted=snapshot.keys.Where((key,i)=>NacarProgressStore.CanRestoreKey(key,snapshot.strings[i],integers,strings)).ToArray();
        NacarProgressStore.ClearMissingKeys(integerKeys.Concat(stringKeys),accepted,PlayerPrefs.DeleteKey);
        for(int i=0;i<snapshot.keys.Length;i++)
        {
            if(!NacarProgressStore.CanRestoreKey(snapshot.keys[i],snapshot.strings[i],integers,strings)) continue;
            if(snapshot.strings[i]) PlayerPrefs.SetString(snapshot.keys[i],snapshot.values[i]);
            else
            {
                int value;
                if(int.TryParse(snapshot.values[i],NumberStyles.Integer,CultureInfo.InvariantCulture,out value)) PlayerPrefs.SetInt(snapshot.keys[i],value);
            }
        }
    }

    private static string ProgressDirectory()
    {
        return System.IO.Path.Combine(Application.persistentDataPath,"progress");
    }

    private static void ProgressKeys(List<string> integerKeys,List<string> stringKeys)
    {
        integerKeys.AddRange(new[]{"nacar_journey_guide","nacar_login_claims","nacar_login_day","nacar_fragment_target"});
        foreach(Hero h in Roster) integerKeys.Add("nacar_fragments_"+h.id);
        integerKeys.AddRange(new[]{"nacar_initialized","nacar_shells","nacar_pearls","nacar_echo_cores","nacar_tide_mist","nacar_skill_seals","nacar_stage","nacar_unlocked_stage","nacar_relic_milestone_stage","nacar_energy","nacar_observed_day","nacar_journey_contract_day","nacar_daily_task_day","nacar_daily_summons","nacar_daily_improvements","nacar_daily_claimed","nacar_shop_day","nacar_shop_purchases","nacar_summons","nacar_auto_target_policy"});
        integerKeys.Add("nacar_campaign_difficulty");
        for(int d=1;d<NacarCampaignDifficulty.Count;d++) integerKeys.Add("nacar_difficulty_"+d+"_progress");
        for(int d=1;d<NacarCampaignDifficulty.Count;d++)
            for(int i=1;i<=CampaignRegions.Length*StagesPerRegion;i++) integerKeys.Add(NacarCampaignDifficulty.StarsKey(i,d));
        integerKeys.Add("nacar_battle_speed");
        for(int region=0;region<CampaignRegions.Length;region++) integerKeys.Add("nacar_hunt_best_"+region);
        foreach(Hero h in Roster)
            foreach(string prefix in new[]{"nacar_level_","nacar_xp_","nacar_rank_","nacar_ascension_","nacar_skill_"}) integerKeys.Add(prefix+h.id);
        for(int i=1;i<=CampaignRegions.Length*StagesPerRegion;i++) integerKeys.Add("nacar_stage_stars_"+i.ToString("D4"));
        stringKeys.AddRange(new[]{"nacar_energy_tick","nacar_owned","nacar_crew","nacar_relic_attack","nacar_relics_v2","nacar_relics_v3","nacar_relics_v4","nacar_relics_v5","nacar_relics_v6"});
        stringKeys.Add("nacar_favorites");
        stringKeys.Add("nacar_battle_checkpoint");
        stringKeys.Add("nacar_pending_reveal");
        for(int i=0;i<NacarFormationPresets.Count;i++) stringKeys.Add("nacar_formation_"+i);
    }

    private void WriteProgressSnapshot()
    {
        var integerKeys=new List<string>();
        var stringKeys=new List<string>();
        ProgressKeys(integerKeys,stringKeys);
        var keys=integerKeys.Where(PlayerPrefs.HasKey).Concat(stringKeys.Where(PlayerPrefs.HasKey)).ToArray();
        var stringSet=new HashSet<string>(stringKeys);
        var snapshot=new ProgressSnapshot{keys=keys,strings=keys.Select(stringSet.Contains).ToArray(),
            values=keys.Select(k=>stringSet.Contains(k)?PlayerPrefs.GetString(k,""):PlayerPrefs.GetInt(k,0).ToString(CultureInfo.InvariantCulture)).ToArray()};
        string json=JsonUtility.ToJson(snapshot);
        ProgressSnapshot previous;
        if(TryReadSnapshot("nacar_progress_snapshot",out previous)) PlayerPrefs.SetString("nacar_progress_backup",PlayerPrefs.GetString("nacar_progress_snapshot"));
        string envelope=ProgressChecksum(json)+":"+json;
        PlayerPrefs.SetString("nacar_progress_snapshot",envelope);
        // Persist the pending marker and payload before attempting the file write.
        PlayerPrefs.SetInt("nacar_progress_pending",1);
        PlayerPrefs.Save();
        try
        {
            NacarProgressStore.Write(ProgressDirectory(),envelope,s=>TryParseSnapshot(s,out _));
            PlayerPrefs.SetInt("nacar_progress_pending",0);
            PlayerPrefs.Save();
        }
        catch(System.IO.IOException e) { Debug.LogWarning("Não foi possível gravar o arquivo de progresso: "+e.Message); }
        catch(UnauthorizedAccessException e) { Debug.LogWarning("Sem acesso ao arquivo de progresso: "+e.Message); }
    }

    private void SaveGame()
    {
        if(armoryPreviewMode) return;
        PlayerPrefs.SetInt("nacar_journey_guide",journeyGuideStep);
        RefreshEnergy();
        PlayerPrefs.SetInt("nacar_shells", shells);
        PlayerPrefs.SetInt("nacar_pearls", pearls);
        PlayerPrefs.SetInt("nacar_echo_cores", echoCores);
        PlayerPrefs.SetInt("nacar_tide_mist", tideMist);
        PlayerPrefs.SetInt("nacar_skill_seals", skillSeals);
        PlayerPrefs.SetInt("nacar_stage", stage);
        PlayerPrefs.SetInt("nacar_unlocked_stage",highestUnlockedStage);
        PlayerPrefs.SetInt("nacar_campaign_difficulty",campaignDifficulty);
        for(int d=1;d<NacarCampaignDifficulty.Count;d++) PlayerPrefs.SetInt("nacar_difficulty_"+d+"_progress",difficultyProgress[d]);
        PlayerPrefs.SetInt("nacar_relic_milestone_stage", relicMilestoneStage);
        PlayerPrefs.SetInt("nacar_energy", energy);
        PlayerPrefs.SetInt("nacar_observed_day",CurrentLocalDayStamp());
        PlayerPrefs.SetInt("nacar_journey_contract_day", journeyContractClaimedDay);
        PlayerPrefs.SetInt("nacar_daily_task_day", dailyTaskDayStamp);
        PlayerPrefs.SetInt("nacar_daily_summons", dailySummonCount);
        PlayerPrefs.SetInt("nacar_daily_improvements", dailyImprovementCount);
        PlayerPrefs.SetInt("nacar_daily_claimed", dailyTaskClaimedMask);
        PlayerPrefs.SetInt("nacar_login_claims",loginCalendarClaims);
        PlayerPrefs.SetInt("nacar_login_day",loginCalendarDay);
        PlayerPrefs.SetInt("nacar_fragment_target",fragmentTarget);
        foreach(var pair in fragmentCounts) PlayerPrefs.SetInt("nacar_fragments_"+pair.Key,pair.Value);
        PlayerPrefs.SetInt("nacar_shop_day",shopDay);
        PlayerPrefs.SetInt("nacar_shop_purchases",shopPurchases);
        PlayerPrefs.SetString("nacar_energy_tick", energyLastRechargeUnix.ToString());
        PlayerPrefs.SetInt("nacar_summons", summons);
        PlayerPrefs.SetInt("nacar_auto_target_policy",(int)automaticTargetPolicy);
        PlayerPrefs.SetInt("nacar_battle_speed",battleSpeed);
        PlayerPrefs.SetString("nacar_owned", string.Join(",", owned.Select(x => x.ToString()).ToArray()));
        PlayerPrefs.SetString("nacar_favorites", string.Join(",", favoriteHeroes.Select(x => x.ToString()).ToArray()));
        PlayerPrefs.SetString("nacar_crew", string.Join(",", crew.Select(x => x.ToString()).ToArray()));
        for(int i=0;i<formationPresets.Length;i++) PlayerPrefs.SetString("nacar_formation_"+i,NacarFormationPresets.Encode(formationPresets[i]));
        PlayerPrefs.SetString("nacar_relic_attack", string.Join(",", relics.Select(x => x.attack.ToString()).ToArray()));
        PlayerPrefs.SetString("nacar_relics_v2", string.Join("|", relics.Select(x => x.name + ":" + x.rarity + ":" + x.attack + ":" + x.health).ToArray()));
        PlayerPrefs.SetString("nacar_relics_v3", string.Join("|", relics.Select(x => x.id + ":" + x.name + ":" + x.rarity + ":" + x.attack + ":" + x.health + ":" + (x.slot ?? "Legado") + ":" + x.equippedHero).ToArray()));
        PlayerPrefs.SetString("nacar_relics_v4", string.Join("|", relics.Select(x => NacarEquipmentRules.Encode(x.id,x.name,x.rarity,x.attack,x.health,x.slot,x.equippedHero,x.speed)).ToArray()));
        PlayerPrefs.SetString("nacar_relics_v5",string.Join("|",relics.Select(x=>NacarEquipmentRules.EncodeUpgraded(x.id,x.name,x.rarity,EquipmentPiece(x),x.equippedHero,x.upgrade)).ToArray()));
        PlayerPrefs.SetString("nacar_relics_v6",string.Join("|",relics.Select(x=>NacarEquipmentRules.EncodeLocked(x.id,x.name,x.rarity,EquipmentPiece(x),x.equippedHero,x.upgrade,x.locked)).ToArray()));
        foreach (var pair in levels) PlayerPrefs.SetInt("nacar_level_" + pair.Key, pair.Value);
        foreach (var pair in xp) PlayerPrefs.SetInt("nacar_xp_" + pair.Key, pair.Value);
        foreach (var pair in ranks) PlayerPrefs.SetInt("nacar_rank_" + pair.Key, pair.Value);
        foreach (var pair in ascensions) PlayerPrefs.SetInt("nacar_ascension_" + pair.Key, pair.Value);
        foreach (var pair in skillRanks) PlayerPrefs.SetInt("nacar_skill_" + pair.Key, pair.Value);
        WriteProgressSnapshot();
        PlayerPrefs.Save();
    }

    private int LevelCap(int id) { return NacarHeroProgression.LevelCap(ranks[id]); }
    private int CurrentLocalDayStamp()
    {
        highestObservedDay=NacarDailyClock.EffectiveDay(NacarDailyClock.DayStamp(DateTime.Now),highestObservedDay);
        return highestObservedDay;
    }
    private void ResetDailyTaskProgress()
    {
        dailyTaskDayStamp=CurrentLocalDayStamp();
        dailySummonCount=0;
        dailyImprovementCount=0;
        dailyTaskClaimedMask=0;
    }
    private void EnsureDailyTaskProgressIsCurrent()
    {
        if(dailyTaskDayStamp==CurrentLocalDayStamp()) return;
        ResetDailyTaskProgress();
    }
    private void RecordDailySummons(int count)
    {
        EnsureDailyTaskProgressIsCurrent();
        dailySummonCount=Mathf.Min(999,dailySummonCount+Mathf.Max(0,count));
    }
    private void RecordDailyImprovement()
    {
        EnsureDailyTaskProgressIsCurrent();
        dailyImprovementCount=Mathf.Min(999,dailyImprovementCount+1);
    }
    private bool IsDailyTaskClaimed(int taskId) { return (dailyTaskClaimedMask&(1<<taskId))!=0; }
    private void RefreshShopDay()
    {
        int today=CurrentLocalDayStamp();
        if(shopDay!=today) { shopDay=today; shopPurchases=0; }
    }
    private int ShopPurchaseCount(int offer) { return NacarShopRules.Count(shopPurchases,offer); }
    private bool CanBuyShopOffer(int offer)
    {
        if(offer<0 || offer>=ShopOffers.Length) return false;
        ShopOffer item=ShopOffers[offer];
        return NacarShopRules.CanBuy(shopPurchases,offer,item.limit,pearls,item.cost) &&
            NacarShopRules.CanReceive(item.Grant,energy,echoCores,tideMist,skillSeals);
    }
    private void ConfirmShopOffer(int offer)
    {
        RefreshShopDay(); RefreshEnergy();
        if(!CanBuyShopOffer(offer)) { pendingShopOffer=-1; notice="Oferta indisponível. Confira saldo e limite diário."; RenderPage(); return; }
        ShopOffer item=ShopOffers[offer];
        var grant=item.Grant;
        pearls-=item.cost;
        shopPurchases=NacarShopRules.Record(shopPurchases,offer,item.limit,pearls+item.cost,item.cost);
        energy+=grant.Energy; echoCores+=grant.Cores; tideMist+=grant.Mist; skillSeals+=grant.Seals;
        pendingShopOffer=-1;
        SaveGame();
        PlaySfx("ui-recruit-reveal-v01");
        notice="Compra concluída · "+item.name+" adicionada aos recursos.";
        RenderPage();
    }
    private void ClaimDailyTaskReward(int taskId)
    {
        EnsureDailyTaskProgressIsCurrent();
        if((taskId==1 && dailySummonCount<1) || (taskId==2 && dailyImprovementCount<1) || taskId<1 || taskId>2 || IsDailyTaskClaimed(taskId))
        {
            notice="Conclua a tarefa antes de receber a recompensa.";
            RenderPage();
            return;
        }
        dailyTaskClaimedMask|=1<<taskId;
        shells+=80;
        if(taskId==2) skillSeals++;
        SaveGame();
        notice=taskId==1?"Tarefa concluída: +80 Conchas.":"Tarefa concluída: +80 Conchas e +1 Selo de Corrente.";
        RenderPage();
    }
    private bool JourneyContractCompleteToday() { return journeyContractClaimedDay==CurrentLocalDayStamp(); }
    private int RelicAttackBonus() { return relics.Where(x => x.equippedHero == -2).Sum(x => x.attack); }
    private int RelicHealthBonus() { return relics.Where(x => x.equippedHero == -2).Sum(x => x.health); }
    private int HeroRelicAttackBonus(int id) { return relics.Where(x => x.equippedHero == id).Sum(x => x.attack); }
    private int HeroRelicHealthBonus(int id) { return relics.Where(x => x.equippedHero == id).Sum(x => x.health); }
    private int EquipmentResonanceCount(int id)
    {
        if(equipmentResonanceCache.TryGetValue(id,out int count)) return count;
        count=NacarEquipmentRules.MatchingPieces(relics.Where(x=>x.equippedHero==id).Select(EquipmentPiece));
        equipmentResonanceCache[id]=count;
        return count;
    }
    private int HeroSpeed(int id) { return Roster[id].speed+relics.Where(x=>x.equippedHero==id).Sum(x=>x.speed); }
    private int FactionCount(int id) { string faction=Roster[id].faction; return crew.Count(member=>member>=0 && member<Roster.Length && Roster[member].faction==faction); }
    private int FactionResonancePercent(int id) { if(!crew.Contains(id)) return 0; int allies=FactionCount(id); return allies<2?0:Math.Min(8,(allies-1)*4); }
    private int CrewResonancePercent() { return crew.Count==0?0:crew.Max(id=>FactionResonancePercent(id)); }
    private NacarEquipmentRules.Piece EquipmentPiece(Relic relic)
    {
        return new NacarEquipmentRules.Piece{slot=relic.slot,rarity=relic.rarity,attack=relic.attack,health=relic.health,speed=relic.speed};
    }
    private int HeroMaxHp(int id) { Hero h=Roster[id]; int baseValue=h.hp+NacarHeroProgression.HealthGrowth(levels[id],ranks[id],ascensions[id])+RelicHealthBonus()+HeroRelicHealthBonus(id); return NacarEquipmentRules.WithBonus(baseValue,FactionResonancePercent(id),NacarEquipmentRules.VitalityResonance(EquipmentResonanceCount(id))); }
    private int HeroAttack(int id) { Hero h=Roster[id]; int baseValue=h.attack+NacarHeroProgression.AttackGrowth(levels[id],ranks[id],ascensions[id])+RelicAttackBonus()+HeroRelicAttackBonus(id); return NacarEquipmentRules.WithBonus(baseValue,FactionResonancePercent(id),NacarEquipmentRules.AttackResonance(EquipmentResonanceCount(id))); }
    private int BattleRegionIndex() { return CampaignRegions.Length==0?0:Mathf.Clamp((CombatStage-1)/StagesPerRegion,0,CampaignRegions.Length-1); }
    private string BattleRegionName() { CampaignRegionRecord region=CurrentBattleRegion(); return region==null?"Corrente desconhecida":region.name; }
    private string BattleRegionShortName() { CampaignRegionRecord region=CurrentBattleRegion(); return region==null?BattleRegionName():region.shortName; }
    private string BattleBackdropPath() { CampaignRegionRecord region=CurrentBattleRegion(); return region==null?string.Empty:region.backdropResource; }
    private float FormationWidthScale() { var region=CurrentBattleRegion(); return region==null || region.formationWidthScale<=0f?1f:region.formationWidthScale; }
    private float WaveAdvanceDistance() { CampaignRegionRecord region=CurrentBattleRegion(); return region==null || region.waveAdvanceDistance<=0f?3.6f:region.waveAdvanceDistance; }
    private float CampaignPathOffset()
    {
        return CampaignOffset(campaignWave).z;
    }

    private float CampaignLateralOffset()
    {
        return CampaignOffset(campaignWave).x;
    }

    private Vector3 CampaignOffset(int wave)
    {
        CampaignRegionRecord region=CurrentBattleRegion();
        return region==null?Vector3.zero:NacarSceneryPlacement.EncounterOffset(region.arenaAdvancesBetweenWaves,
            wave,region.encounterOffsets,region.encounterLateralOffsets,WaveAdvanceDistance());
    }
    private string EnemyName(int id)
    {
        CampaignRegionRecord region=CurrentBattleRegion();
        if(region==null) return "Inimigo";
        int archetype=EnemyArchetype(id,campaignWave);
        return archetype==0?region.enemy0Name:archetype==2?region.enemy1BossName:region.enemy1Name;
    }

    private string EnemyAffinity(int id)
    {
        CampaignRegionRecord region=CurrentBattleRegion();
        if(region==null) return "Nácar";
        int archetype=EnemyArchetype(id,campaignWave);
        return archetype==0?region.enemy0Affinity:archetype==2?region.enemyBossAffinity:region.enemy1Affinity;
    }

    private CampaignWaveRecord WaveProfile(int wave)
    {
        return ResolveWave(CurrentBattleRegion(),CombatRoute,wave);
    }

    private static readonly Dictionary<CampaignWaveRecord,CampaignWaveRecord[]> resolvedWaves=
        new Dictionary<CampaignWaveRecord,CampaignWaveRecord[]>();

    private static CampaignWaveRecord ResolveWave(CampaignRegionRecord region,int route,int wave)
    {
        if(region==null || region.waves==null || region.waves.Length==0) return null;
        var source=region.waves[Mathf.Clamp(wave-1,0,region.waves.Length-1)];
        if(source==null) return null;
        int index=Mathf.Max(0,route-1)%StagesPerRegion;
        if(!resolvedWaves.TryGetValue(source,out CampaignWaveRecord[] variants))
            resolvedWaves[source]=variants=new CampaignWaveRecord[StagesPerRegion];
        if(variants[index]!=null) return variants[index];
        int regionIndex=Array.IndexOf(CampaignRegions,region);
        return variants[index]=new CampaignWaveRecord {
            name=source.name,
            firstArchetype=NacarRouteRules.RegionalFormation(regionIndex,index,wave,0,source.firstArchetype),
            secondArchetype=NacarRouteRules.RegionalFormation(regionIndex,index,wave,1,source.secondArchetype),
            firstHealth=source.firstHealth*NacarRouteRules.HealthFactor(index,wave,0),
            secondHealth=source.secondHealth*NacarRouteRules.HealthFactor(index,wave,1)
        };
    }

    // 0 is the regional keeper, 1 the mobile scout, 2 the boss.
    private int EnemyArchetype(int slot,int wave)
    {
        CampaignWaveRecord profile=WaveProfile(wave);
        if(slot==2) return NacarRouteRules.ReinforcementArchetype(BattleRegionIndex(),(CombatRoute-1)%StagesPerRegion,wave,
            profile==null?0:profile.firstArchetype,profile==null?1:profile.secondArchetype);
        return profile==null?(slot==0?0:wave>=3?2:1):slot==0?profile.firstArchetype:profile.secondArchetype;
    }

    // Ciclo próprio de Nácar: Bruma > Nácar > Aurora > Vento > Bruma.
    private static int AffinityRelation(string attacker,string defender)
    {
        return NacarCombatRules.AffinityRelation(attacker,defender);
    }

    private static int AdjustAffinityDamage(int damage,string attacker,string defender)
    {
        return NacarCombatRules.AdjustAffinityDamage(damage,attacker,defender);
    }

    private string AffinityReadout(string attacker,string defender)
    {
        int relation=AffinityRelation(attacker,defender);
        if(relation>0) return "VANTAGEM DE AFINIDADE  ·  +20% de dano";
        if(relation<0) return "RESISTÊNCIA DE AFINIDADE  ·  −15% de dano";
        return "AFINIDADES NEUTRAS";
    }

    private void CreateWorld()
    {
        var steps=CreateWorldIncrementally();
        while(steps.MoveNext()) {}
    }

    private IEnumerator CreateWorldIncrementally()
    {
        gameCamera = Camera.main;
        if (gameCamera == null) gameCamera = FindObjectOfType<Camera>();
        if (gameCamera == null) gameCamera = new GameObject("Main Camera").AddComponent<Camera>();
        gameCamera.tag = "MainCamera";
        if(gameCamera.GetComponent<NacarBattleGrade>()==null) gameCamera.gameObject.AddComponent<NacarBattleGrade>();
        orthographicCameraPreview = Environment.GetEnvironmentVariable("NACAR_CAMERA_ORTHOGRAPHIC") == "1";
        gameCamera.clearFlags = CameraClearFlags.SolidColor;
        gameCamera.backgroundColor = new Color(.34f,.54f,.61f);
        // A fixed three-quarter perspective gives the stone floor and rear
        // architecture real depth, matching the battle view used throughout
        // the collection RPG genre while keeping the composition readable.
        gameCamera.orthographic = orthographicCameraPreview;
        gameCamera.fieldOfView = 40f;
        gameCamera.orthographicSize = 7.7f;
        gameCamera.nearClipPlane = .1f;
        gameCamera.farClipPlane = 100f;
        gameCamera.transform.position = new Vector3(6.0f, 12.0f, -15.0f);
        gameCamera.transform.LookAt(new Vector3(0,.2f,1.6f));

        RenderSettings.ambientLight = new Color(.57f,.64f,.68f);
        RenderSettings.ambientIntensity = .8f;
        sun = new GameObject("Sun - nacre morning").AddComponent<Light>();
        sun.type = LightType.Directional;
        sun.intensity = 1.2f;
        sun.color = new Color(1f,.85f,.68f);
        sun.shadows = LightShadows.Soft;
        sun.shadowStrength = .48f;
        sun.transform.rotation = Quaternion.Euler(44,-28,0);
        actorRimLight=new GameObject("Battle actor rim light").AddComponent<Light>();
        actorRimLight.transform.SetParent(transform,false);
        NacarRegionalLighting.ApplyActorLight(actorRimLight,false,null);

        hubWorld = new GameObject("Bastion - floating harbor");
        BuildHub();
        CreateHubBackdrop();
        if(Application.isMobilePlatform) yield return null;
        arenaWorld = new GameObject("Arena - first expedition");
        arenaWorld.SetActive(false);
        SetWorldMode(false);
    }

    private void EnsureArenaBuilt()
    {
        if(arenaWorld==null || sharedArenaFallback!=null) return;
        BuildArena();
        CreateArenaBackdrop();
        arenaWorld.SetActive(false);
    }

    private void BuildHub()
    {
        var island = Primitive(PrimitiveType.Cylinder, "Floating bastion", hubWorld.transform, new Vector3(0,-1.15f,1.6f), new Vector3(17f,1.15f,10f), new Color(.43f,.52f,.49f), .24f);
        island.transform.rotation = Quaternion.Euler(0,0,0);
        // The island top is at y=0. Keep the plaza just above it so its pale
        // surface and compass inlays remain visible instead of being buried.
        CreateBastionPlaza(hubWorld.transform);
        for (int i = 0; i < 7; i++)
        {
            float x = -7.2f + i * 2.4f;
            float z = (i % 2 == 0) ? 5.3f : 4.2f;
            CreateBuilding(hubWorld.transform, x, z, i);
        }
        for (int i = 0; i < 8; i++)
        {
            float x = Mathf.Cos(i * Mathf.PI / 4) * 7.4f;
            float z = 1.2f + Mathf.Sin(i * Mathf.PI / 4) * 4.2f;
            Primitive(PrimitiveType.Sphere, "Hanging island stone", hubWorld.transform, new Vector3(x,-2.5f,z), new Vector3(1.4f,.7f,1.2f), new Color(.34f,.40f,.39f), .2f);
            Primitive(PrimitiveType.Cylinder, "Beacon", hubWorld.transform, new Vector3(x*.75f,.45f,z*.72f), new Vector3(.10f,.65f,.10f), new Color(.78f,.57f,.31f), .25f);
        }
        Primitive(PrimitiveType.Cylinder,"Compass beacon plinth",hubWorld.transform,new Vector3(0,.20f,0),new Vector3(2.45f,.20f,2.45f),new Color(.26f,.37f,.36f),.48f);
        CreateTorus("Compass halo - brass",hubWorld.transform,new Vector3(0,.49f,0),1.55f,.075f,48,new Color(.78f,.58f,.31f),.72f,true);
        var gateway=CreateTorus("Skyway gateway - nacre",hubWorld.transform,new Vector3(0,1.85f,0),1.34f,.105f,48,new Color(.43f,.79f,.72f),.84f,true);
        var crossedGateway=CreateTorus("Skyway gateway - crossed tide",hubWorld.transform,new Vector3(0,1.85f,0),1.14f,.065f,48,new Color(.77f,.58f,.36f),.78f,true);
        crossedGateway.transform.localRotation=Quaternion.Euler(0,48,0);
        for(int side=-1;side<=1;side+=2)
        {
            Primitive(PrimitiveType.Cylinder,"Gateway pillar",hubWorld.transform,new Vector3(side*1.30f,.91f,.06f),new Vector3(.19f,.72f,.19f),new Color(.71f,.61f,.43f),.68f);
            var cap=Primitive(PrimitiveType.Sphere,"Gateway pearl cap",hubWorld.transform,new Vector3(side*1.30f,1.69f,.06f),new Vector3(.24f,.24f,.24f),new Color(.36f,.82f,.75f),.9f);
            AddWorldGlow(cap.GetComponent<Renderer>(),new Color(.16f,.56f,.52f));
        }
        var beaconOrb = Primitive(PrimitiveType.Sphere, "Central navigation pearl", hubWorld.transform, new Vector3(0,1.75f,.12f), new Vector3(.66f,.66f,.66f), new Color(.30f,.88f,.85f), .8f);
        AddWorldGlow(beaconOrb.GetComponent<Renderer>(), new Color(.22f,.85f,.83f));
        CreateHubCrewDisplay();
    }

    private void CreateBastionPlaza(Transform parent)
    {
        const int sides=96;
        var go=new GameObject("Pátio de pedra perolada",typeof(MeshFilter),typeof(MeshRenderer));
        go.transform.SetParent(parent,false);
        go.transform.localPosition=new Vector3(0,.01f,1.2f);
        var vertices=new Vector3[sides+1];
        var uv=new Vector2[sides+1];
        var triangles=new int[sides*3];
        for(int i=0;i<sides;i++)
        {
            float angle=i*Mathf.PI*2f/sides;
            float x=Mathf.Cos(angle)*8.42f, z=Mathf.Sin(angle)*4.94f;
            vertices[i+1]=new Vector3(x,0,z);
            uv[i+1]=new Vector2(x/16.84f+.5f,z/9.88f+.5f);
            triangles[i*3]=0; triangles[i*3+1]=(i+1)%sides+1; triangles[i*3+2]=i+1;
        }
        uv[0]=new Vector2(.5f,.5f);
        var mesh=new Mesh { name="Pátio elíptico" };
        mesh.vertices=vertices; mesh.uv=uv; mesh.triangles=triangles;
        mesh.RecalculateNormals(); mesh.RecalculateTangents(); mesh.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(Resources.Load<Material>("NacarStandard"));
        var albedo=Resources.Load<Texture2D>("Environments/Bastion/plaza-color");
        var normal=Resources.Load<Texture2D>("Environments/Bastion/plaza-normal");
        material.color=Color.white;
        if(albedo!=null) material.mainTexture=albedo;
        if(normal!=null)
        {
            material.SetTexture("_BumpMap",normal);
            material.SetFloat("_BumpScale",.45f);
            material.EnableKeyword("_NORMALMAP");
        }
        material.SetFloat("_Glossiness",.32f);
        go.GetComponent<MeshRenderer>().sharedMaterial=material;
    }

    private void CreateHubCrewDisplay()
    {
        if(hubCrewRoot!=null) Destroy(hubCrewRoot.gameObject);
        hubActors.Clear();
        hubCrewRoot=new GameObject("Bastion active crew").transform;
        hubCrewRoot.SetParent(hubWorld.transform,false);
        for(int i=0;i<Mathf.Min(3,crew.Count);i++)
        {
            int id=crew[i];
            if(id<0 || id>=Roster.Length) continue;
            Vector3 position;
            float scale;
            if(i==0){position=new Vector3(0f,.055f,-3.0f);scale=.72f;}
            else if(i==1){position=new Vector3(-2.8f,.045f,-2.1f);scale=.62f;}
            else {position=new Vector3(2.8f,.045f,-2.1f);scale=.62f;}
            VisualActor actor=BuildHeroModel(id,position,true,hubCrewRoot,scale);
            if(actor==null) continue;
            actor.root.name="Bastião - "+Roster[id].name;
            if(i==0) actor.focusAura=CreateHubFocusAura(actor.root,Roster[id]);
            hubActors.Add(actor);
        }
    }

    private Transform CreateHubFocusAura(Transform actor,Hero hero)
    {
        var aura=new GameObject("Captain - orbiting tide motes").transform;
        aura.SetParent(actor,false);
        aura.localPosition=new Vector3(0f,1.44f,.27f);
        Color current=Color.Lerp(hero.color,new Color(.39f,.95f,.87f),.42f);
        var outer=CreateTorus("Idle current - outer meridian",aura,Vector3.zero,.61f,.022f,48,current,.9f,true);
        outer.transform.localRotation=Quaternion.Euler(0f,0f,11f);
        var inner=CreateTorus("Idle current - inner meridian",aura,Vector3.zero,.43f,.018f,40,Color.Lerp(current,Color.white,.2f),.94f,true);
        inner.transform.localRotation=Quaternion.Euler(0f,0f,-29f);
        for(int i=0;i<4;i++)
        {
            float angle=Mathf.PI*.5f*i+Mathf.PI*.25f;
            var mote=Primitive(PrimitiveType.Sphere,"Orbiting captain pearl",aura,
                new Vector3(Mathf.Cos(angle)*.55f,Mathf.Sin(angle)*.55f,0f),new Vector3(.115f,.115f,.115f),
                Color.Lerp(current,Color.white,.35f),.96f);
            AddWorldGlow(mote.GetComponent<Renderer>(),current);
        }
        return aura;
    }

    private GameObject CreateTorus(string label,Transform parent,Vector3 position,float radius,float tube,int segments,Color color,float gloss,bool vertical)
    {
        const int sides=10;
        var go=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
        go.transform.SetParent(parent,false);
        go.transform.localPosition=position;
        var vertices=new Vector3[(segments+1)*(sides+1)];
        var uv=new Vector2[vertices.Length];
        for(int i=0;i<=segments;i++)
        for(int j=0;j<=sides;j++)
        {
            float a=i*Mathf.PI*2f/segments;
            float b=j*Mathf.PI*2f/sides;
            int k=i*(sides+1)+j;
            float ring=radius+tube*Mathf.Cos(b);
            vertices[k]=vertical
                ?new Vector3(ring*Mathf.Cos(a),ring*Mathf.Sin(a),tube*Mathf.Sin(b))
                :new Vector3(ring*Mathf.Cos(a),tube*Mathf.Sin(b),ring*Mathf.Sin(a));
            uv[k]=new Vector2(i/(float)segments,j/(float)sides);
        }
        var triangles=new int[segments*sides*6];
        int t=0;
        for(int i=0;i<segments;i++)
        for(int j=0;j<sides;j++)
        {
            int a=i*(sides+1)+j,b=(i+1)*(sides+1)+j,c=b+1,d=a+1;
            triangles[t++]=a;triangles[t++]=b;triangles[t++]=c;
            triangles[t++]=a;triangles[t++]=c;triangles[t++]=d;
        }
        var mesh=new Mesh();
        mesh.name=label+" mesh";
        mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var shared=Resources.Load<Material>("NacarStandard");
        var material=new Material(shared);material.color=color;material.SetFloat("_Glossiness",gloss);
        go.GetComponent<Renderer>().material=material;
        return go;
    }

    private void CreateBuilding(Transform root, float x, float z, int index)
    {
        Color[] stone = { new Color(.34f,.43f,.42f), new Color(.46f,.43f,.35f), new Color(.40f,.49f,.47f) };
        Color[] sail = { new Color(.13f,.44f,.46f), new Color(.71f,.39f,.29f), new Color(.26f,.49f,.43f) };
        var building=new GameObject("Bastion landmark - "+(index+1)).transform;
        building.SetParent(root,false);
        building.localPosition=new Vector3(x,0,z);
        if(index%2==1) building.localRotation=Quaternion.Euler(0,90,0);

        float height = 1.75f + (index % 3) * .58f;
        Color masonry=stone[index%stone.Length];
        Color canvas=sail[index%sail.Length];
        Primitive(PrimitiveType.Cylinder,"Carved shell foundation",building,new Vector3(0,.12f,0),new Vector3(1.72f,.08f,1.55f),new Color(.64f,.55f,.38f),.36f);
        Primitive(PrimitiveType.Cylinder,"Pearl inlay course",building,new Vector3(0,.25f,0),new Vector3(1.52f,.045f,1.38f),new Color(.75f,.69f,.53f),.72f);

        if(index%3==1) CreateChamferedHarborHall(building,height,masonry);
        else Primitive(PrimitiveType.Cylinder,"Harbor hall",building,new Vector3(0,height*.5f,0),new Vector3(1.34f,height*.5f,1.20f),masonry,.28f);
        Primitive(PrimitiveType.Cylinder,"Brass cornice",building,new Vector3(0,height-.08f,0),new Vector3(1.46f,.06f,1.32f),new Color(.70f,.49f,.28f),.72f);

        // Curved, double-sided canvas replaces the solid slabs used in the first blockout.
        CreateSailCanvas("Sail canopy - harborward",building,
            new Vector3(-.82f,height-.05f,-.72f),new Vector3(.82f,height-.05f,-.72f),
            new Vector3(.82f,height+.34f,-.02f),new Vector3(-.82f,height+.34f,-.02f),canvas,true,.075f);
        CreateSailCanvas("Sail canopy - cloudward",building,
            new Vector3(-.82f,height-.05f,.72f),new Vector3(.82f,height-.05f,.72f),
            new Vector3(.82f,height+.34f,.02f),new Vector3(-.82f,height+.34f,.02f),Color.Lerp(canvas,Color.white,.12f),false,.075f);
        var ridge=Primitive(PrimitiveType.Cylinder,"Roof ridge spar",building,new Vector3(0,height+.35f,0),new Vector3(.065f,.88f,.065f),new Color(.70f,.49f,.28f),.56f);
        ridge.transform.localRotation=Quaternion.Euler(0,0,90);
        for(int side=-1;side<=1;side+=2)
        {
            var eave=Primitive(PrimitiveType.Cylinder,"Sail canopy eave spar",building,new Vector3(0,height-.045f,side*.72f),new Vector3(.045f,.84f,.045f),new Color(.62f,.43f,.27f),.42f);
            eave.transform.localRotation=Quaternion.Euler(0,0,90);
        }

        Primitive(PrimitiveType.Cube,"Recessed sea-door",building,new Vector3(0,.43f,-.58f),new Vector3(.37f,.84f,.07f),new Color(.10f,.20f,.20f),.12f);
        CreateArchMesh("Arco da entrada",building,new Vector3(0,.72f,-.65f),
            .25f,.28f,.045f,new Color(.72f,.52f,.30f),.62f);
        Primitive(PrimitiveType.Cube,"Door threshold",building,new Vector3(0,.085f,-.69f),
            new Vector3(.61f,.08f,.28f),new Color(.59f,.53f,.41f),.32f);
        Primitive(PrimitiveType.Cube,"Door brass seam",building,new Vector3(0,.43f,-.623f),
            new Vector3(.018f,.68f,.018f),new Color(.67f,.48f,.27f),.6f);
        for(int rib=0;rib<8;rib++)
        {
            float a=rib*Mathf.PI*2f/8f;
            if(Mathf.Cos(a)<-.8f) continue;
            var trim=Primitive(PrimitiveType.Cube,"Masonry corner rib",building,
                new Vector3(Mathf.Sin(a)*.65f,height*.49f,Mathf.Cos(a)*.59f),
                new Vector3(.075f,height*.77f,.075f),Color.Lerp(masonry,new Color(.74f,.64f,.47f),.35f),.38f);
            trim.transform.localRotation=Quaternion.Euler(0,a*Mathf.Rad2Deg,0);
        }
        for(int seam=1;seam<6;seam++)
        {
            float xSeam=-.82f+1.64f*seam/6f;
            for(int side=-1;side<=1;side+=2)
            {
                var stitch=Primitive(PrimitiveType.Cube,"Roof canvas seam",building,
                    new Vector3(xSeam,height+.14f,side*.36f),new Vector3(.016f,.018f,.74f),
                    Color.Lerp(canvas,new Color(.84f,.72f,.53f),.4f),.18f);
                stitch.transform.localRotation=Quaternion.Euler(side*28f,0,0);
            }
        }
        for(int side=-1;side<=1;side+=2)
        {
            Primitive(PrimitiveType.Cylinder,"Door jamb",building,new Vector3(side*.29f,.47f,-.60f),new Vector3(.10f,.47f,.10f),new Color(.67f,.48f,.29f),.54f);
            var window=Primitive(PrimitiveType.Sphere,"Lantern window",building,new Vector3(side*.43f,height*.67f,-.58f),new Vector3(.21f,.26f,.09f),new Color(.97f,.70f,.37f),.78f);
            if(index%2==0) AddWorldGlow(window.GetComponent<Renderer>(),new Color(.76f,.40f,.16f));
        }
        CreateSailCanvas("House sail pennant",building,
            new Vector3(.56f,height+.53f,-.04f),new Vector3(.56f,height+.88f,-.04f),
            new Vector3(.98f,height+.80f,-.04f),new Vector3(.98f,height+.57f,-.04f),canvas,true,.035f);
        Primitive(PrimitiveType.Cylinder,"Pennant mast",building,new Vector3(.57f,height+.55f,.08f),new Vector3(.045f,.38f,.045f),new Color(.69f,.48f,.28f),.48f);
    }

    private GameObject CreateChamferedHarborHall(Transform parent,float height,Color color)
    {
        var go=new GameObject("Harbor hall - chamfered shell",typeof(MeshFilter),typeof(MeshRenderer));
        go.transform.SetParent(parent,false);
        const int sides=8;
        float[] ys={.28f,.43f,height-.22f,height};
        float[] halfWidths={.63f,.67f,.60f,.54f};
        float[] halfDepths={.55f,.58f,.52f,.47f};
        var vertices=new Vector3[ys.Length*sides];
        var uv=new Vector2[vertices.Length];
        for(int ring=0;ring<ys.Length;ring++)
        {
            float hx=halfWidths[ring],hz=halfDepths[ring],cut=Mathf.Min(hx,hz)*.20f;
            Vector2[] outline={
                new Vector2(-hx+cut,hz),new Vector2(hx-cut,hz),new Vector2(hx,hz-cut),new Vector2(hx,-hz+cut),
                new Vector2(hx-cut,-hz),new Vector2(-hx+cut,-hz),new Vector2(-hx,-hz+cut),new Vector2(-hx,hz-cut)
            };
            for(int i=0;i<sides;i++)
            {
                int index=ring*sides+i;
                vertices[index]=new Vector3(outline[i].x,ys[ring],outline[i].y);
                uv[index]=new Vector2((outline[i].x+hx)/(2f*hx),ys[ring]/height);
            }
        }
        var triangles=new List<int>();
        for(int ring=0;ring<ys.Length-1;ring++)
        for(int i=0;i<sides;i++)
        {
            int next=(i+1)%sides;
            int a=ring*sides+i,b=ring*sides+next,c=(ring+1)*sides+next,d=(ring+1)*sides+i;
            triangles.Add(a);triangles.Add(b);triangles.Add(c);
            triangles.Add(a);triangles.Add(c);triangles.Add(d);
        }
        int topCenter=vertices.Length;
        Array.Resize(ref vertices,vertices.Length+1);
        Array.Resize(ref uv,uv.Length+1);
        vertices[topCenter]=new Vector3(0,height,0);uv[topCenter]=new Vector2(.5f,1f);
        int topRing=(ys.Length-1)*sides;
        for(int i=0;i<sides;i++){triangles.Add(topCenter);triangles.Add(topRing+i);triangles.Add(topRing+(i+1)%sides);}
        var mesh=new Mesh();mesh.name="Chamfered harbor shell mesh";mesh.vertices=vertices;mesh.uv=uv;mesh.triangles=triangles.ToArray();mesh.RecalculateNormals();mesh.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(Resources.Load<Material>("NacarStandard"));material.color=color;material.SetFloat("_Glossiness",.3f);
        go.GetComponent<MeshRenderer>().material=material;
        return go;
    }

    private GameObject CreateSailCanvas(string label,Transform parent,Vector3 corner00,Vector3 corner10,Vector3 corner11,Vector3 corner01,Color color,bool reverse,float billow)
    {
        const int divisions=6;
        int width=divisions+1;
        var vertices=new Vector3[width*width];
        var uv=new Vector2[vertices.Length];
        for(int y=0;y<=divisions;y++)
        for(int x=0;x<=divisions;x++)
        {
            float u=x/(float)divisions,v=y/(float)divisions;
            Vector3 low=Vector3.Lerp(corner00,corner10,u),high=Vector3.Lerp(corner01,corner11,u);
            Vector3 point=Vector3.Lerp(low,high,v);
            point.y+=Mathf.Sin(u*Mathf.PI)*Mathf.Sin(v*Mathf.PI)*billow;
            int index=y*width+x;vertices[index]=point;uv[index]=new Vector2(u,v);
        }
        var triangles=new List<int>();
        for(int y=0;y<divisions;y++)
        for(int x=0;x<divisions;x++)
        {
            int a=y*width+x,b=a+1,d=(y+1)*width+x,c=d+1;
            if(reverse){triangles.Add(a);triangles.Add(c);triangles.Add(b);triangles.Add(a);triangles.Add(d);triangles.Add(c);}
            else{triangles.Add(a);triangles.Add(b);triangles.Add(c);triangles.Add(a);triangles.Add(c);triangles.Add(d);}
        }
        var frontTriangles=triangles.ToArray();
        var allVertices=new Vector3[vertices.Length*2];var allUv=new Vector2[uv.Length*2];
        Array.Copy(vertices,0,allVertices,0,vertices.Length);Array.Copy(vertices,0,allVertices,vertices.Length,vertices.Length);
        Array.Copy(uv,0,allUv,0,uv.Length);Array.Copy(uv,0,allUv,uv.Length,uv.Length);
        for(int i=0;i<frontTriangles.Length;i+=3)
        {
            triangles.Add(frontTriangles[i]+vertices.Length);
            triangles.Add(frontTriangles[i+2]+vertices.Length);
            triangles.Add(frontTriangles[i+1]+vertices.Length);
        }
        var go=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));go.transform.SetParent(parent,false);
        var mesh=new Mesh();mesh.name=label+" curved canvas";mesh.vertices=allVertices;mesh.uv=allUv;mesh.triangles=triangles.ToArray();mesh.RecalculateNormals();mesh.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(Resources.Load<Material>("NacarStandard"));material.color=color;material.SetFloat("_Glossiness",.36f);
        go.GetComponent<MeshRenderer>().material=material;
        return go;
    }

    private void BuildArena()
    {
        sharedArenaFallback=new GameObject("Shared arena blockout - replaceable 3D fallback");
        sharedArenaFallback.transform.SetParent(arenaWorld.transform,false);
        // Regions may replace this shared blockout with a purpose-built
        // Resources prefab. The fallback keeps the campaign playable while
        // those original 3D environments are authored incrementally.
        Primitive(PrimitiveType.Cube,"Hall foundation",sharedArenaFallback.transform,new Vector3(0,-.64f,1f),new Vector3(23.2f,1.25f,33f),new Color(.12f,.17f,.18f),.16f);
        var arenaFloor=Primitive(PrimitiveType.Cube,"Nacre hall floor",sharedArenaFallback.transform,new Vector3(0,-.035f,1f),new Vector3(22.6f,.12f,32f),new Color(.64f,.66f,.63f),.35f);

        Texture2D shellstone=Resources.Load<Texture2D>("Environments/nacre-shellstone-albedo-v01");
        Material floorMaterial=null;
        if(shellstone!=null)
        {
            floorMaterial=new Material(Resources.Load<Material>("NacarStandard"));
            floorMaterial.name="Nacre shellstone arena base";
            floorMaterial.mainTexture=shellstone;
            floorMaterial.color=new Color(.64f,.73f,.77f);
            floorMaterial.mainTextureScale=new Vector2(8f,11f);
            floorMaterial.SetFloat("_Glossiness",.24f);
            arenaFloor.GetComponent<Renderer>().sharedMaterial=floorMaterial;
            Color[] stoneTints={new Color(.69f,.77f,.80f),new Color(.63f,.72f,.76f),new Color(.73f,.78f,.77f),new Color(.60f,.69f,.74f)};
            Material[] stoneMaterials=new Material[stoneTints.Length];
            Material[] seamMaterials=new Material[stoneTints.Length];
            for(int i=0;i<stoneTints.Length;i++)
            {
                stoneMaterials[i]=new Material(floorMaterial);
                stoneMaterials[i].name="Nacre irregular paver "+i;
                stoneMaterials[i].color=stoneTints[i];
                stoneMaterials[i].mainTextureScale=Vector2.one;
                seamMaterials[i]=new Material(floorMaterial);
                seamMaterials[i].name="Nacre paver edge "+i;
                seamMaterials[i].color=Color.Lerp(stoneTints[i],new Color(.13f,.19f,.22f),.30f);
                seamMaterials[i].mainTextureScale=Vector2.one;
                seamMaterials[i].SetFloat("_Glossiness",.12f);
            }
            BuildIrregularHallPavers(sharedArenaFallback.transform,stoneMaterials,seamMaterials,-10.9f,10.9f,-14.5f,16.5f);
        }
        for(int side=-1;side<=1;side+=2)
        {
            Primitive(PrimitiveType.Cube,"Hall side wall",sharedArenaFallback.transform,new Vector3(side*11.15f,4.2f,1f),new Vector3(.65f,8.4f,32f),new Color(.35f,.40f,.40f),.3f);
            for(int i=0;i<7;i++)
            {
                float z=-11f+i*3.8f;
                Primitive(PrimitiveType.Cube,"Hall wall pier",sharedArenaFallback.transform,new Vector3(side*10.72f,3.15f,z),new Vector3(.75f,6.3f,.92f),new Color(.55f,.56f,.52f),.4f);
                Primitive(PrimitiveType.Cube,"Hall pier capital",sharedArenaFallback.transform,new Vector3(side*10.72f,6.15f,z),new Vector3(1.12f,.38f,1.18f),new Color(.72f,.62f,.46f),.72f);
                Primitive(PrimitiveType.Cube,"Hall pier base",sharedArenaFallback.transform,new Vector3(side*10.72f,.38f,z),new Vector3(1.08f,.72f,1.15f),new Color(.63f,.55f,.43f),.68f);
                var lamp=Primitive(PrimitiveType.Sphere,"Hall sea-glass sconce",sharedArenaFallback.transform,new Vector3(side*10.25f,4.5f,z),new Vector3(.2f,.37f,.2f),new Color(.38f,.88f,.79f),.94f);
                AddWorldGlow(lamp.GetComponent<Renderer>(),new Color(.18f,.68f,.60f));
            }
        }
        Primitive(PrimitiveType.Cube,"Hall far wall",sharedArenaFallback.transform,new Vector3(0,4.2f,15.0f),new Vector3(22.4f,8.4f,.65f),new Color(.34f,.39f,.39f),.3f);
        for(int i=-3;i<=3;i++)
        {
            float x=i*3.05f;
            Primitive(PrimitiveType.Cube,"Far wall pilaster",sharedArenaFallback.transform,new Vector3(x,3.2f,14.5f),new Vector3(.68f,6.4f,1.1f),new Color(.56f,.56f,.51f),.42f);
        }

        for(int side=-1;side<=1;side+=2)
        {
            for(int row=0;row<3;row++)
            {
                float z=-3.9f+row*3.1f;
                Primitive(PrimitiveType.Cylinder,"Carved boundary pillar",sharedArenaFallback.transform,new Vector3(side*9.45f,.95f,z),new Vector3(.42f,1.9f,.42f),new Color(.48f,.54f,.52f),.38f);
                Primitive(PrimitiveType.Cylinder,"Pillar lower brass ring",sharedArenaFallback.transform,new Vector3(side*9.45f,.31f,z),new Vector3(.58f,.09f,.58f),new Color(.77f,.58f,.35f),.78f);
                Primitive(PrimitiveType.Cylinder,"Pillar cap",sharedArenaFallback.transform,new Vector3(side*9.45f,1.92f,z),new Vector3(.68f,.16f,.68f),new Color(.77f,.62f,.42f),.72f);
                var lamp=Primitive(PrimitiveType.Sphere,"Sea-glass boundary lamp",sharedArenaFallback.transform,new Vector3(side*9.45f,2.18f,z),new Vector3(.24f,.30f,.24f),new Color(.49f,.93f,.84f),.92f);
                AddWorldGlow(lamp.GetComponent<Renderer>(),new Color(.24f,.79f,.70f));
            }
        }

        // Pale stone arches and brass keystones frame the enemy side of the arena.
        for(int i=0;i<3;i++)
        {
            if(i==1) continue;
            float x=-5.35f+i*5.35f;
            float halfWidth=i==1?2.50f:1.85f;
            float height=i==1?3.45f:2.75f;
            float z=10.2f+(i==1?.25f:0f);
            CreateArchMesh("Broken nacre arcade",sharedArenaFallback.transform,new Vector3(x,.08f,z),halfWidth,height,.19f,new Color(.67f,.68f,.61f),.58f);
            Primitive(PrimitiveType.Cylinder,"Arcade foot - left",sharedArenaFallback.transform,new Vector3(x-halfWidth,.75f,z),new Vector3(.46f,1.48f,.48f),new Color(.59f,.62f,.56f),.47f);
            Primitive(PrimitiveType.Cylinder,"Arcade foot - right",sharedArenaFallback.transform,new Vector3(x+halfWidth,.75f,z),new Vector3(.46f,1.48f,.48f),new Color(.59f,.62f,.56f),.47f);
            Primitive(PrimitiveType.Cylinder,"Arcade brass foot - left",sharedArenaFallback.transform,new Vector3(x-halfWidth,.14f,z),new Vector3(.66f,.10f,.66f),new Color(.79f,.62f,.39f),.82f);
            Primitive(PrimitiveType.Cylinder,"Arcade brass foot - right",sharedArenaFallback.transform,new Vector3(x+halfWidth,.14f,z),new Vector3(.66f,.10f,.66f),new Color(.79f,.62f,.39f),.82f);
            var keystone=Primitive(PrimitiveType.Sphere,"Arcade sea-glass keystone",sharedArenaFallback.transform,new Vector3(x,height+.16f,z),new Vector3(.24f,.31f,.20f),new Color(.42f,.92f,.82f),.9f);
            AddWorldGlow(keystone.GetComponent<Renderer>(),new Color(.21f,.73f,.68f));
        }

        BuildRegionalArenaDressing();
    }

    private void BuildIrregularHallPavers(Transform parent,Material[] stoneMaterials,Material[] seamMaterials,float minX,float maxX,float minZ,float maxZ)
    {
        var random=new System.Random(48271);
        var sites=new List<Vector2>();
        var mergedVertices=new List<Vector3>();
        var mergedUvs=new List<Vector2>();
        var mergedTriangles=new List<int>[stoneMaterials.Length*2];
        for(int i=0;i<mergedTriangles.Length;i++) mergedTriangles[i]=new List<int>();
        // Smaller, densely packed paving stones make the ground read as part
        // of a large environment instead of a handful of oversized board tiles.
        const int columns=28;
        const int rows=38;
        float cellWidth=(maxX-minX)/columns;
        float cellDepth=(maxZ-minZ)/rows;
        for(int row=0;row<rows;row++)
        for(int col=0;col<columns;col++)
        {
            float x=minX+cellWidth*.5f+col*cellWidth+((float)random.NextDouble()-.5f)*cellWidth*.38f;
            float z=minZ+cellDepth*.5f+row*cellDepth+((float)random.NextDouble()-.5f)*cellDepth*.40f;
            sites.Add(new Vector2(Mathf.Clamp(x,minX+.15f,maxX-.15f),Mathf.Clamp(z,minZ+.15f,maxZ-.15f)));
        }

        for(int siteIndex=0;siteIndex<sites.Count;siteIndex++)
        {
            Vector2 site=sites[siteIndex];
            var cell=new List<Vector2>{new Vector2(minX,minZ),new Vector2(maxX,minZ),new Vector2(maxX,maxZ),new Vector2(minX,maxZ)};
            // Even with jittered site positions, a Voronoi cell is bounded by
            // its nearby lattice neighbors. Avoid comparing every stone with
            // every other stone so a dense natural paving remains inexpensive.
            int siteRow=siteIndex/columns;
            int siteColumn=siteIndex%columns;
            for(int otherRow=Mathf.Max(0,siteRow-3);otherRow<=Mathf.Min(rows-1,siteRow+3) && cell.Count>=3;otherRow++)
            for(int otherColumn=Mathf.Max(0,siteColumn-3);otherColumn<=Mathf.Min(columns-1,siteColumn+3) && cell.Count>=3;otherColumn++)
            {
                int otherIndex=otherRow*columns+otherColumn;
                if(otherIndex==siteIndex) continue;
                Vector2 other=sites[otherIndex];
                Vector2 normal=2f*(other-site);
                float limit=Vector2.Dot(other,other)-Vector2.Dot(site,site);
                cell=ClipVoronoiCell(cell,normal,limit);
            }
            if(cell.Count<3) continue;

            Vector2 center=Vector2.zero;
            foreach(Vector2 point in cell) center+=point;
            center/=cell.Count;
            float inset=.985f+(float)random.NextDouble()*.008f;
            for(int i=0;i<cell.Count;i++) cell[i]=center+(cell[i]-center)*inset;
            float topY=.036f+(float)random.NextDouble()*.020f;
            float bottomY=.006f;

            var vertices=new List<Vector3>();
            var uvs=new List<Vector2>();
            var topTriangles=new List<int>();
            var edgeTriangles=new List<int>();
            for(int i=0;i<cell.Count;i++)
            {
                Vector2 point=cell[i]-center;
                vertices.Add(new Vector3(point.x,topY,point.y));
                uvs.Add(new Vector2(point.x*.30f+.5f,point.y*.30f+.5f));
            }
            int centerIndex=vertices.Count;
            vertices.Add(new Vector3(0f,topY,0f));
            uvs.Add(new Vector2(.5f,.5f));
            for(int i=0;i<cell.Count;i++)
            {
                int next=(i+1)%cell.Count;
                topTriangles.Add(centerIndex); topTriangles.Add(next); topTriangles.Add(i);

                Vector2 a=cell[i]-center, b=cell[next]-center;
                int edgeStart=vertices.Count;
                vertices.Add(new Vector3(a.x,topY,a.y));
                vertices.Add(new Vector3(b.x,topY,b.y));
                vertices.Add(new Vector3(b.x,bottomY,b.y));
                vertices.Add(new Vector3(a.x,bottomY,a.y));
                uvs.Add(Vector2.zero); uvs.Add(Vector2.right); uvs.Add(Vector2.one); uvs.Add(Vector2.up);
                edgeTriangles.Add(edgeStart); edgeTriangles.Add(edgeStart+1); edgeTriangles.Add(edgeStart+2);
                edgeTriangles.Add(edgeStart); edgeTriangles.Add(edgeStart+2); edgeTriangles.Add(edgeStart+3);
            }

            int materialIndex=random.Next(stoneMaterials.Length);
            int vertexOffset=mergedVertices.Count;
            Vector3 paverOffset=new Vector3(center.x,0f,center.y);
            for(int i=0;i<vertices.Count;i++) mergedVertices.Add(vertices[i]+paverOffset);
            mergedUvs.AddRange(uvs);
            for(int i=0;i<topTriangles.Count;i++) mergedTriangles[materialIndex*2].Add(vertexOffset+topTriangles[i]);
            for(int i=0;i<edgeTriangles.Count;i++) mergedTriangles[materialIndex*2+1].Add(vertexOffset+edgeTriangles[i]);
        }

        var combinedMesh=new Mesh();
        combinedMesh.name="Combined irregular shellstone arena floor";
        combinedMesh.SetVertices(mergedVertices); combinedMesh.SetUVs(0,mergedUvs);
        combinedMesh.subMeshCount=mergedTriangles.Length;
        for(int i=0;i<mergedTriangles.Length;i++) combinedMesh.SetTriangles(mergedTriangles[i],i,false);
        combinedMesh.RecalculateNormals(); combinedMesh.RecalculateBounds();
        var pavers=new GameObject("Weathered irregular shellstone paving",typeof(MeshFilter),typeof(MeshRenderer));
        pavers.transform.SetParent(parent,false);
        pavers.GetComponent<MeshFilter>().sharedMesh=combinedMesh;
        var materials=new Material[mergedTriangles.Length];
        for(int i=0;i<stoneMaterials.Length;i++)
        {
            materials[i*2]=stoneMaterials[i];
            materials[i*2+1]=seamMaterials[i];
        }
        pavers.GetComponent<MeshRenderer>().sharedMaterials=materials;
        Debug.Log("Arena floor generated as "+sites.Count+" irregular stone cells in one combined mesh.");
    }

    private static List<Vector2> ClipVoronoiCell(List<Vector2> polygon,Vector2 normal,float limit)
    {
        var clipped=new List<Vector2>();
        if(polygon.Count==0) return clipped;
        Vector2 previous=polygon[polygon.Count-1];
        float previousDistance=Vector2.Dot(normal,previous)-limit;
        for(int i=0;i<polygon.Count;i++)
        {
            Vector2 current=polygon[i];
            float currentDistance=Vector2.Dot(normal,current)-limit;
            bool previousInside=previousDistance<=0f;
            bool currentInside=currentDistance<=0f;
            if(previousInside!=currentInside)
            {
                float denominator=previousDistance-currentDistance;
                float t=Mathf.Abs(denominator)<.000001f?0f:previousDistance/denominator;
                clipped.Add(Vector2.LerpUnclamped(previous,current,t));
            }
            if(currentInside) clipped.Add(current);
            previous=current;
            previousDistance=currentDistance;
        }
        return clipped;
    }

    private GameObject NewRegionalArenaSet(string key)
    {
        var root=new GameObject("Regional arena dressing - "+key);
        root.transform.SetParent(arenaWorld.transform,false);
        root.transform.localPosition=new Vector3(0f,0f,2f);
        regionalArenaDressing[key]=root;
        return root;
    }

    private void LoadRegionalArenaModels(CampaignRegionRecord region)
    {
        string key=region==null?string.Empty:region.key;
        if(loadedArenaRegionKey==key) return;
        foreach(GameObject old in regionalArenaModels.Values)
            if(old!=null) { old.SetActive(false); Destroy(old); }
        foreach(GameObject old in regionalHorizons.Values)
            if(old!=null) { old.SetActive(false); Destroy(old); }
        regionalArenaModels.Clear();
        regionalHorizons.Clear();
        loadedArenaRegionKey=key;
        if(region==null) return;
        GameObject prefab=string.IsNullOrWhiteSpace(region.arenaPrefabResource)?null:Resources.Load<GameObject>(region.arenaPrefabResource);
        bool hasModules=region.sceneryModules!=null && region.sceneryModules.Length>0;
        if(prefab==null && !hasModules)
        {
            if(!string.IsNullOrWhiteSpace(region.arenaPrefabResource)) Debug.LogWarning("Arena 3D de "+region.name+" não encontrada. Usando o cenário compartilhado.");
            return;
        }
        GameObject instance=new GameObject("Cenário da região - "+region.key);
        instance.transform.SetParent(arenaWorld.transform,false);
        if(prefab!=null) Instantiate(prefab,instance.transform,false);
        // Vigília's continuous 3D route already contains its beacons, arches
        // and paving. Legacy modular props overlap that authored environment.
        if(hasModules && !(key=="vigilia" && prefab!=null))
            foreach(var module in region.sceneryModules)
            {
                if(module==null || string.IsNullOrWhiteSpace(module.resource)) continue;
                var source=Resources.Load<GameObject>(module.resource);
                if(source==null) { Debug.LogWarning("Módulo de cenário ausente: "+module.resource); continue; }
                if(!NacarSceneryPlacement.IsValid(module.repeatCount,module.repeatOffset) ||
                   !NacarSceneryPlacement.ValidVariation(module.yawVariation,module.scaleVariation))
                { Debug.LogWarning("Repetição inválida no módulo: "+module.resource); continue; }
                for(int i=0;i<module.repeatCount;i++)
                {
                    var piece=Instantiate(source,instance.transform,false);
                    Vector3 origin=module.position+NacarSceneryPlacement.EncounterOffset(region.arenaAdvancesBetweenWaves,
                        module.encounter,region.encounterOffsets,region.encounterLateralOffsets,
                        region.waveAdvanceDistance>0f?region.waveAdvanceDistance:3.6f);
                    piece.transform.localPosition=NacarSceneryPlacement.Position(origin,module.repeatOffset,i);
                    piece.transform.localRotation=NacarSceneryPlacement.Rotation(module.rotation,module.variationSeed,i,module.yawVariation);
                    piece.transform.localScale=Vector3.one*NacarSceneryPlacement.Scale(module.scale>0f?module.scale:1f,module.variationSeed,i,module.scaleVariation);
                }
            }
        instance.name="Ambiente 3D da região - "+region.key;
        instance.transform.localPosition=Vector3.zero;
        instance.transform.localRotation=Quaternion.identity;
        instance.transform.localScale=Vector3.one;
        NacarRegionalAtmosphere.Build(string.IsNullOrWhiteSpace(region.horizonStyle)?region.key:region.horizonStyle,instance.transform);
        NacarScenicMotion.Build(region.key,instance.transform);
        NacarRegionalInlays.Build(region.key,instance.transform);
        if(region.key=="vigilia")
        {
            NacarVigiliaSails.Build(instance.transform);
            NacarVigiliaEngraving.Build(instance.transform);
            NacarVigiliaStone.Apply(instance.transform);
        }
        instance.SetActive(false);
        regionalArenaModels[region.key]=instance;
        if(!string.IsNullOrWhiteSpace(region.horizonPrefabResource))
        {
            GameObject horizonPrefab=Resources.Load<GameObject>(region.horizonPrefabResource);
            if(horizonPrefab!=null)
            {
                GameObject horizon=Instantiate(horizonPrefab,arenaWorld.transform,false);
                horizon.name="Horizonte 3D da região - "+region.key;
                horizon.SetActive(false);
                regionalHorizons[region.key]=horizon;
            }
        }
        else if(!string.IsNullOrWhiteSpace(region.horizonStyle))
        {
            GameObject horizon=NacarRegionalHorizon.Build(region.horizonStyle,arenaWorld.transform);
            horizon.SetActive(false);
            regionalHorizons[region.key]=horizon;
        }
    }

    private void BuildRegionalArenaDressing()
    {
        GameObject vigilia=NewRegionalArenaSet("vigilia");
        CreateArchMesh("Vigilia - sunrise meridian",vigilia.transform,new Vector3(0,.12f,8.25f),3.25f,3.55f,.19f,new Color(.84f,.68f,.43f),.84f);
        CreateTorus("Vigilia - inner tide lens",vigilia.transform,new Vector3(0,2.52f,8.08f),1.58f,.085f,72,new Color(.36f,.91f,.82f),.91f,true);
        for(int side=-1;side<=1;side+=2)
        {
            Primitive(PrimitiveType.Cylinder,"Vigilia - meridian footing",vigilia.transform,new Vector3(side*3.36f,.18f,8.05f),new Vector3(.56f,.20f,.56f),new Color(.78f,.60f,.36f),.82f);
            var pearl=Primitive(PrimitiveType.Sphere,"Vigilia - meridian pearl",vigilia.transform,new Vector3(side*3.36f,2.12f,8.05f),new Vector3(.26f,.34f,.26f),new Color(.58f,.96f,.86f),.92f);
            AddWorldGlow(pearl.GetComponent<Renderer>(),new Color(.24f,.78f,.68f));
        }

        GameObject agulhas=NewRegionalArenaSet("agulhas");
        CreateArchMesh("Agulhas - fractured cloud gate",agulhas.transform,new Vector3(0,.10f,8.45f),3.05f,3.25f,.22f,new Color(.43f,.48f,.65f),.68f);
        float[] spireHeights={2.5f,3.25f,2.1f,3.05f};
        for(int i=0;i<spireHeights.Length;i++)
        {
            int side=i%2==0?-1:1;
            float x=side*(5.65f+(i/2)*1.0f), z=4.85f+(i/2)*2.05f, height=spireHeights[i];
            var spire=RevolvedMeshPart("Agulhas - basalt needle "+(i+1),agulhas.transform,new Vector3(x,0,z),new[]{new Vector3(.08f,.46f,.43f),new Vector3(height*.44f,.33f,.29f),new Vector3(height*.83f,.18f,.16f),new Vector3(height,.015f,.015f)},7,new Color(.25f,.29f,.39f),.30f);
            spire.transform.localRotation=Quaternion.Euler(0,0,side*(8+i%3*5));
            var shard=Primitive(PrimitiveType.Sphere,"Agulhas - suspended sea glass",agulhas.transform,new Vector3(x-side*.42f,height*.68f,z-.18f),new Vector3(.15f,.36f,.14f),new Color(.44f,.78f,.93f),.92f);
            shard.transform.localRotation=Quaternion.Euler(0,0,side*22f);
            AddWorldGlow(shard.GetComponent<Renderer>(),new Color(.20f,.53f,.82f));
        }
        for(int side=-1;side<=1;side+=2)
        {
            var floater=Primitive(PrimitiveType.Sphere,"Agulhas - drifting rock",agulhas.transform,new Vector3(side*4.55f,2.45f,7.35f),new Vector3(1.10f,.48f,.72f),new Color(.31f,.35f,.44f),.18f);
            floater.transform.localRotation=Quaternion.Euler(0,0,side*12f);
        }

        GameObject tormentas=NewRegionalArenaSet("tormentas");
        CreateArchMesh("Tormentas - broken storm crown",tormentas.transform,new Vector3(0,.16f,8.55f),4.0f,3.75f,.25f,new Color(.48f,.54f,.77f),.82f);
        var stormRing=CreateTorus("Tormentas - ion halo",tormentas.transform,new Vector3(0,3.18f,8.22f),2.78f,.11f,88,new Color(.48f,.79f,1f),.94f,true);
        stormRing.transform.localRotation=Quaternion.Euler(0,0,18f);
        for(int side=-1;side<=1;side+=2)
        {
            float x=side*5.65f;
            Primitive(PrimitiveType.Cylinder,"Tormentas - conductor base",tormentas.transform,new Vector3(x,.22f,6.15f),new Vector3(.78f,.24f,.78f),new Color(.41f,.46f,.64f),.82f);
            Primitive(PrimitiveType.Cylinder,"Tormentas - conductor spindle",tormentas.transform,new Vector3(x,1.62f,6.15f),new Vector3(.27f,1.42f,.27f),new Color(.58f,.63f,.79f),.76f);
            var coil=CreateTorus("Tormentas - ion coil",tormentas.transform,new Vector3(x,2.45f,6.15f),.56f,.075f,48,new Color(.55f,.79f,1f),.95f,true);
            coil.transform.localRotation=Quaternion.Euler(0,0,side*25f);
            var core=Primitive(PrimitiveType.Sphere,"Tormentas - conductor core",tormentas.transform,new Vector3(x,3.06f,6.15f),new Vector3(.29f,.43f,.29f),new Color(.57f,.82f,1f),.96f);
            AddWorldGlow(core.GetComponent<Renderer>(),new Color(.31f,.55f,1f));
        }

        GameObject espiral=NewRegionalArenaSet("espiral");
        CreateArchMesh("Espiral - observatory shell gate",espiral.transform,new Vector3(0,.12f,8.55f),4.25f,3.65f,.24f,new Color(.75f,.72f,.62f),.86f);
        var zenith=CreateTorus("Espiral - zenith instrument",espiral.transform,new Vector3(0,3.28f,8.38f),2.28f,.10f,88,new Color(.44f,.91f,.86f),.96f,true);
        zenith.transform.localRotation=Quaternion.Euler(0,0,-17f);
        for(int i=0;i<5;i++)
        {
            float angle=Mathf.PI*(.16f+i*.17f);
            float x=Mathf.Cos(angle)*3.58f;
            float y=.62f+Mathf.Sin(angle)*2.65f;
            var shell=Primitive(PrimitiveType.Sphere,"Espiral - orbiting shell lens",espiral.transform,new Vector3(x,y,8.15f),new Vector3(.34f,.48f,.23f),i%2==0?new Color(.54f,.92f,.84f):new Color(.91f,.72f,.44f),.94f);
            shell.transform.localRotation=Quaternion.Euler(0,0,-(angle*Mathf.Rad2Deg+35f));
            AddWorldGlow(shell.GetComponent<Renderer>(),i%2==0?new Color(.19f,.73f,.68f):new Color(.78f,.49f,.22f));
        }
        for(int side=-1;side<=1;side+=2)
        {
            float x=side*5.75f;
            var instrument=CreateTorus("Espiral - lateral measuring ring",espiral.transform,new Vector3(x,2.02f,7.75f),.88f,.075f,48,new Color(.78f,.61f,.38f),.9f,true);
            instrument.transform.localRotation=Quaternion.Euler(0,0,side*24f);
            var lens=Primitive(PrimitiveType.Sphere,"Espiral - tide lens",espiral.transform,new Vector3(x,2.02f,7.78f),new Vector3(.21f,.21f,.17f),new Color(.42f,.94f,.89f),.98f);
            AddWorldGlow(lens.GetComponent<Renderer>(),new Color(.2f,.77f,.7f));
        }
        foreach(GameObject root in regionalArenaDressing.Values) root.SetActive(false);
    }

    private void RefreshRegionalArenaDressing(bool battleVisible)
    {
        CampaignRegionRecord region=CurrentBattleRegion();
        bool summonSet=page==Page.Summon;
        bool hasDedicatedArena=region!=null && regionalArenaModels.ContainsKey(region.key);
        if(sharedArenaFallback!=null) sharedArenaFallback.SetActive(battleVisible && (summonSet || !hasDedicatedArena));
        foreach(var pair in regionalArenaDressing)
            pair.Value.SetActive(battleVisible && !summonSet && !hasDedicatedArena && region!=null && string.Equals(pair.Key,region.key,StringComparison.OrdinalIgnoreCase));
        foreach(var pair in regionalArenaModels)
            pair.Value.SetActive(battleVisible && !summonSet && region!=null && string.Equals(pair.Key,region.key,StringComparison.OrdinalIgnoreCase));
        foreach(var pair in regionalHorizons)
            pair.Value.SetActive(battleVisible && !summonSet && region!=null && string.Equals(pair.Key,region.key,StringComparison.OrdinalIgnoreCase));
    }

    private GameObject CreateArchMesh(string label,Transform parent,Vector3 position,float halfWidth,float height,float tube,Color color,float gloss)
    {
        const int segments=40;
        const int sides=10;
        var go=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
        go.transform.SetParent(parent,false);
        go.transform.localPosition=position;
        var vertices=new Vector3[(segments+1)*(sides+1)];
        for(int i=0;i<=segments;i++)
        {
            float angle=Mathf.PI*i/segments;
            Vector3 center=new Vector3(Mathf.Cos(angle)*halfWidth,Mathf.Sin(angle)*height,0f);
            Vector3 tangent=new Vector3(-Mathf.Sin(angle)*halfWidth,Mathf.Cos(angle)*height,0f).normalized;
            Vector3 normal=new Vector3(tangent.y,-tangent.x,0f);
            for(int j=0;j<=sides;j++)
            {
                float sideAngle=Mathf.PI*2f*j/sides;
                vertices[i*(sides+1)+j]=center+normal*(Mathf.Cos(sideAngle)*tube)+Vector3.forward*(Mathf.Sin(sideAngle)*tube);
            }
        }
        var triangles=new int[segments*sides*6];
        int index=0;
        for(int i=0;i<segments;i++)
        for(int j=0;j<sides;j++)
        {
            int a=i*(sides+1)+j,b=(i+1)*(sides+1)+j,c=b+1,d=a+1;
            triangles[index++]=a;triangles[index++]=b;triangles[index++]=c;
            triangles[index++]=a;triangles[index++]=c;triangles[index++]=d;
        }
        var mesh=new Mesh();
        mesh.name=label+" mesh";
        mesh.vertices=vertices;mesh.triangles=triangles;mesh.RecalculateNormals();mesh.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(Resources.Load<Material>("NacarStandard"));
        material.color=color;material.SetFloat("_Glossiness",gloss);
        go.GetComponent<MeshRenderer>().material=material;
        return go;
    }

    private void PositionBackdrop(GameObject backdrop)
    {
        if (backdrop == null || gameCamera == null) return;
        if (backdrop.transform.parent != gameCamera.transform)
            backdrop.transform.SetParent(gameCamera.transform, false);
        float distance = 80f;
        backdrop.transform.localPosition = new Vector3(0,0,distance);
        // Unity's built-in Quad faces the camera on local forward; keep its
        // default orientation when it is placed in front of the camera.
        backdrop.transform.localRotation = Quaternion.identity;
        float height = gameCamera.orthographic
            ? gameCamera.orthographicSize * 2f * 1.05f
            : 2f * distance * Mathf.Tan(gameCamera.fieldOfView * Mathf.Deg2Rad * .5f) * 1.05f;
        float width = height * Mathf.Max(gameCamera.aspect, 1.78f);
        backdrop.transform.localScale = new Vector3(width, height, 1f);
    }

    private GameObject CreateEnvironmentBackdrop(string texturePath,string objectName)
    {
        Texture2D sky = Resources.Load<Texture2D>(texturePath);
        if (sky == null)
        {
            Debug.LogError("Panorama não encontrado em Resources/"+texturePath);
            return null;
        }
        var backdrop = GameObject.CreatePrimitive(PrimitiveType.Quad);
        backdrop.name = objectName;
        var collider = backdrop.GetComponent<Collider>();
        if (collider != null)
        {
            if (Application.isPlaying) Destroy(collider);
            else DestroyImmediate(collider);
        }
        var renderer = backdrop.GetComponent<Renderer>();
        Material sharedBackdrop=Resources.Load<Material>("NacarBackdrop");
        Shader fallbackShader=sharedBackdrop==null?Shader.Find("Unlit/Texture"):null;
        if(sharedBackdrop==null && fallbackShader==null)
        {
            Debug.LogError("Material e shader Unlit/Texture não foram incluídos no build.");
            if (Application.isPlaying) Destroy(backdrop);
            else DestroyImmediate(backdrop);
            return null;
        }
        var material = sharedBackdrop!=null?new Material(sharedBackdrop):new Material(fallbackShader);
        material.mainTexture = sky;
        renderer.material = material;
        renderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows = false;
        Debug.Log("Panorama carregado: "+texturePath+" ("+sky.width+"x"+sky.height+")");
        backdrop.SetActive(false);
        return backdrop;
    }

    private void CreateHubBackdrop()
    {
        hubBackdrop=CreateEnvironmentBackdrop("Environments/battle-sky-vigil-v01","Bastion sky - distant archipelago");
    }

    private void CreateArenaBackdrop()
    {
        Texture2D sky=Resources.Load<Texture2D>(BattleBackdropPath());
        if(sky==null) return;
        loadedBattleBackdrop=sky;
        arenaBackdrop=CreateEnvironmentBackdrop(BattleBackdropPath(),"Battle sky - distant archipelago");
    }

    private void SetWorldMode(bool battle,bool harborVisible=true)
    {
        if(battle) EnsureArenaBuilt();
        RemoveCameraImpact();
        ClearBattleFocus();
        CampaignRegionRecord activeRegion=CurrentBattleRegion();
        NacarRegionalLighting.Apply(sun,battle && page!=Page.Summon,activeRegion==null?null:activeRegion.key);
        NacarRegionalLighting.ApplyActorLight(actorRimLight,battle && page!=Page.Summon,activeRegion==null?null:activeRegion.key);
        if(gameCamera!=null)
        {
            var grade=gameCamera.GetComponent<NacarBattleGrade>();
            if(grade!=null) grade.Configure(battleColorEnabled && battle && page!=Page.Summon,activeRegion==null?null:activeRegion.key);
        }
        if(battle && page!=Page.Summon) LoadRegionalArenaModels(activeRegion);
        bool regionalBattleSky=battle && page!=Page.Summon && activeRegion!=null &&
            (!string.IsNullOrWhiteSpace(activeRegion.arenaPrefabResource) ||
             (activeRegion.sceneryModules!=null && activeRegion.sceneryModules.Length>0));
        Material regionalSky=null;
        if(regionalBattleSky)
        {
            if(!regionalSkies.TryGetValue(activeRegion.key,out regionalSky))
            {
                Texture2D sky=string.IsNullOrWhiteSpace(activeRegion.skyResource)?null:Resources.Load<Texture2D>(activeRegion.skyResource);
                regionalSky=NacarRegionalSky.Create(sky);
                if(regionalSky!=null) regionalSkies[activeRegion.key]=regionalSky;
            }
        }
        RenderSettings.skybox=regionalSky;
        NacarRegionalSky.Apply(gameCamera,regionalSky);
        if (hubWorld != null) hubWorld.SetActive(!battle && harborVisible);
        if (arenaWorld != null) arenaWorld.SetActive(battle);
        if (summonAltarRoot != null) summonAltarRoot.SetActive(page==Page.Summon);
        if(arenaWorld!=null)
        {
            bool summonSet=page==Page.Summon;
            foreach(Transform piece in arenaWorld.transform)
                if(IsSummonSetDressing(piece.name)) piece.gameObject.SetActive(!summonSet);
            if(sharedArenaFallback!=null)
                foreach(Transform piece in sharedArenaFallback.transform)
                    if(IsSummonSetDressing(piece.name)) piece.gameObject.SetActive(!summonSet);
        }
        if (hubBackdrop != null) hubBackdrop.SetActive(!battle && harborVisible);
        RefreshBattleBackdrop();
        RefreshRegionalArenaDressing(battle);
        if (arenaBackdrop != null) arenaBackdrop.SetActive(false);
        foreach (var actor in actors) if (actor.root != null)
            actor.root.gameObject.SetActive(battle && page!=Page.Summon && actor.fallStarted<0f &&
                (actor.enemy || !heroHp.ContainsKey(actor.id) || heroHp[actor.id]>0));
        if (gameCamera != null)
        {
            if (battle)
            {
                gameCamera.backgroundColor=new Color(.10f,.14f,.16f);
                if(page==Page.Summon)
                {
                    gameCamera.orthographic=false;
                    gameCamera.fieldOfView=40f;
                    gameCamera.transform.position=new Vector3(6f,7.5f,-10f);
                    gameCamera.transform.LookAt(new Vector3(0f,-.55f,1.15f));
                }
                else
                {
                    float pathOffset=CampaignPathOffset();
                    float lateral=CampaignLateralOffset();
                    NacarBattleCamera.Apply(gameCamera,lateral,pathOffset,orthographicCameraPreview);
                }
            }
            else
            {
                gameCamera.orthographic = orthographicCameraPreview;
                gameCamera.fieldOfView = 40f;
                gameCamera.orthographicSize = 7.7f;
                gameCamera.transform.position = new Vector3(6.0f,12f,-15f);
                gameCamera.transform.LookAt(new Vector3(0,.2f,1.6f));
                gameCamera.backgroundColor=harborVisible?new Color(.34f,.54f,.61f):new Color(.07f,.16f,.19f);
            }
        }
        PositionBackdrop(hubBackdrop);
        PositionBackdrop(arenaBackdrop);
    }

    private bool IsSummonSetDressing(string name)
    {
        return name.StartsWith("Carved boundary pillar") || name.StartsWith("Pillar lower brass ring") ||
            name.StartsWith("Pillar cap") || name.StartsWith("Sea-glass boundary lamp") ||
            name.StartsWith("Sail banner mast") || name.StartsWith("Tide banner") ||
            name.StartsWith("Broken nacre arcade") || name.StartsWith("Arcade foot") ||
            name.StartsWith("Arcade brass foot") || name.StartsWith("Arcade sea-glass keystone") ||
            name.StartsWith("Terrace baluster") || name.StartsWith("Baluster shell finial") ||
            name.StartsWith("Gilded terrace rail") || name.StartsWith("Lantern mast footing") ||
            name.StartsWith("Lantern nacre core") || name.StartsWith("Aquamarine floor seam") ||
            name.StartsWith("Distant cloud bank");
    }

    private void RefreshBattleBackdrop()
    {
        if(arenaBackdrop==null) return;
        Texture2D desired=Resources.Load<Texture2D>(BattleBackdropPath());
        if(desired==null || desired==loadedBattleBackdrop) return;
        loadedBattleBackdrop=desired;
        arenaBackdrop.GetComponent<Renderer>().material.mainTexture=desired;
        arenaBackdrop.name="Battle sky - "+BattleRegionName();
    }

    private GameObject Primitive(PrimitiveType type, string label, Transform parent, Vector3 pos, Vector3 scale, Color color, float gloss)
    {
        var go = GameObject.CreatePrimitive(type);
        go.name = label;
        go.transform.SetParent(parent, false);
        go.transform.localPosition = pos;
        go.transform.localScale = scale;
        var shared = Resources.Load<Material>("NacarStandard");
        if (shared == null) throw new InvalidOperationException("Material Resources/NacarStandard ausente. Use Nácar > Preparar cena jogável.");
        var mat = new Material(shared);
        mat.color = color;
        mat.SetFloat("_Glossiness", gloss);
        go.GetComponent<Renderer>().material = mat;
        return go;
    }

    private GameObject RevolvedMeshPart(string label,Transform parent,Vector3 position,Vector3[] profile,int sides,Color color,float gloss)
    {
        var go=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer));
        go.transform.SetParent(parent,false); go.transform.localPosition=position;
        var vertices=new Vector3[profile.Length*sides];
        for(int r=0;r<profile.Length;r++)
        for(int s=0;s<sides;s++)
        {
            float a=(s+.5f)*Mathf.PI*2f/sides;
            vertices[r*sides+s]=new Vector3(Mathf.Cos(a)*profile[r].y,profile[r].x,Mathf.Sin(a)*profile[r].z);
        }
        var triangles=new List<int>();
        for(int r=0;r<profile.Length-1;r++)
        for(int s=0;s<sides;s++)
        {
            int a=r*sides+s,b=r*sides+(s+1)%sides,c=(r+1)*sides+s,d=(r+1)*sides+(s+1)%sides;
            triangles.Add(a);triangles.Add(c);triangles.Add(b);
            triangles.Add(b);triangles.Add(c);triangles.Add(d);
        }
        var bottom=vertices.Length; var top=bottom+1;
        var allVertices=new Vector3[vertices.Length+2]; Array.Copy(vertices,allVertices,vertices.Length);
        allVertices[bottom]=new Vector3(0,profile[0].x,0); allVertices[top]=new Vector3(0,profile[profile.Length-1].x,0);
        for(int s=0;s<sides;s++)
        {
            int next=(s+1)%sides;
            triangles.Add(bottom);triangles.Add(next);triangles.Add(s);
            int ring=(profile.Length-1)*sides;
            triangles.Add(top);triangles.Add(ring+s);triangles.Add(ring+next);
        }
        var mesh=new Mesh(); mesh.name=label+" Mesh"; mesh.vertices=allVertices; mesh.triangles=triangles.ToArray(); mesh.RecalculateNormals(); mesh.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(Resources.Load<Material>("NacarStandard")); material.color=color; material.SetFloat("_Glossiness",gloss);
        go.GetComponent<MeshRenderer>().material=material;
        return go;
    }

    private GameObject SailCapeMesh(string label,Transform parent,Color color)
    {
        var go=new GameObject(label,typeof(MeshFilter),typeof(MeshRenderer)); go.transform.SetParent(parent,false);
        go.transform.localPosition=new Vector3(0,0,-.30f);
        Vector3[] v={new Vector3(-.30f,1.92f,0),new Vector3(.30f,1.92f,0),new Vector3(-.56f,.24f,-.09f),new Vector3(0,.08f,-.12f),new Vector3(.56f,.24f,-.09f)};
        int[] triangles={0,1,2,1,3,2,1,4,3,0,2,3};
        var mesh=new Mesh(); mesh.name=label+" Mesh"; mesh.vertices=v; mesh.triangles=triangles; mesh.RecalculateNormals(); mesh.RecalculateBounds();
        go.GetComponent<MeshFilter>().sharedMesh=mesh;
        var material=new Material(Resources.Load<Material>("NacarStandard")); material.color=color; material.SetFloat("_Glossiness",.24f); material.EnableKeyword("_EMISSION"); material.SetColor("_EmissionColor",color*.06f);
        go.GetComponent<MeshRenderer>().material=material;
        return go;
    }

    private void AddWorldGlow(Renderer renderer, Color color)
    {
        if (renderer == null) return;
        var m = Application.isPlaying ? renderer.material : renderer.sharedMaterial;
        m.EnableKeyword("_EMISSION");
        m.SetColor("_EmissionColor", color * .7f);
    }

    private void CreateInterface()
    {
        var canvasObj = new GameObject("Nacar Interface", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
        canvas = canvasObj.GetComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.sortingOrder = 5;
        var scaler = canvasObj.GetComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        // Keep the UI's authored point sizes readable in the 1280x720
        // development window while CanvasScaler continues adapting to mobile.
        scaler.referenceResolution = new Vector2(1280,720);
        scaler.matchWidthOrHeight = .48f;
        uiSafeRoot=new GameObject("Área segura da interface",typeof(RectTransform)).GetComponent<RectTransform>();
        uiSafeRoot.SetParent(canvas.transform,false);
        RefreshSafeArea();
        var eventSystem = FindObjectOfType<EventSystem>();
        if (eventSystem == null)
        {
            var es = new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }
        var root = new GameObject("Screen Content", typeof(RectTransform));
        root.transform.SetParent(uiSafeRoot, false);
        content = root.GetComponent<RectTransform>();
        Stretch(content, 0, 0, 0, 0);
        BuildHeader(uiSafeRoot);
        BuildFooter(uiSafeRoot);
        hintText = MakeText(uiSafeRoot, "Notice", 18, muted, TextAnchor.MiddleCenter, FontStyle.Normal);
        Position(hintText.rectTransform, new Vector2(.25f,.145f), new Vector2(.75f,.19f), new Vector2(.5f,.5f), Vector2.zero, Vector2.zero);
        battleTopLayer = new GameObject("Battle top overlay", typeof(RectTransform)).GetComponent<RectTransform>();
        battleTopLayer.SetParent(uiSafeRoot, false);
        Stretch(battleTopLayer, 0, 0, 0, 0);
    }

    public static Rect SafeAreaAnchors(Rect safe,int width,int height)
    {
        if(width<=0 || height<=0) return new Rect(0,0,1,1);
        float x=Mathf.Clamp01(safe.xMin/width), y=Mathf.Clamp01(safe.yMin/height);
        float right=Mathf.Clamp(safe.xMax/width,x,1f), top=Mathf.Clamp(safe.yMax/height,y,1f);
        return new Rect(x,y,right-x,top-y);
    }

    private void RefreshSafeArea()
    {
        if(uiSafeRoot==null || Screen.width<=0 || Screen.height<=0) return;
        Rect safe=Screen.safeArea;
        var size=new Vector2Int(Screen.width,Screen.height);
        if(safe==lastSafeArea && size==lastScreenSize) return;
        lastSafeArea=safe; lastScreenSize=size;
        Rect anchors=SafeAreaAnchors(safe,size.x,size.y);
        uiSafeRoot.anchorMin=anchors.min; uiSafeRoot.anchorMax=anchors.max;
        uiSafeRoot.offsetMin=Vector2.zero; uiSafeRoot.offsetMax=Vector2.zero;
    }

    private Font DefaultFont(int size,FontStyle style)
    {
        if(size>=26)
        {
            if(displayFont==null) displayFont=Resources.Load<Font>("Fonts/Marcellus-Regular");
            if(displayFont!=null) return displayFont;
        }
        if(style==FontStyle.Bold)
        {
            if(bodyBoldFont==null) bodyBoldFont=Resources.Load<Font>("Fonts/Lato-Bold");
            if(bodyBoldFont!=null) return bodyBoldFont;
        }
        if(bodyFont==null) bodyFont=Resources.Load<Font>("Fonts/Lato-Regular");
        if(bodyFont!=null) return bodyFont;
        return Resources.GetBuiltinResource<Font>("Arial.ttf");
    }

    private void BuildHeader(Transform parent)
    {
        var bar = MakePanel(parent, "Top navigation", new Color(.025f,.075f,.085f,.94f));
        headerBar=bar.gameObject;
        Position(bar.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,-86),new Vector2(0,0));
        var insigniaTexture=Resources.Load<Texture2D>("UI/nacar-insignia");
        if(insigniaTexture!=null)
        {
            var iconObject=new GameObject("Insígnia da Corrente",typeof(RectTransform),typeof(RawImage));
            iconObject.transform.SetParent(bar.transform,false);
            var icon=iconObject.GetComponent<RawImage>();
            icon.texture=insigniaTexture; icon.raycastTarget=false;
            Position(icon.rectTransform,new Vector2(0,.5f),new Vector2(0,.5f),
                new Vector2(0,.5f),new Vector2(16,-30),new Vector2(76,30));
        }
        var title = MakeText(bar.transform,"Title",27,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        title.text = "NÁCAR";
        Position(title.rectTransform,new Vector2(0,.40f),new Vector2(0,.94f),new Vector2(0,.5f),new Vector2(82,0),new Vector2(240,0));
        var sub = MakeText(bar.transform,"Subtitle",10,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        sub.text = "ECOS DA CORRENTE";
        Position(sub.rectTransform,new Vector2(0,.10f),new Vector2(0,.39f),new Vector2(0,.5f),new Vector2(84,0),new Vector2(260,0));

        resourceIcons.Clear(); currencyLabels.Clear();
        string[] currencies={"shell","pearl","energy"};
        float[] positions={.56f,.71f,.85f};
        for(int i=0;i<currencies.Length;i++)
        {
            var obj=new GameObject("Currency "+currencies[i],typeof(RectTransform),typeof(RawImage));
            obj.transform.SetParent(bar.transform,false);
            var icon=obj.GetComponent<RawImage>();
            icon.texture=Resources.Load<Texture2D>("UI/nacar-currency-"+currencies[i]);
            icon.raycastTarget=false;
            Position(icon.rectTransform,new Vector2(positions[i],.5f),new Vector2(positions[i],.5f),
                new Vector2(0,.5f),new Vector2(0,-16),new Vector2(32,16));
            resourceIcons.Add(icon);
            var value=MakeText(bar.transform,"Currency value",16,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
            Position(value.rectTransform,new Vector2(positions[i],0),new Vector2(i==2?.99f:positions[i+1],1),
                new Vector2(0,.5f),new Vector2(35,0),Vector2.zero);
            currencyLabels.Add(value);
        }

        var settings=MakeButton(bar.transform,"SOM",new Color(.06f,.16f,.18f,.97f),gold,12,OpenAudioSettings);
        Position(settings.GetComponent<RectTransform>(),new Vector2(.46f,.18f),new Vector2(.535f,.82f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);

        var line = MakePanel(bar.transform,"Gold hairline",new Color(.77f,.61f,.34f,.75f));
        Position(line.rectTransform,new Vector2(0,0),new Vector2(1,0),new Vector2(.5f,0),new Vector2(0,0),new Vector2(0,2));
    }

    private void BuildFooter(Transform parent)
    {
        footerButtons.Clear();
        footerMarkers.Clear();
        var bar = MakePanel(parent,"Menu dock",new Color(.025f,.075f,.085f,.96f));
        footerBar=bar.gameObject;
        Position(bar.rectTransform,new Vector2(0,0),new Vector2(1,0),new Vector2(.5f,0),new Vector2(0,0),new Vector2(0,92));
        string[] names = { "BASTIÃO", "TRIPULAÇÃO", "CONVOCAR", "ARSENAL", "EXPEDIÇÃO", "CÓDICE" };
        // Open the Atlas first so the dock does not consume energy directly.
        // Starting a fight stays on the selected route's explicit action.
        Page[] pages = { Page.Bastion, Page.Crew, Page.Summon, Page.Armory, Page.Campaign, Page.Codex };
        for(int i=0;i<names.Length;i++)
        {
            int index=i;
            float left = .12f + index*.145f;
            var b=MakeButton(bar.transform,names[i],new Color(.06f,.16f,.18f,.97f),gold,16,()=>ChangePage(pages[index]));
            Position(b.GetComponent<RectTransform>(),new Vector2(left,0),new Vector2(left+.12f,1),new Vector2(.5f,.5f),new Vector2(0,12),new Vector2(-8,-10));
            string[] iconNames={"bastion","crew","summon","armory","expedition","codex"};
            var iconTexture=Resources.Load<Texture2D>("UI/Navigation/"+iconNames[index]);
            if(iconTexture!=null)
            {
                var label=b.GetComponentInChildren<Text>();
                Position(label.rectTransform,new Vector2(.28f,0),new Vector2(.98f,1),new Vector2(.5f,.5f),new Vector2(0,3),new Vector2(0,-3));
                label.fontSize=14; label.resizeTextForBestFit=true; label.resizeTextMinSize=10; label.resizeTextMaxSize=14;
                var iconObject=new GameObject("Navigation icon",typeof(RectTransform),typeof(RawImage));
                iconObject.transform.SetParent(b.transform,false);
                var icon=iconObject.GetComponent<RawImage>(); icon.texture=iconTexture; icon.raycastTarget=false;
                Position(icon.rectTransform,new Vector2(.15f,.5f),new Vector2(.15f,.5f),new Vector2(.5f,.5f),new Vector2(-15,-15),new Vector2(15,15));
            }
            footerButtons.Add(b);
            var marker=MakePanel(bar.transform,"Active route marker - "+names[i],new Color(.91f,.72f,.40f,.96f));
            Position(marker.rectTransform,new Vector2(left,1),new Vector2(left+.12f,1),new Vector2(.5f,1),new Vector2(8,-3),new Vector2(-8,0));
            footerMarkers.Add(marker);
        }
        UpdateFooterSelection();
    }

    private void UpdateFooterSelection()
    {
        if(footerButtons.Count==0 || footerMarkers.Count!=footerButtons.Count) return;
        Page activePage=page==Page.Settings?pageBeforeSettings:page;
        Page[] pages={Page.Bastion,Page.Crew,Page.Summon,Page.Armory,Page.Campaign,Page.Codex};
        for(int i=0;i<footerButtons.Count;i++)
        {
            bool active=activePage==pages[i] ||
                (pages[i]==Page.Campaign && (activePage==Page.Expedition || activePage==Page.Journey));
            Color fill=active?new Color(.16f,.29f,.27f,.99f):new Color(.045f,.10f,.11f,.96f);
            Button button=footerButtons[i];
            Image image=button.GetComponent<Image>();
            // Button's ColorBlock is multiplied by its target Graphic color.
            // Keep the Image white so the tab tint isn't darkened twice.
            if(image!=null) image.color=Color.white;
            Text label=button.GetComponentInChildren<Text>();
            if(label!=null) label.color=active?new Color(.98f,.86f,.60f):new Color(.80f,.68f,.47f);
            ColorBlock colors=button.colors;
            colors.normalColor=fill;
            colors.highlightedColor=Color.Lerp(fill,Color.white,.14f);
            colors.pressedColor=Color.Lerp(fill,Color.black,.16f);
            colors.selectedColor=colors.highlightedColor;
            button.colors=colors;
            footerMarkers[i].gameObject.SetActive(active);
        }
    }

    private void ChangePage(Page next)
    {
        if(next!=Page.Journey) loginCalendarOpen=false;
        if(next==Page.Crew) journeyGuideStep=NacarJourneyGuide.AfterCollection(journeyGuideStep);
        if(next==Page.Campaign) journeyGuideStep=NacarJourneyGuide.AfterAtlas(journeyGuideStep);
        if(!battleStarted && (next==Page.Crew || next==Page.Campaign)) SaveGame();
        targetPickerOpen=false;
        battleOptionsOpen=false;
        supportPickerOpen=false; supportTarget=-1;
        if(next!=Page.Expedition && next!=Page.Settings) huntActive=false;
        if(next!=Page.Expedition && next!=Page.Settings) combatHistoryOpen=false;
        if(next!=Page.Expedition && next!=Page.Settings) defeatPending=false;
        if(next!=Page.Summon){pendingSummonAction=-1;summonOddsOpen=false;}
        if(battleStarted && next!=Page.Expedition && next!=Page.Settings)
        {
            ClearBattleCheckpoint(); SaveGame();
            EndBattleSession();
        }
        if(next!=Page.Crew) { pendingSkillUpgrade=-1; pendingPromotion=-1; pendingAscension=-1; }
        if(next!=Page.Crew) formationPresetsOpen=false;
        if(next!=Page.Crew) comparisonCandidate=-1;
        if(next!=Page.Crew) pendingTraining=-1;
        if(next!=Page.Armory) pendingRelic=-1;
        if(next!=Page.Armory) pendingRelicUpgrade=-1;
        if(next!=Page.Armory) { pendingRelicSalvage=-1; bulkSalvageOpen=false; bestSetOpen=false; }
        if(next!=Page.Codex) { codexSelected=-1; pendingRecruit=-1; }
        if(next==Page.Campaign) { previewDifficulty=campaignDifficulty; previewRoute=stage; }
        if(next!=Page.Campaign) { sweepConfirmation=false; campaignStoryOpen=false; }
        if(next!=Page.Shop) pendingShopOffer=-1;
        Time.timeScale=NacarBattleSpeed.TimeScale(next==Page.Settings,next==Page.Expedition,battleSpeed);
        if(next!=Page.Expedition && next!=Page.Settings && victoryPending)
        {
            victoryPending=false;
            if(victoryRoot!=null){Destroy(victoryRoot);victoryRoot=null;}
            battleStarted=false;
        }
        page=next;
        UpdateFooterSelection();
        notice="";
        if(page==Page.Expedition && !battleStarted && !defeatPending) StartBattle();
        if(page==Page.Bastion) battleStarted=false;
        SetWorldMode(page==Page.Expedition || page==Page.Summon,page==Page.Bastion);
        RenderPage();
        if(page==Page.Expedition) QueueAutoBattleAction();
    }

    private void EndBattleSession()
    {
        bossLetterbox=0f;
        ClearBattleCheckpoint();
        battleSession++;
        playerResolving=false;
        battleStarted=false;
        enemyPhase=false;
        autoBattle=false;
        if(autoBattleRoutine!=null) { StopCoroutine(autoBattleRoutine); autoBattleRoutine=null; }
        if(cameraShakeRoutine!=null)
        {
            StopCoroutine(cameraShakeRoutine); cameraShakeRoutine=null;
            cameraImpactOffset=Vector3.zero;
        }
        ClearBossChargeVisual();
        bossAttackCharged=false; bossChargeActorsNeeded.Clear();
    }

    private bool IsBattleSession(int session) { return battleStarted && session==battleSession; }

    private void OpenAudioSettings()
    {
        pageBeforeSettings=page==Page.Settings?Page.Bastion:page;
        if(cameraShakeRoutine!=null)
        {
            StopCoroutine(cameraShakeRoutine); cameraShakeRoutine=null;
            cameraImpactOffset=Vector3.zero;
        }
        ChangePage(Page.Settings);
    }

    private bool battleStarted;
    private bool victoryPending;
    private bool defeatPending;
    private int defeatRound,defeatWave;
    private GameObject defeatRoot;
    private GameObject victoryRoot;
    private int victoryStage;
    private int victoryStars;
    private int victoryStarPearls;
    private int victoryFragments, victoryFragmentTarget=-1;
    private int victoryRounds;
    private readonly Dictionary<int,int> victoryExperience=new Dictionary<int,int>();

    private void RenderPage()
    {
        bool crewStudio=page==Page.Crew && showcaseHero==selectedHero;
        bool codexStudio=page==Page.Codex && codexSelected>=0 && showcaseHero==codexSelected;
        if(!crewStudio && !codexStudio) ReleaseShowcase();
        if(defeatRoot!=null) { Destroy(defeatRoot); defeatRoot=null; }
        if(recruitDialog!=null) { Destroy(recruitDialog);recruitDialog=null; }
        if(equipmentDialog!=null) { Destroy(equipmentDialog);equipmentDialog=null; }
        if(summonDialog!=null){Destroy(summonDialog);summonDialog=null;}
        RefreshMusicForPage();
        bool combatHud=page==Page.Expedition && battleStarted && !victoryPending && !defeatPending;
        if(headerBar!=null) headerBar.SetActive(!combatHud);
        if(footerBar!=null) footerBar.SetActive(!combatHud);
        foreach(Transform child in content) Destroy(child.gameObject);
        if(battleTopLayer!=null)
            foreach(Transform child in battleTopLayer) Destroy(child.gameObject);
        UpdateResources();
        // Keep a visual environment behind every collection/menu page. The
        // summon screen hides the 3D bastion, so it needs this authored sky too.
        if(page==Page.Crew || page==Page.Summon || page==Page.Armory || page==Page.Codex || page==Page.Journey || page==Page.Settings || page==Page.Shop || page==Page.Campaign || page==Page.Hunt) RenderMenuBackdrop();
        switch(page)
        {
            case Page.Bastion: RenderBastion(); break;
            case Page.Crew: RenderCrew(); break;
            case Page.Summon: RenderSummon(); break;
            case Page.Armory: RenderArmory(); break;
            case Page.Expedition: RenderBattle(); break;
            case Page.Campaign: RenderCampaign(); break;
            case Page.Hunt: RenderHunts(); break;
            case Page.Shop: RenderShop(); break;
            case Page.Codex: RenderCodex(); break;
            case Page.Journey: RenderJourney(); break;
            case Page.Settings: RenderAudioSettings(); break;
        }
        if(!string.IsNullOrEmpty(notice))
        {
            hintText.text=notice;
            hintText.gameObject.SetActive(true);
        }
        else hintText.gameObject.SetActive(false);
        if(revealRelicId>=0) RenderRelicReveal();
        else if(revealHeroId>=0)
        {
            if(revealBatchIds.Count>1) RenderCrewBatchReveal();
            else RenderCrewReveal();
        }
        if(page==Page.Summon && revealRelicId<0 && revealHeroId<0)
        {
            if(summonOddsOpen) RenderSummonOdds();
            else if(pendingSummonAction>=0) RenderSummonConfirmation();
        }
        RenderJourneyGuide();
        if(page==Page.Journey && loginCalendarOpen) RenderLoginCalendar();
        bool showResources=!(page==Page.Expedition && battleStarted && !victoryPending && !defeatPending);
        foreach(var value in currencyLabels) if(value!=null) value.gameObject.SetActive(showResources);
        foreach(var icon in resourceIcons) if(icon!=null) icon.gameObject.SetActive(showResources);
    }

    private void RenderJourneyGuide()
    {
        if(armoryPreviewMode || journeyGuideStep>=NacarJourneyGuide.Complete ||
           (page!=Page.Bastion && page!=Page.Crew && page!=Page.Armory)) return;
        var panel=MakePanel(content,"Orientação da jornada",new Color(.045f,.13f,.15f,.97f));
        Position(panel.rectTransform,new Vector2(.30f,.89f),new Vector2(.88f,.975f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var label=MakeText(panel.transform,"Instrução",14,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        label.text="JORNADA  "+(journeyGuideStep+1)+" / 4     "+NacarJourneyGuide.Hint(journeyGuideStep);
        label.resizeTextForBestFit=true; label.resizeTextMinSize=10; label.resizeTextMaxSize=14;
        Stretch(label.rectTransform,12,2,46,2);
        var skip=MakeButton(panel.transform,"×",new Color(.12f,.23f,.24f),gold,16,()=>
        { journeyGuideStep=NacarJourneyGuide.Complete; SaveGame(); RenderPage(); });
        Position(skip.GetComponent<RectTransform>(),new Vector2(1,0),new Vector2(1,1),new Vector2(1,.5f),new Vector2(-38,3),new Vector2(-3,-3));
    }

    private void RenderMenuBackdrop()
    {
        var texture=Resources.Load<Texture2D>("Environments/terraces-vigil-v01");
        // Convocation uses the live 3D arena behind its translucent shade so
        // the Meridian altar remains visible. Other menu pages keep the
        // illustrated terrace as a full-screen UI background.
        if(texture!=null && page!=Page.Summon)
        {
            var imageObject=new GameObject("Original sky-terrace menu backdrop",typeof(RectTransform),typeof(RawImage));
            imageObject.transform.SetParent(content,false);
            var image=imageObject.GetComponent<RawImage>(); image.texture=texture; image.color=Color.white; image.raycastTarget=false;
            Stretch(image.rectTransform,0,0,0,0);
        }
        var shade=MakePanel(content,"Menu backdrop shade",new Color(.025f,.075f,.085f,page==Page.Summon?.28f:.54f));
        Stretch(shade.rectTransform,0,0,0,0);
    }

    private void UpdateResources()
    {
        RefreshEnergy();
        if(currencyLabels.Count==3) { currencyLabels[0].text=shells.ToString("N0"); currencyLabels[1].text=pearls.ToString("N0"); currencyLabels[2].text=energy+" / "+MaxEnergy+(energy>MaxEnergy?" +":""); }
    }

    private void RenderBastion()
    {
        // Keep the harbor view open; only secondary destinations sit over the scene.
        var heading=MakePanel(content,"Harbor heading",new Color(.025f,.09f,.11f,.88f));
        Position(heading.rectTransform,new Vector2(.035f,.76f),new Vector2(.33f,.88f),new Vector2(0,1),Vector2.zero,Vector2.zero);
        var eyebrow=MakeText(heading.transform,"Harbor chapter",11,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        eyebrow.text="ARQUIPÉLAGO DA NÁCAR  /  CAPÍTULO I";
        Position(eyebrow.rectTransform,new Vector2(.05f,.60f),new Vector2(.96f,.94f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(heading.transform,"Harbor title",27,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        title.text="Bastião das Correntes";
        Position(title.rectTransform,new Vector2(.05f,.08f),new Vector2(.96f,.60f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);

        string[] names={"Caçadas","Loja","Jornada"};
        Page[] destinations={Page.Hunt,Page.Shop,Page.Journey};
        int[] buildingIndices={3,4,5};
        // Core destinations already live in the persistent bottom dock.
        // Keep only the additional destinations attached to their buildings.
        var occupied=new List<Rect>();
        occupied.Add(new Rect(.025f,.74f,.32f,.15f));
        for(int i=0;i<names.Length;i++)
        {
            int index=i;
            int building=buildingIndices[i];
            float x=-7.2f+building*2.4f;
            float z=building%2==0?5.3f:4.2f;
            Vector3 screen=gameCamera.WorldToViewportPoint(new Vector3(x,1.75f+(building%3)*.58f,z));
            Rect label=HarborLabelRect(new Vector2(screen.x,screen.y),occupied);
            occupied.Add(label);
            var button=MakeButton(content,names[i].ToUpper(),new Color(.045f,.16f,.18f,.96f),gold,13,()=>ChangePage(destinations[index]));
            Position(button.GetComponent<RectTransform>(),label.min,label.max,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var mission=MakeCollectionPanel(content,"Harbor expedition");
        Position(mission.rectTransform,new Vector2(.035f,.145f),new Vector2(.42f,.32f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var caption=MakeText(mission.transform,"Expedition heading",18,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        caption.text="Expedição "+stage.ToString("00")+"  ·  "+BattleRegionName();
        caption.resizeTextForBestFit=true; caption.resizeTextMinSize=13; caption.resizeTextMaxSize=18;
        Position(caption.rectTransform,new Vector2(.06f,.62f),new Vector2(.94f,.91f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var sub=MakeText(mission.transform,"Expedition cost",12,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        sub.text="3 ondas  ·  "+ExpeditionEnergyCost+" energia";
        Position(sub.rectTransform,new Vector2(.06f,.42f),new Vector2(.94f,.62f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var enter=MakeButton(mission.transform,checkpoint!=null?"RETOMAR EXPEDIÇÃO  ›":"INICIAR EXPEDIÇÃO  ›",
            new Color(.56f,.34f,.17f),Color.white,15,()=>
        {
            if(checkpoint!=null) huntActive=checkpoint.hunt;
            ChangePage(Page.Expedition);
        });
        Position(enter.GetComponent<RectTransform>(),new Vector2(.06f,.07f),new Vector2(.94f,.39f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    // Keep labels within the playable UI and separate overlapping projections.
    public static Rect HarborLabelRect(Vector2 point,IList<Rect> occupied)
    {
        const float width=.105f,height=.048f;
        float x=Mathf.Clamp(point.x-width*.5f,.035f,.965f-width);
        float y=Mathf.Clamp(point.y-.105f,.34f,.73f-height);
        Rect candidate=new Rect(x,y,width,height);
        for(int step=0;step<32;step++)
        {
            bool collision=false;
            foreach(Rect other in occupied) if(candidate.Overlaps(other)) { collision=true; break; }
            if(!collision) return candidate;
            int ring=step/4+1;
            float dx=(step%4==0?1:step%4==1?-1:0)*(width+.008f)*ring;
            float dy=(step%4==2?1:step%4==3?-1:0)*(height+.008f)*ring;
            candidate.x=Mathf.Clamp(x+dx,.035f,.965f-width);
            candidate.y=Mathf.Clamp(y+dy,.34f,.73f-height);
        }
        return candidate;
    }

    private void RenderAudioSettings()
    {
        var eyebrow=MakeText(content,"Settings eyebrow",12,gold,TextAnchor.MiddleLeft,FontStyle.Bold); eyebrow.text="BASTIÃO   /   PREFERÊNCIAS";
        Position(eyebrow.rectTransform,new Vector2(.045f,.88f),new Vector2(.68f,.94f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(content,"Settings title",34,ink,TextAnchor.MiddleLeft,FontStyle.Bold); title.text="Preferências";
        Position(title.rectTransform,new Vector2(.045f,.78f),new Vector2(.68f,.88f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var intro=MakeText(content,"Settings introduction",15,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        intro.text="Ajuste o áudio e a imagem. A batalha fica pausada enquanto este painel estiver aberto.";
        Position(intro.rectTransform,new Vector2(.045f,.71f),new Vector2(.78f,.78f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        RenderVolumeCard(content,new Vector2(.045f,.26f),new Vector2(.34f,.65f),"MÚSICA E AMBIÊNCIA","Trilha contínua e temas de vitória.",musicMix,new Color(.50f,.79f,.73f),SetMusicMix);
        RenderVolumeCard(content,new Vector2(.355f,.26f),new Vector2(.65f,.65f),"EFEITOS SONOROS","Interface, golpes e impactos.",sfxMix,new Color(.88f,.68f,.39f),SetSfxMix);
        RenderVolumeCard(content,new Vector2(.665f,.26f),new Vector2(.96f,.65f),"TÉCNICAS","Sons das habilidades especiais.",skillMix,new Color(.67f,.64f,.94f),SetSkillMix);
        var sample=MakeButton(content,"OUVIR TÉCNICA",new Color(.22f,.21f,.34f),ink,13,()=>PlaySfx(SkillAudioKey("resonance-strike")));
        Position(sample.GetComponent<RectTransform>(),new Vector2(.70f,.17f),new Vector2(.93f,.24f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var image=MakeButton(content,battleColorEnabled?"COR DE COMBATE  ·  ATIVA":"COR DE COMBATE  ·  DESLIGADA",
            new Color(.055f,.17f,.18f,.96f),gold,13,ToggleBattleColor);
        Position(image.GetComponent<RectTransform>(),new Vector2(.045f,.15f),new Vector2(.34f,.23f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var budget=MakeButton(content,batteryRendering?"ECONOMIA DE EFEITOS  ·  ATIVA":"ECONOMIA DE EFEITOS  ·  DESLIGADA",
            new Color(.055f,.17f,.18f,.96f),gold,13,ToggleRenderBudget);
        Position(budget.GetComponent<RectTransform>(),new Vector2(.37f,.15f),new Vector2(.65f,.23f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        budget.gameObject.SetActive(Application.isMobilePlatform);
        var motion=MakeButton(content,reducedCameraMotion?"MOVIMENTO DE CÂMERA  ·  REDUZIDO":"MOVIMENTO DE CÂMERA  ·  NORMAL",
            new Color(.055f,.17f,.18f,.96f),gold,13,ToggleCameraMotion);
        Position(motion.GetComponent<RectTransform>(),new Vector2(.045f,.065f),new Vector2(.34f,.14f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        if(CanChangeDesktopDisplay())
        {
            bool fullscreen=PlayerPrefs.GetInt("nacar_fullscreen",Screen.fullScreen?1:0)!=0;
            var display=MakeButton(content,fullscreen?"TELA CHEIA  ·  ATIVA":"MODO JANELA  ·  ATIVO",
                new Color(.055f,.17f,.18f,.96f),gold,13,ToggleDesktopDisplay);
            Position(display.GetComponent<RectTransform>(),new Vector2(.70f,.07f),new Vector2(.96f,.14f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var back=MakeButton(content,"VOLTAR",new Color(.055f,.15f,.16f,.96f),gold,14,()=>ChangePage(pageBeforeSettings));
        Position(back.GetComponent<RectTransform>(),new Vector2(.39f,.045f),new Vector2(.61f,.12f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private static bool CanChangeDesktopDisplay()
    {
        return NacarNavigationRules.CanChangeDisplay(Application.platform==RuntimePlatform.WindowsPlayer,Application.isEditor);
    }

    private static void ApplyDesktopDisplay(bool fullscreen)
    {
        if(!CanChangeDesktopDisplay()) return;
        Screen.SetResolution(fullscreen?Display.main.systemWidth:1280,fullscreen?Display.main.systemHeight:720,
            fullscreen?FullScreenMode.FullScreenWindow:FullScreenMode.Windowed);
    }

    private void ToggleDesktopDisplay()
    {
        bool fullscreen=PlayerPrefs.GetInt("nacar_fullscreen",Screen.fullScreen?1:0)==0;
        ApplyDesktopDisplay(fullscreen);
        PlayerPrefs.SetInt("nacar_fullscreen",fullscreen?1:0);
        PlayerPrefs.Save();
        RenderPage();
    }

    private void ToggleRenderBudget()
    {
        batteryRendering=!batteryRendering;
        PlayerPrefs.SetInt("nacar_battery_rendering",batteryRendering?1:0);
        PlayerPrefs.Save();
        NacarRenderBudget.Apply(Application.isMobilePlatform,batteryRendering);
        RenderPage();
    }

    private void ToggleCameraMotion()
    {
        reducedCameraMotion=!reducedCameraMotion;
        if(reducedCameraMotion)
        {
            ClearBattleFocus();
            if(cameraShakeRoutine!=null) { StopCoroutine(cameraShakeRoutine); cameraShakeRoutine=null; }
            cameraImpactOffset=Vector3.zero;
            RemoveCameraImpact();
        }
        PlayerPrefs.SetInt("nacar_reduced_camera_motion",reducedCameraMotion?1:0);
        PlayerPrefs.Save();
        RenderPage();
    }

    private void ToggleBattleColor()
    {
        battleColorEnabled=!battleColorEnabled;
        PlayerPrefs.SetInt("nacar_battle_color",battleColorEnabled?1:0);
        PlayerPrefs.Save();
        var grade=gameCamera==null?null:gameCamera.GetComponent<NacarBattleGrade>();
        var region=CurrentBattleRegion();
        if(grade!=null) grade.Configure(battleColorEnabled && pageBeforeSettings==Page.Expedition,region==null?null:region.key);
        RenderPage();
    }

    private void RenderVolumeCard(Transform parent,Vector2 min,Vector2 max,string heading,string description,float initial,Color accent,Action<float> changed)
    {
        var card=MakePanel(parent,"Audio setting card",new Color(.035f,.12f,.14f,.95f));
        Position(card.rectTransform,min,max,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Audio setting title",17,accent,TextAnchor.MiddleLeft,FontStyle.Bold); title.text=heading;
        Position(title.rectTransform,new Vector2(.08f,.77f),new Vector2(.92f,.94f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var detail=MakeText(card.transform,"Audio setting detail",14,ink,TextAnchor.UpperLeft,FontStyle.Normal); detail.text=description;
        Position(detail.rectTransform,new Vector2(.08f,.55f),new Vector2(.92f,.75f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var amount=MakeText(card.transform,"Audio setting amount",14,muted,TextAnchor.MiddleRight,FontStyle.Bold);
        amount.text=Mathf.RoundToInt(initial*100f)+"%";
        Position(amount.rectTransform,new Vector2(.68f,.38f),new Vector2(.92f,.52f),new Vector2(1,.5f),Vector2.zero,Vector2.zero);
        var track=MakePanel(card.transform,"Audio setting track",new Color(.02f,.065f,.075f,.98f));
        Position(track.rectTransform,new Vector2(.08f,.36f),new Vector2(.92f,.43f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var slider=track.gameObject.AddComponent<Slider>();
        slider.minValue=0f; slider.maxValue=1f; slider.wholeNumbers=false; slider.direction=Slider.Direction.LeftToRight; slider.navigation=new Navigation{mode=Navigation.Mode.None};
        var fill=MakePanel(track.transform,"Audio setting fill",accent);
        Position(fill.rectTransform,new Vector2(0,.18f),new Vector2(1,.82f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var handle=MakePanel(track.transform,"Audio setting handle",new Color(.95f,.91f,.78f,1f));
        Position(handle.rectTransform,new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(.5f,.5f),new Vector2(-10,-10),new Vector2(10,10));
        slider.fillRect=fill.rectTransform; slider.handleRect=handle.rectTransform; slider.targetGraphic=handle;
        slider.value=Mathf.Clamp01(initial);
        slider.onValueChanged.AddListener(value=>{amount.text=Mathf.RoundToInt(value*100f)+"%";changed(value);});
    }

    private void SetMusicMix(float value)
    {
        musicMix=Mathf.Clamp01(value);
        if(musicSource!=null) musicSource.volume=.17f*musicMix;
        if(ambienceSource!=null) ambienceSource.volume=.12f*musicMix;
        if(musicFade!=null && fadingMusicSource!=null) fadingMusicSource.volume=Mathf.Min(fadingMusicSource.volume,.17f*musicMix);
        if(ambienceFade!=null && fadingAmbienceSource!=null) fadingAmbienceSource.volume=Mathf.Min(fadingAmbienceSource.volume,.12f*musicMix);
        if(musicCueSource!=null) musicCueSource.volume=.36f*musicMix;
        PlayerPrefs.SetFloat("nacar_music_mix",musicMix); PlayerPrefs.Save();
    }

    private void SetSfxMix(float value)
    {
        sfxMix=Mathf.Clamp01(value);
        if(sfxSource!=null) sfxSource.volume=.48f*sfxMix;
        PlayerPrefs.SetFloat("nacar_sfx_mix",sfxMix); PlayerPrefs.Save();
    }

    private void SetSkillMix(float value)
    {
        skillMix=Mathf.Clamp01(value);
        if(skillSource!=null) skillSource.volume=.48f*skillMix;
        PlayerPrefs.SetFloat("nacar_skill_mix",skillMix); PlayerPrefs.Save();
    }

    private void RenderJourney()
    {
        if(dailyTaskDayStamp!=CurrentLocalDayStamp())
        {
            EnsureDailyTaskProgressIsCurrent();
            SaveGame();
        }
        var eyebrow=MakeText(content,"Journey eyebrow",12,gold,TextAnchor.MiddleLeft,FontStyle.Bold); eyebrow.text="BASTIÃO   /   ROTAS CURTAS";
        Position(eyebrow.rectTransform,new Vector2(.045f,.88f),new Vector2(.68f,.94f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(content,"Journey title",34,ink,TextAnchor.MiddleLeft,FontStyle.Bold); title.text="Jornada diária";
        Position(title.rectTransform,new Vector2(.045f,.78f),new Vector2(.68f,.88f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var intro=MakeText(content,"Journey introduction",15,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        intro.text="Pequenos rumos para fortalecer a tripulação. O progresso renova a cada dia local.";
        Position(intro.rectTransform,new Vector2(.045f,.72f),new Vector2(.72f,.78f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var back=MakeButton(content,"VOLTAR AO BASTIÃO",new Color(.055f,.15f,.16f,.96f),gold,13,()=>ChangePage(Page.Bastion));
        Position(back.GetComponent<RectTransform>(),new Vector2(.78f,.82f),new Vector2(.96f,.92f),new Vector2(1,.5f),Vector2.zero,Vector2.zero);
        var calendar=MakeButton(content,"CALENDÁRIO DE LOGIN",new Color(.12f,.27f,.28f),gold,13,()=>{loginCalendarOpen=true;RenderPage();});
        Position(calendar.GetComponent<RectTransform>(),new Vector2(.78f,.69f),new Vector2(.96f,.79f),new Vector2(1,.5f),Vector2.zero,Vector2.zero);

        bool expeditionComplete=JourneyContractCompleteToday();
        bool summonComplete=dailySummonCount>=1;
        bool improvementComplete=dailyImprovementCount>=1;
        RenderDailyTaskCard(content,new Vector2(.045f,.25f),new Vector2(.335f,.68f),"ROTA 01   /   EXPEDIÇÃO",
            "Conclua uma expedição de três ondas.","60 Conchas  +  1 Selo de Corrente",expeditionComplete?1:0,1,
            expeditionComplete,true,expeditionComplete?"RECOMPENSA RECEBIDA":"IR À EXPEDIÇÃO",
            ()=>ChangePage(Page.Expedition),new Color(.37f,.76f,.74f));
        bool summonClaimed=IsDailyTaskClaimed(1);
        Action summonAction;
        if(summonClaimed) summonAction=()=>{};
        else if(summonComplete) summonAction=()=>ClaimDailyTaskReward(1);
        else summonAction=()=>ChangePage(Page.Summon);
        RenderDailyTaskCard(content,new Vector2(.355f,.25f),new Vector2(.645f,.68f),"ROTA 02   /   CONVOCAÇÃO",
            "Convoque pelo menos um navegante.","80 Conchas",Mathf.Min(1,dailySummonCount),1,
            summonComplete,summonClaimed,summonClaimed?"RECOMPENSA RECEBIDA":summonComplete?"RESGATAR RECOMPENSA":"IR A CONVOCAR",
            summonAction,new Color(.89f,.67f,.37f));
        bool improvementClaimed=IsDailyTaskClaimed(2);
        Action improvementAction;
        if(improvementClaimed) improvementAction=()=>{};
        else if(improvementComplete) improvementAction=()=>ClaimDailyTaskReward(2);
        else improvementAction=()=>ChangePage(Page.Crew);
        RenderDailyTaskCard(content,new Vector2(.665f,.25f),new Vector2(.955f,.68f),"ROTA 03   /   APERFEIÇOAMENTO",
            "Treine, promova, ascenda ou aprimore uma técnica.","80 Conchas  +  1 Selo de Corrente",Mathf.Min(1,dailyImprovementCount),1,
            improvementComplete,improvementClaimed,improvementClaimed?"RECOMPENSA RECEBIDA":improvementComplete?"RESGATAR RECOMPENSA":"IR À TRIPULAÇÃO",
            improvementAction,new Color(.68f,.53f,.84f));
        var footer=MakeText(content,"Journey progress note",12,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        footer.text="As recompensas de convocação e aperfeiçoamento podem ser resgatadas uma vez por dia.";
        Position(footer.rectTransform,new Vector2(.12f,.16f),new Vector2(.88f,.21f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void ClaimLoginCalendar()
    {
        int today=CurrentLocalDayStamp();
        if(!NacarLoginCalendar.CanClaim(today,loginCalendarDay)) return;
        int index=NacarLoginCalendar.RewardIndex(loginCalendarClaims);
        NacarLoginCalendar.Reward(index,out int s,out int p,out int c,out int m,out int t);
        shells+=s; pearls+=p; echoCores+=c; tideMist+=m; skillSeals+=t;
        loginCalendarDay=today;
        loginCalendarClaims=loginCalendarClaims==int.MaxValue?0:loginCalendarClaims+1;
        SaveGame();
        notice="Recompensa de login recebida.";
        PlaySfx("ui-recruit-reveal-v01");
        RenderPage();
    }

    private void RenderLoginCalendar()
    {
        var veil=MakePanel(uiSafeRoot,"Calendário de login",new Color(.008f,.025f,.03f,.94f));
        Position(veil.rectTransform,Vector2.zero,Vector2.one,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var panel=MakeFramedPanel(veil.transform,"Recompensas de login");
        Position(panel.GetComponent<RectTransform>(),new Vector2(.10f,.13f),new Vector2(.90f,.87f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(panel.transform,"Título",28,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        title.text="Marés de chegada";
        Position(title.rectTransform,new Vector2(.04f,.81f),new Vector2(.74f,.95f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var close=MakeButton(panel.transform,"FECHAR",new Color(.10f,.23f,.26f),gold,13,()=>{loginCalendarOpen=false;RenderPage();});
        Position(close.GetComponent<RectTransform>(),new Vector2(.78f,.83f),new Vector2(.96f,.94f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        int next=NacarLoginCalendar.RewardIndex(loginCalendarClaims);
        bool available=NacarLoginCalendar.CanClaim(CurrentLocalDayStamp(),loginCalendarDay);
        string[] units={"Conchas","Núcleos de Eco","Pérolas","Brumas","Conchas","Selos de Corrente","Pérolas"};
        for(int i=0;i<NacarLoginCalendar.Days;i++)
        {
            int row=i/4, col=i%4;
            float x=.04f+col*.235f, y=.46f-row*.29f;
            var card=MakePanel(panel.transform,"Dia de login",i==next?new Color(.16f,.30f,.29f):new Color(.055f,.15f,.17f));
            Position(card.rectTransform,new Vector2(x,y),new Vector2(x+.215f,y+.25f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            NacarLoginCalendar.Reward(i,out int s,out int p,out int c,out int m,out int t);
            int amount=s+p+c+m+t;
            var label=MakeText(card.transform,"Recompensa",15,i==next?gold:ink,TextAnchor.MiddleCenter,FontStyle.Bold);
            label.text="DIA "+(i+1)+"\n"+amount+" "+units[i]+(i==next?"\nATUAL":"");
            Position(label.rectTransform,new Vector2(.04f,.06f),new Vector2(.96f,.94f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var claim=MakeButton(panel.transform,available?"RESGATAR RECOMPENSA":"VOLTAR AMANHÃ",new Color(.28f,.36f,.25f),gold,15,ClaimLoginCalendar);
        Position(claim.GetComponent<RectTransform>(),new Vector2(.53f,.035f),new Vector2(.96f,.14f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        claim.interactable=available;
    }

    private void RenderCampaign()
    {
        if(previewRoute<1 || previewRoute>DifficultyProgress(previewDifficulty)) previewRoute=1;
        var title=MakeText(content,"Campaign map title",32,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        title.text="Atlas das Correntes";
        Position(title.rectTransform,new Vector2(.05f,.79f),new Vector2(.73f,.90f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var subtitle=MakeText(content,"Campaign map progress",15,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        subtitle.text="FASE "+DifficultyProgress(previewDifficulty)+" / "+CampaignStageCount+"  ·  Selecione a rota.";
        Position(subtitle.rectTransform,new Vector2(.05f,.73f),new Vector2(.49f,.79f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        for(int d=0;d<NacarCampaignDifficulty.Count;d++)
        {
            int difficulty=d;
            bool unlocked=DifficultyUnlocked(d);
            var tab=MakeButton(content,NacarCampaignDifficulty.Names[d]+(unlocked?"":" · FECHADO"),
                d==previewDifficulty?new Color(.48f,.34f,.23f):new Color(.09f,.24f,.25f),unlocked?ink:muted,11,()=>
                { previewDifficulty=difficulty; previewRoute=1; sweepConfirmation=false; RenderPage(); });
            float x=.50f+d*.15f;
            Position(tab.GetComponent<RectTransform>(),new Vector2(x,.73f),new Vector2(x+.145f,.79f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            tab.interactable=unlocked;
        }
        var viewport=MakePanel(content,"Campaign atlas viewport",new Color(.01f,.04f,.045f,.02f));
        Position(viewport.rectTransform,new Vector2(.05f,.17f),new Vector2(.95f,.60f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var mask=viewport.gameObject.AddComponent<Mask>(); mask.showMaskGraphic=false;
        var scroll=viewport.gameObject.AddComponent<ScrollRect>();
        scroll.viewport=viewport.rectTransform; scroll.horizontal=false; scroll.vertical=true;
        scroll.movementType=ScrollRect.MovementType.Clamped; scroll.scrollSensitivity=48f;
        var list=new GameObject("Campaign regions",typeof(RectTransform));
        list.transform.SetParent(viewport.transform,false);
        var listRect=list.GetComponent<RectTransform>();
        const float rowHeight=94f;
        float height=Mathf.Max(4,CampaignRegions.Length)*rowHeight;
        Position(listRect,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,-height),Vector2.zero);
        scroll.content=listRect;
        for(int regionIndex=0;regionIndex<CampaignRegions.Length;regionIndex++)
        {
            CampaignRegionRecord region=CampaignRegions[regionIndex];
            var row=MakePanel(list.transform,"Region atlas - "+region.key,new Color(.035f,.13f,.15f,.95f));
            Position(row.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,-(regionIndex+1)*rowHeight+5),new Vector2(0,-regionIndex*rowHeight-5));
            var art=Resources.Load<Texture2D>("Campaign/Atlas/"+region.key);
            if(art!=null)
            {
                var artObject=new GameObject("Vista da região",typeof(RectTransform),typeof(RawImage));
                artObject.transform.SetParent(row.transform,false);
                var image=artObject.GetComponent<RawImage>();
                image.texture=art; image.color=new Color(.70f,.75f,.75f,1f); image.raycastTarget=false;
                Position(image.rectTransform,new Vector2(.008f,.04f),new Vector2(.30f,.96f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
                var captionShade=MakePanel(row.transform,"Sombra do nome",new Color(.025f,.09f,.10f,.85f));
                captionShade.raycastTarget=false;
                Position(captionShade.rectTransform,new Vector2(.008f,.04f),new Vector2(.30f,.40f),new Vector2(0,0),Vector2.zero,Vector2.zero);
            }
            var label=MakeText(row.transform,"Region label",16,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
            label.text=(regionIndex+1).ToString("00")+"  "+region.shortName;
            label.resizeTextForBestFit=true; label.resizeTextMinSize=11; label.resizeTextMaxSize=16;
            label.horizontalOverflow=HorizontalWrapMode.Wrap;
            Position(label.rectTransform,new Vector2(.025f,.04f),new Vector2(.29f,.40f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            for(int j=0;j<StagesPerRegion;j++)
            {
                int route=regionIndex*StagesPerRegion+j+1;
                int stars=Mathf.Clamp(PlayerPrefs.GetInt(NacarCampaignDifficulty.StarsKey(route,previewDifficulty),0),0,3);
                int available=DifficultyProgress(previewDifficulty);
                string caption=route.ToString("00")+"\n"+(stars>0?new string('★',stars):route<=available?"ABERTA":"FECHADA");
                var button=MakeButton(row.transform,caption,route==previewRoute?new Color(.48f,.34f,.23f):new Color(.09f,.24f,.25f),route<=available?ink:muted,12,()=>{previewRoute=route;sweepConfirmation=false; RenderPage();});
                float x=.31f+j*.097f;
                Position(button.GetComponent<RectTransform>(),new Vector2(x,.12f),new Vector2(x+.09f,.88f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
                button.interactable=route<=available;
            }
        }
        scroll.verticalNormalizedPosition=campaignAtlasScroll;
        scroll.onValueChanged.AddListener(value=>campaignAtlasScroll=value.y);
        var back=MakeButton(content,"VOLTAR AO BASTIÃO",new Color(.055f,.15f,.16f),gold,14,()=>ChangePage(Page.Bastion));
        Position(back.GetComponent<RectTransform>(),new Vector2(.05f,.055f),new Vector2(.30f,.12f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        RouteCondition condition=RouteConditions[(previewRoute-1)%StagesPerRegion];
        var detail=MakeText(content,"Route conditions",15,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        CampaignRegionRecord previewRegion=CampaignRegions.Length==0?null:CampaignRegions[Mathf.Clamp((previewRoute-1)/StagesPerRegion,0,CampaignRegions.Length-1)];
        var briefing=MakeFramedPanel(content,"Resumo da expedição");
        Position(briefing.rectTransform,new Vector2(.05f,.61f),new Vector2(.95f,.72f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        string[] waveLines=CampaignBriefing(previewRegion,previewRoute);
        for(int i=0;i<waveLines.Length;i++)
        {
            var briefingText=MakeText(briefing.transform,"Onda prevista "+(i+1),13,ink,TextAnchor.MiddleLeft,FontStyle.Normal);
            briefingText.text=waveLines[i];
            briefingText.resizeTextForBestFit=true;
            briefingText.resizeTextMinSize=9;
            briefingText.resizeTextMaxSize=13;
            float x=.025f+i*.32f;
            Position(briefingText.rectTransform,new Vector2(x,.10f),new Vector2(x+.31f,.90f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        }
        detail.text="FASE "+previewRoute.ToString("00")+"  ·  "+condition.name+"\n"+condition.description+
            (previewDifficulty>0?"  Dificuldade "+NacarCampaignDifficulty.Names[previewDifficulty]+".":"")+
            (previewRegion!=null && previewRegion.arenaAdvancesBetweenWaves?"  Percurso contínuo.":"  Arena fixa.");
        int previewBest=Mathf.Clamp(PlayerPrefs.GetInt(NacarCampaignDifficulty.StarsKey(previewRoute,previewDifficulty),0),0,3);
        string nextStar=NacarCampaignRewards.NextStarObjective(crew.Count,previewBest);
        if(!string.IsNullOrEmpty(nextStar)) detail.text+="\n"+nextStar;
        else if(previewBest==3) detail.text+="\nTodas as estrelas conquistadas.";
        detail.resizeTextForBestFit=true; detail.resizeTextMinSize=9; detail.resizeTextMaxSize=15;
        Position(detail.rectTransform,new Vector2(.32f,.045f),new Vector2(.75f,.13f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var story=MakeButton(content,"HISTÓRIA",new Color(.12f,.26f,.27f),gold,13,()=>{storyWave=0;campaignStoryOpen=true;RenderPage();});
        Position(story.GetComponent<RectTransform>(),new Vector2(.76f,.16f),new Vector2(.95f,.21f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var enter=MakeButton(content,"INICIAR  ·  "+ExpeditionEnergyCost+" ⚡",new Color(.66f,.42f,.25f),ink,13,()=>SelectCampaignStage(previewRoute));
        Position(enter.GetComponent<RectTransform>(),new Vector2(.76f,.10f),new Vector2(.95f,.15f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        RefreshEnergy();
        int best=PlayerPrefs.GetInt(NacarCampaignDifficulty.StarsKey(previewRoute,previewDifficulty),0);
        var sweep=MakeButton(content,"CONCLUIR  ·  "+ExpeditionEnergyCost+" ⚡",new Color(.13f,.32f,.30f),ink,13,()=>{sweepCount=1;sweepConfirmation=true;RenderPage();});
        sweep.interactable=NacarCampaignRewards.CanCompleteInstantly(previewRoute,DifficultyProgress(previewDifficulty),CampaignStageCount,best,energy,ExpeditionEnergyCost);
        Position(sweep.GetComponent<RectTransform>(),new Vector2(.76f,.045f),new Vector2(.95f,.095f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        if(sweepConfirmation) RenderSweepConfirmation();
        if(campaignStoryOpen) RenderCampaignStory(previewRegion);
    }

    private void RenderCampaignStory(CampaignRegionRecord region)
    {
        var veil=MakePanel(uiSafeRoot,"História da expedição",new Color(.008f,.025f,.03f,.96f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Relato de rota");
        Position(card.rectTransform,new Vector2(.20f,.14f),new Vector2(.80f,.86f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var heading=MakeText(card.transform,"Região",26,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        heading.text=region==null?"Relato indisponível":region.name;
        Position(heading.rectTransform,new Vector2(.06f,.82f),new Vector2(.94f,.96f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        storyWave=Mathf.Clamp(storyWave,0,2);
        for(int i=0;i<3;i++)
        {
            int waveIndex=i;
            var tab=MakeButton(card.transform,"ONDA "+(i+1),i==storyWave?new Color(.43f,.30f,.19f):new Color(.10f,.23f,.24f),ink,14,()=>{storyWave=waveIndex;RenderPage();});
            float x=.07f+i*.29f;
            Position(tab.GetComponent<RectTransform>(),new Vector2(x,.70f),new Vector2(x+.27f,.80f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var wave=ResolveWave(region,previewRoute,storyWave+1);
        var label=MakeText(card.transform,"Nome do encontro",19,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        label.text=wave==null?"Encontro":"ONDA "+(storyWave+1)+"  /  "+wave.name.ToUpper();
        Position(label.rectTransform,new Vector2(.08f,.59f),new Vector2(.92f,.68f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var line=MakeText(card.transform,"Relato",16,gold,TextAnchor.UpperLeft,FontStyle.Normal);
        line.text=region!=null && region.story!=null && storyWave<region.story.Length?region.story[storyWave]:"";
        line.resizeTextForBestFit=true; line.resizeTextMinSize=11; line.resizeTextMaxSize=16;
        Position(line.rectTransform,new Vector2(.08f,.43f),new Vector2(.92f,.58f),new Vector2(0,1),Vector2.zero,Vector2.zero);
        if(region!=null && wave!=null)
        {
            int routeIndex=(previewRoute-1)%StagesPerRegion;
            int regionIndex=Array.IndexOf(CampaignRegions,region);
            var types=new List<int>{wave.firstArchetype,wave.secondArchetype};
            if(NacarRouteRules.Reinforcement(routeIndex,storyWave+1))
                types.Add(NacarRouteRules.ReinforcementArchetype(regionIndex,routeIndex,storyWave+1,wave.firstArchetype,wave.secondArchetype));
            var entries=MakeText(card.transform,"Inimigos previstos",15,muted,TextAnchor.UpperLeft,FontStyle.Normal);
            entries.text="OPOSIÇÃO\n"+string.Join("\n",types.Select(type=>type==0?region.enemy0Name+" · "+region.enemy0SkillName:
                type==2?region.enemy1BossName+" · "+region.bossAttackName:region.enemy1Name+" · Investida").ToArray());
            entries.resizeTextForBestFit=true; entries.resizeTextMinSize=11; entries.resizeTextMaxSize=15;
            Position(entries.rectTransform,new Vector2(.08f,.17f),new Vector2(.92f,.42f),new Vector2(0,1),Vector2.zero,Vector2.zero);
        }
        var close=MakeButton(card.transform,"FECHAR",new Color(.12f,.26f,.27f),ink,14,()=>{campaignStoryOpen=false;RenderPage();});
        Position(close.GetComponent<RectTransform>(),new Vector2(.32f,.035f),new Vector2(.68f,.14f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderSweepConfirmation()
    {
        var veil=MakePanel(uiSafeRoot,"Instant completion confirmation",new Color(.008f,.025f,.03f,.96f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Confirm expedition");
        Position(card.rectTransform,new Vector2(.25f,.26f),new Vector2(.75f,.74f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Sweep title",25,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="Concluir fase "+previewRoute.ToString("00");
        Position(title.rectTransform,new Vector2(.25f,.74f),new Vector2(.75f,.94f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var detail=MakeText(card.transform,"Sweep details",17,gold,TextAnchor.MiddleCenter,FontStyle.Normal);
        int best=PlayerPrefs.GetInt(NacarCampaignDifficulty.StarsKey(previewRoute,previewDifficulty),0);
        int available=NacarCampaignRewards.AvailableInstantBatch(previewRoute,DifficultyProgress(previewDifficulty),CampaignStageCount,best,energy,ExpeditionEnergyCost);
        sweepCount=Mathf.Clamp(sweepCount,1,Mathf.Max(1,available));
        detail.text=sweepCount+" conclusão(ões)  ·  "+(ExpeditionEnergyCost*sweepCount)+" de energia\nRecompensas acumuladas da fase com 3 estrelas.";
        Position(detail.rectTransform,new Vector2(.07f,.36f),new Vector2(.93f,.72f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var less=MakeButton(card.transform,"−",new Color(.10f,.21f,.23f),ink,17,()=>{sweepCount--;RenderPage();});
        Position(less.GetComponent<RectTransform>(),new Vector2(.12f,.73f),new Vector2(.24f,.91f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        less.interactable=sweepCount>1;
        var more=MakeButton(card.transform,"+",new Color(.10f,.21f,.23f),ink,17,()=>{sweepCount++;RenderPage();});
        Position(more.GetComponent<RectTransform>(),new Vector2(.76f,.73f),new Vector2(.88f,.91f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        more.interactable=sweepCount<available;
        var cancel=MakeButton(card.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,14,()=>{sweepConfirmation=false;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.08f,.10f),new Vector2(.47f,.28f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(card.transform,"CONCLUIR",new Color(.58f,.37f,.22f),ink,14,CompleteStageInstantly);
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.53f,.10f),new Vector2(.92f,.28f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void CompleteStageInstantly()
    {
        if(victoryPending || battleStarted || !sweepConfirmation) return;
        RefreshEnergy();
        int route=previewRoute;
        int best=PlayerPrefs.GetInt(NacarCampaignDifficulty.StarsKey(route,previewDifficulty),0);
        sweepConfirmation=false;
        if(!DifficultyUnlocked(previewDifficulty) || !NacarCampaignRewards.CanCompleteBatch(sweepCount,route,DifficultyProgress(previewDifficulty),CampaignStageCount,best,energy,ExpeditionEnergyCost))
        { notice="Não foi possível concluir a fase instantaneamente."; RenderPage(); return; }
        energy-=ExpeditionEnergyCost*sweepCount;
        stage=route; campaignDifficulty=previewDifficulty; huntActive=false; campaignWave=3; round=0;
        battleSession++; battleStarted=true;
        WinBattle(true,sweepCount);
    }

    private static string[] CampaignBriefing(CampaignRegionRecord region,int route)
    {
        if(region==null || region.waves==null) return new[]{"Sem informações de encontros."};
        var lines=new List<string>();
        for(int i=0;i<region.waves.Length;i++)
        {
            var wave=ResolveWave(region,route,i+1);
            if(wave==null) continue;
            string Enemy(int type) { return type==0?region.enemy0Name:type==2?region.enemy1BossName:region.enemy1Name; }
            int regionIndex=Array.IndexOf(CampaignRegions,region), routeIndex=Mathf.Max(0,route-1)%StagesPerRegion;
            float firstTempo=NacarRouteRules.ArrivalTempo(regionIndex,routeIndex,i+1,0);
            float secondTempo=NacarRouteRules.ArrivalTempo(regionIndex,routeIndex,i+1,1);
            bool hasReinforcement=NacarRouteRules.Reinforcement(routeIndex,i+1);
            float thirdTempo=hasReinforcement?NacarRouteRules.ArrivalTempo(regionIndex,routeIndex,i+1,2):0f;
            string tempo=firstTempo>0 || secondTempo>0 || thirdTempo>0?"\nRitmo inicial inimigo  ·  +"+firstTempo+" / +"+secondTempo+
                (hasReinforcement?" / +"+thirdTempo:""):"";
            string reinforcement=hasReinforcement?" / "+Enemy(
                NacarRouteRules.ReinforcementArchetype(regionIndex,routeIndex,i+1,wave.firstArchetype,wave.secondArchetype)):"";
            lines.Add("ONDA "+(i+1)+"  ·  "+wave.name+"\n"+Enemy(wave.firstArchetype)+" / "+Enemy(wave.secondArchetype)+reinforcement+tempo);
        }
        return lines.ToArray();
    }

    private void RenderShop()
    {
        RefreshShopDay(); RefreshEnergy();
        var title=MakeText(content,"Shop title",34,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        title.text="Loja das Correntes";
        Position(title.rectTransform,new Vector2(.05f,.80f),new Vector2(.78f,.91f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var intro=MakeText(content,"Shop description",15,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        intro.text="Troque Pérolas por recursos. Energia extra fica na reserva até ser usada. Limites renovam à meia-noite local.";
        Position(intro.rectTransform,new Vector2(.05f,.73f),new Vector2(.93f,.80f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        for(int i=shopBundles?4:0;i<(shopBundles?8:4);i++)
        {
            int offer=i;
            ShopOffer item=ShopOffers[i];
            float x=.05f+(i%2)*.46f, y=i%4<2?.43f:.18f;
            var card=MakeFramedPanel(content,"Shop offer - "+item.name);
            Position(card.rectTransform,new Vector2(x,y),new Vector2(x+.44f,y+.23f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var heading=MakeText(card.transform,"Offer title",22,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
            heading.text=item.name;
            Position(heading.rectTransform,new Vector2(.08f,.69f),new Vector2(.94f,.94f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            var description=MakeText(card.transform,"Offer details",14,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
            description.text=item.description+"  ·  "+ShopPurchaseCount(i)+"/"+item.limit+" hoje";
            Position(description.rectTransform,new Vector2(.08f,.42f),new Vector2(.94f,.68f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            string label=ShopPurchaseCount(i)>=item.limit?"LIMITE DIÁRIO":!NacarShopRules.CanReceive(item.Grant,energy,echoCores,tideMist,skillSeals)?"RESERVA CHEIA":item.cost+" PÉROLAS  ·  COMPRAR";
            var buy=MakeButton(card.transform,label,new Color(.23f,.27f,.39f),ink,15,()=>{pendingShopOffer=offer; RenderPage();});
            Position(buy.GetComponent<RectTransform>(),new Vector2(.08f,.08f),new Vector2(.92f,.38f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            buy.interactable=CanBuyShopOffer(i);
        }
        var singles=MakeButton(content,"RECURSOS",shopBundles?new Color(.10f,.19f,.20f):new Color(.29f,.35f,.45f),ink,13,()=>{shopBundles=false; RenderPage();});
        Position(singles.GetComponent<RectTransform>(),new Vector2(.53f,.075f),new Vector2(.72f,.14f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var packs=MakeButton(content,"PACOTES",shopBundles?new Color(.29f,.35f,.45f):new Color(.10f,.19f,.20f),ink,13,()=>{shopBundles=true; RenderPage();});
        Position(packs.GetComponent<RectTransform>(),new Vector2(.74f,.075f),new Vector2(.94f,.14f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var back=MakeButton(content,"VOLTAR AO BASTIÃO",new Color(.07f,.15f,.17f),gold,14,()=>ChangePage(Page.Bastion));
        Position(back.GetComponent<RectTransform>(),new Vector2(.05f,.075f),new Vector2(.32f,.14f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        if(pendingShopOffer>=0 && pendingShopOffer<ShopOffers.Length)
        {
            int offer=pendingShopOffer;
            ShopOffer item=ShopOffers[offer];
            var veil=MakePanel(content,"Shop confirmation",new Color(.01f,.025f,.03f,.98f));
            Stretch(veil.rectTransform,0,0,0,0);
            var prompt=MakeText(veil.transform,"Confirm offer",24,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
            int offeredEnergy=item.Grant.Energy;
            int energyGain=offeredEnergy;
            prompt.text="Comprar "+item.name+" por "+item.cost+" Pérolas?"+
                "\nSaldo: "+pearls+" → "+(pearls-item.cost)+" Pérolas"+
                "\nReceber: "+item.Grant.Description()+
                (offeredEnergy>0?"\nEnergia recebida: "+energyGain+" / "+offeredEnergy+
                    (energyGain>0 && energy>=MaxEnergy?" · reserva adicional":""):"");
            Position(prompt.rectTransform,new Vector2(.12f,.53f),new Vector2(.88f,.68f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var confirm=MakeButton(veil.transform,"CONFIRMAR",new Color(.29f,.35f,.45f),ink,16,()=>ConfirmShopOffer(offer));
            confirm.interactable=CanBuyShopOffer(offer);
            Position(confirm.GetComponent<RectTransform>(),new Vector2(.19f,.32f),new Vector2(.48f,.43f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var cancel=MakeButton(veil.transform,"CANCELAR",new Color(.10f,.18f,.20f),ink,16,()=>{pendingShopOffer=-1; RenderPage();});
            Position(cancel.GetComponent<RectTransform>(),new Vector2(.52f,.32f),new Vector2(.81f,.43f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
    }

    private void SelectCampaignStage(int route)
    {
        if(!DifficultyUnlocked(previewDifficulty) || route<1 || route>DifficultyProgress(previewDifficulty) || route>CampaignStageCount) return;
        ClearBattleCheckpoint();
        huntActive=false;
        stage=route; campaignDifficulty=previewDifficulty; battleStarted=false; victoryPending=false; SaveGame();
        ChangePage(Page.Expedition);
    }

    private void StartHunt(int region,int tier)
    {
        if(!HuntRegionUnlocked(region) || !NacarExpeditionRules.IsUnlocked(tier,HuntBest(region)) || !NacarHuntContracts.Valid(huntPreviewContract)) return;
        RefreshEnergy();
        if(energy<ExpeditionEnergyCost) { notice="Energia insuficiente para a caçada."; RenderPage(); return; }
        ClearBattleCheckpoint();
        huntRegion=region; huntTier=tier; huntContract=huntPreviewContract; huntActive=true;
        battleStarted=false; victoryPending=false;
        ChangePage(Page.Expedition);
    }

    private void RenderHunts()
    {
        var title=MakeText(content,"Hunt title",34,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        title.text="Caçadas das Correntes";
        Position(title.rectTransform,new Vector2(.05f,.80f),new Vector2(.90f,.91f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var description=MakeText(content,"Hunt description",16,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        description.text="Expedições repetíveis. Vença para liberar a próxima dificuldade e ganhar mais recursos.";
        Position(description.rectTransform,new Vector2(.05f,.72f),new Vector2(.95f,.80f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        if(CampaignRegions.Length==0) return;
        huntPreviewRegion=Mathf.Clamp(huntPreviewRegion,0,CampaignRegions.Length-1);
        huntPreviewTier=NacarExpeditionRules.ClampTier(huntPreviewTier);
        for(int i=0;i<CampaignRegions.Length;i++)
        {
            int region=i;
            var button=MakeButton(content,CampaignRegions[i].shortName+"\n"+(HuntRegionUnlocked(i)?"VITÓRIAS "+HuntBest(i)+"/5":"BLOQUEADA"),
                i==huntPreviewRegion?new Color(.45f,.32f,.23f):new Color(.09f,.23f,.25f),HuntRegionUnlocked(i)?ink:muted,13,
                ()=>{huntPreviewRegion=region;huntPreviewTier=Mathf.Min(huntPreviewTier,HuntBest(region)+1);RenderPage();});
            float x=.05f+i*.90f/CampaignRegions.Length;
            Position(button.GetComponent<RectTransform>(),new Vector2(x,.54f),new Vector2(x+.88f/CampaignRegions.Length,.68f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            button.interactable=HuntRegionUnlocked(i);
        }
        for(int i=1;i<=NacarExpeditionRules.MaxTier;i++)
        {
            int tier=i;
            var button=MakeButton(content,"GRAU "+i,i==huntPreviewTier?new Color(.45f,.32f,.23f):new Color(.09f,.23f,.25f),ink,14,
                ()=>{huntPreviewTier=tier;RenderPage();});
            float x=.05f+(i-1)*.182f;
            Position(button.GetComponent<RectTransform>(),new Vector2(x,.37f),new Vector2(x+.17f,.48f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            button.interactable=HuntRegionUnlocked(huntPreviewRegion) && NacarExpeditionRules.IsUnlocked(i,HuntBest(huntPreviewRegion));
        }
        bool unlocked=HuntRegionUnlocked(huntPreviewRegion) && NacarExpeditionRules.IsUnlocked(huntPreviewTier,HuntBest(huntPreviewRegion));
        for(int i=0;i<NacarHuntContracts.Count;i++)
        {
            int contract=i;
            var button=MakeButton(content,NacarHuntContracts.Name(i),i==huntPreviewContract?new Color(.45f,.32f,.23f):new Color(.09f,.23f,.25f),ink,13,
                ()=>{huntPreviewContract=contract;RenderPage();});
            float x=.05f+i*.227f;
            Position(button.GetComponent<RectTransform>(),new Vector2(x,.24f),new Vector2(x+.215f,.33f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var reward=MakeText(content,"Hunt rewards",18,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        reward.text="GRAU "+huntPreviewTier+"   ·   VIDA INIMIGA +"+Mathf.RoundToInt((NacarExpeditionRules.Health(huntPreviewTier)-1)*100)+
            "%   ·   DANO +"+Mathf.RoundToInt((NacarExpeditionRules.Damage(huntPreviewTier)-1)*100)+"%\nRECOMPENSA   "+
            NacarHuntContracts.Shells(huntPreviewTier,huntPreviewContract)+" CONCHAS  +  "+NacarHuntContracts.Cores(huntPreviewTier,huntPreviewContract)+" NÚCLEOS  ·  "+NacarHuntContracts.Description(huntPreviewContract);
        reward.resizeTextForBestFit=true; reward.resizeTextMinSize=11; reward.resizeTextMaxSize=18;
        Position(reward.rectTransform,new Vector2(.20f,.15f),new Vector2(.70f,.23f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var back=MakeButton(content,"VOLTAR",new Color(.07f,.15f,.17f),gold,14,()=>ChangePage(Page.Bastion));
        Position(back.GetComponent<RectTransform>(),new Vector2(.05f,.15f),new Vector2(.18f,.22f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var enter=MakeButton(content,"INICIAR CAÇADA  ·  "+ExpeditionEnergyCost+" ⚡",new Color(.66f,.42f,.25f),ink,15,()=>StartHunt(huntPreviewRegion,huntPreviewTier));
        Position(enter.GetComponent<RectTransform>(),new Vector2(.73f,.15f),new Vector2(.95f,.23f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        enter.interactable=unlocked;
    }

    private void RenderDailyTaskCard(Transform parent,Vector2 min,Vector2 max,string heading,string description,string reward,
        int progress,int target,bool complete,bool claimed,string buttonLabel,Action buttonAction,Color accent)
    {
        var card=MakePanel(parent,"Daily route card",new Color(.035f,.12f,.14f,.94f));
        Position(card.rectTransform,min,max,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var marker=MakePanel(card.transform,"Route marker",accent);
        Position(marker.rectTransform,new Vector2(0,0),new Vector2(.018f,1),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Route heading",12,accent,TextAnchor.MiddleLeft,FontStyle.Bold); title.text=heading;
        Position(title.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(20,-48),new Vector2(-16,-18));
        var detail=MakeText(card.transform,"Route description",16,ink,TextAnchor.UpperLeft,FontStyle.Normal); detail.text=description;
        Position(detail.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(20,-115),new Vector2(-18,-65));
        string state=claimed?"CONCLUÍDA":"PROGRESSO   "+Mathf.Clamp(progress,0,target)+" / "+target;
        if(complete && !claimed) state="PRONTA PARA RESGATE";
        var status=MakeText(card.transform,"Route status",12,claimed?muted:complete?accent:ink,TextAnchor.MiddleLeft,FontStyle.Bold); status.text=state;
        Position(status.rectTransform,new Vector2(0,.42f),new Vector2(1,.58f),new Vector2(0,.5f),new Vector2(20,0),new Vector2(-18,0));
        var prize=MakeText(card.transform,"Route reward",13,gold,TextAnchor.MiddleLeft,FontStyle.Bold); prize.text="RECOMPENSA   /   "+reward;
        Position(prize.rectTransform,new Vector2(0,.25f),new Vector2(1,.40f),new Vector2(0,.5f),new Vector2(20,0),new Vector2(-18,0));
        var button=MakeButton(card.transform,buttonLabel,complete?new Color(.16f,.30f,.27f,.98f):new Color(.08f,.22f,.23f,.98f),Color.white,12,buttonAction);
        Position(button.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(1,0),new Vector2(.5f,0),new Vector2(18,14),new Vector2(-18,58));
    }

    private void RenderCrewStrip(Transform parent,Vector2 min,Vector2 max)
    {
        var title=MakeText(parent,"Crew label",12,gold,TextAnchor.MiddleLeft,FontStyle.Bold); title.text="TRIPULAÇÃO ATIVA";
        Position(title.rectTransform,new Vector2(min.x,min.y+.22f),new Vector2(max.x,max.y),new Vector2(0,1),Vector2.zero,Vector2.zero);
        for(int i=0;i<crew.Count && i<3;i++)
        {
            Hero hero=Roster[crew[i]];
            int slot=i;
            float x=min.x+i*.137f;
            var card=MakePanel(parent,"Crew card",new Color(.035f,.14f,.15f,.92f));
            Position(card.rectTransform,new Vector2(x,min.y),new Vector2(x+.125f,min.y+.20f),new Vector2(0,0),Vector2.zero,Vector2.zero);
            bool illustrated=AddPortrait(card.transform,hero,new Vector2(.04f,.08f),new Vector2(.47f,.92f));
            if(!illustrated)
            {
                var orb=MakePanel(card.transform,"Portrait orb",hero.color);
                Position(orb.rectTransform,new Vector2(0,.12f),new Vector2(.23f,.88f),new Vector2(.5f,.5f),new Vector2(10,0),new Vector2(-4,0));
            }
            var n=MakeText(card.transform,"Crew name",17,ink,TextAnchor.MiddleLeft,FontStyle.Bold); n.text=hero.name;
            Position(n.rectTransform,new Vector2(illustrated ? .50f : .27f,0),new Vector2(.98f,.68f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            var role=MakeText(card.transform,"Crew role",11,muted,TextAnchor.MiddleLeft,FontStyle.Normal); role.text=hero.title;
            Position(role.rectTransform,new Vector2(illustrated ? .50f : .27f,.1f),new Vector2(.98f,.42f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            var click=card.gameObject.AddComponent<Button>(); click.targetGraphic=card; click.onClick.AddListener(()=>{selectedHero=crew[slot];ChangePage(Page.Crew);});
        }
    }

    private bool HeroMatches(Hero hero,string query)
    {
        return NacarCollectionRules.Matches(query,hero.name,hero.title,hero.rarity,hero.role.ToString(),hero.affinity,hero.faction);
    }

    private IEnumerable<int> SortCollection(IEnumerable<int> ids,int order)
    {
        return NacarCollectionRules.Sort(ids,order,id=>Roster[id].name,id=>Roster[id].rarity,
            id=>levels.ContainsKey(id)?levels[id]:0);
    }

    private string CollectionSortLabel(int order)
    {
        return order==1?"RARIDADE":order==2?"NÍVEL":"A–Z";
    }

    private InputField MakeCollectionSearch(Transform parent,string value,Action<string> changed)
    {
        var background=MakePanel(parent,"Collection search",new Color(.055f,.15f,.17f,.98f));
        var field=background.gameObject.AddComponent<InputField>();
        field.targetGraphic=background;
        var label=MakeText(background.transform,"Search text",13,ink,TextAnchor.MiddleLeft,FontStyle.Normal);
        Stretch(label.rectTransform,10,2,10,2);
        var placeholder=MakeText(background.transform,"Search hint",13,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        placeholder.text="Nome, função, afinidade…";
        Stretch(placeholder.rectTransform,10,2,10,2);
        field.textComponent=label; field.placeholder=placeholder;
        field.lineType=InputField.LineType.SingleLine;
        field.characterLimit=48; field.text=value;
        // Let the pointer event that ended editing reach its target before
        // rebuilding the collection UI. Rebuilding inside OnEndEdit can
        // destroy the card or navigation button the player just tapped.
        Page searchPage=page;
        field.onEndEdit.AddListener(text=>
        {
            if(text!=value && isActiveAndEnabled) StartCoroutine(CommitCollectionSearch(searchPage,text,changed));
        });
        return field;
    }

    private IEnumerator CommitCollectionSearch(Page searchPage,string value,Action<string> changed)
    {
        yield return null;
        if(page==searchPage) changed(value);
    }

    private Image MakeCollectionPanel(Transform parent,string name)
    {
        var panel=MakePanel(parent,name,new Color(.025f,.095f,.115f,.96f));
        var top=MakePanel(panel.transform,"Section brass rule",new Color(.70f,.53f,.29f,.95f));
        top.raycastTarget=false;
        Position(top.rectTransform,new Vector2(0,1),Vector2.one,new Vector2(.5f,1),new Vector2(0,-3),Vector2.zero);
        var bottom=MakePanel(panel.transform,"Section base rule",new Color(.29f,.43f,.43f,.85f));
        bottom.raycastTarget=false;
        Position(bottom.rectTransform,Vector2.zero,new Vector2(1,0),new Vector2(.5f,0),Vector2.zero,new Vector2(0,2));
        return panel;
    }

    private void RenderCrew()
    {
        Hero selected=Roster[selectedHero];
        var left=MakeCollectionPanel(content,"Roster panel");
        Position(left.rectTransform,new Vector2(.035f,.13f),new Vector2(.30f,.87f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(left.transform,"Roster title",17,gold,TextAnchor.MiddleLeft,FontStyle.Bold); title.text="COLEÇÃO  /  "+owned.Count.ToString("00");
        var presets=MakeButton(left.transform,"FORMAÇÕES SALVAS",new Color(.13f,.29f,.28f),gold,13,()=>{formationPresetsOpen=true;RenderPage();});
        Position(presets.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(1,0),new Vector2(.5f,0),new Vector2(64,14),new Vector2(-72,54));
        Position(title.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(30,-48),new Vector2(-30,-15));
        var filter=MakeButton(left.transform,crewRoleFilter<0?"FUNÇÃO  ·  TODAS":"FUNÇÃO  ·  "+((Role)crewRoleFilter).ToString().ToUpper(),new Color(.09f,.23f,.24f),gold,12,()=>
        {
            crewRoleFilter=crewRoleFilter>=3?-1:crewRoleFilter+1;
            crewScrollPosition=1f;
            var matches=SortCollection(owned.Where(id=>(!favoritesOnly || favoriteHeroes.Contains(id)) && (crewRoleFilter<0 || (int)Roster[id].role==crewRoleFilter) &&
                HeroMatches(Roster[id],crewSearch)),crewSort).ToList();
            if(matches.Count>0 && !matches.Contains(selectedHero)) selectedHero=matches[0];
            RenderPage();
        });
        Position(filter.GetComponent<RectTransform>(),new Vector2(0,1),new Vector2(.62f,1),new Vector2(0,1),new Vector2(28,-92),new Vector2(-4,-52));
        var sort=MakeButton(left.transform,CollectionSortLabel(crewSort),new Color(.09f,.23f,.24f),gold,11,()=>{crewSort=(crewSort+1)%3;crewScrollPosition=1;RenderPage();});
        Position(sort.GetComponent<RectTransform>(),new Vector2(.62f,1),new Vector2(1,1),new Vector2(0,1),new Vector2(4,-92),new Vector2(-30,-52));
        var search=MakeCollectionSearch(left.transform,crewSearch,value=>{
            crewSearch=value;crewScrollPosition=1;
            var matches=SortCollection(owned.Where(id=>(!favoritesOnly || favoriteHeroes.Contains(id)) && (crewRoleFilter<0 || (int)Roster[id].role==crewRoleFilter) &&
                HeroMatches(Roster[id],value)),crewSort).ToList();
            if(matches.Count>0 && !matches.Contains(selectedHero)) { selectedHero=matches[0];pendingSkillUpgrade=-1;pendingPromotion=-1; }
            RenderPage();
        });
        Position(search.GetComponent<RectTransform>(),new Vector2(0,1),new Vector2(.68f,1),new Vector2(0,1),new Vector2(28,-138),new Vector2(-4,-98));
        var favorites=MakeButton(left.transform,favoritesOnly?"★ ATIVOS":"☆ TODOS",new Color(.15f,.25f,.25f),gold,11,()=>
        {
            favoritesOnly=!favoritesOnly; crewScrollPosition=1;
            var matches=SortCollection(owned.Where(id=>(!favoritesOnly || favoriteHeroes.Contains(id)) &&
                (crewRoleFilter<0 || (int)Roster[id].role==crewRoleFilter) && HeroMatches(Roster[id],crewSearch)),crewSort).ToList();
            if(matches.Count>0 && !matches.Contains(selectedHero)) selectedHero=matches[0];
            RenderPage();
        });
        Position(favorites.GetComponent<RectTransform>(),new Vector2(.68f,1),new Vector2(1,1),new Vector2(0,1),new Vector2(4,-138),new Vector2(-30,-98));
        var visibleOwned=SortCollection(owned.Where(id=>(!favoritesOnly || favoriteHeroes.Contains(id)) && (crewRoleFilter<0 || (int)Roster[id].role==crewRoleFilter) &&
            HeroMatches(Roster[id],crewSearch)),crewSort).ToList();
        var viewport=MakePanel(left.transform,"Roster viewport",new Color(.01f,.04f,.045f,.015f));
        Position(viewport.rectTransform,new Vector2(0,0),new Vector2(1,1),new Vector2(.5f,.5f),new Vector2(28,64),new Vector2(-30,-148));
        var mask=viewport.gameObject.AddComponent<Mask>(); mask.showMaskGraphic=false;
        var scroll=viewport.gameObject.AddComponent<ScrollRect>(); scroll.horizontal=false; scroll.vertical=true; scroll.movementType=ScrollRect.MovementType.Clamped;
        var listObject=new GameObject("Crew roster content",typeof(RectTransform)); listObject.transform.SetParent(viewport.transform,false);
        var listRect=listObject.GetComponent<RectTransform>();
        const float rowHeight=56f;
        float listHeight=Mathf.Max(420f,visibleOwned.Count*rowHeight);
        Position(listRect,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,-listHeight),Vector2.zero);
        scroll.content=listRect; scroll.viewport=viewport.rectTransform;
        var scrollTrack=MakePanel(left.transform,"Roster scrollbar track",new Color(.015f,.055f,.06f,.90f));
        Position(scrollTrack.rectTransform,new Vector2(.965f,.10f),new Vector2(.975f,.77f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var scrollHandle=MakePanel(scrollTrack.transform,"Roster scrollbar handle",new Color(.72f,.59f,.36f,.92f));
        Position(scrollHandle.rectTransform,Vector2.zero,Vector2.one,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var scrollbar=scrollTrack.gameObject.AddComponent<Scrollbar>(); scrollbar.direction=Scrollbar.Direction.BottomToTop; scrollbar.handleRect=scrollHandle.rectTransform; scrollbar.targetGraphic=scrollHandle;
        scroll.verticalScrollbar=scrollbar; scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
        for(int i=0;i<visibleOwned.Count;i++)
        {
            int id=visibleOwned[i]; Hero h=Roster[id];
            var card=MakeButton(listRect,"",selectedHero==id?new Color(.16f,.30f,.29f,.98f):new Color(.06f,.16f,.17f,.95f),ink,13,()=>{pendingSkillUpgrade=-1;pendingPromotion=-1;pendingAscension=-1;pendingTraining=-1; selectedHero=id;RenderPage();});
            float rowTop=-i*rowHeight;
            Position(card.GetComponent<RectTransform>(),new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,rowTop-rowHeight+3),new Vector2(0,rowTop));
            var portrait=card.GetComponentInChildren<Text>();
            portrait.text=(favoriteHeroes.Contains(id)?"★  ":"")+h.name.ToUpper()+"   ·   NV. "+levels[id]+"\n"+h.rarity.ToUpper()+"  /  "+h.role.ToString().ToUpper();
            portrait.fontSize=13; portrait.alignment=TextAnchor.MiddleLeft;
            Position(portrait.rectTransform,new Vector2(.21f,0),new Vector2(.98f,1),new Vector2(0,.5f),new Vector2(2,1),new Vector2(-2,-1));
            AddPortrait(card.transform,h,new Vector2(.025f,.08f),new Vector2(.17f,.92f));
            var rarityMark=MakePanel(card.transform,"Rarity marker",RarityColor(h.rarity));
            rarityMark.raycastTarget=false;
            Position(rarityMark.rectTransform,new Vector2(.18f,.12f),new Vector2(.195f,.88f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        if(visibleOwned.Count==0)
        {
            var empty=MakeText(listRect,"Empty roster",14,muted,TextAnchor.UpperCenter,FontStyle.Normal);
            empty.text=favoritesOnly?"Nenhum favorito neste filtro.":"Nenhum navegante encontrado.";
            Position(empty.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,-70),Vector2.zero);
        }
        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition=crewScrollPosition;
        scroll.onValueChanged.AddListener(value=>crewScrollPosition=value.y);
        RenderSelectedHero(selected,new Vector2(.31f,.17f),new Vector2(.62f,.87f));
        var info=MakeCollectionPanel(content,"Hero details");
        Position(info.rectTransform,new Vector2(.63f,.14f),new Vector2(.97f,.87f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var detailViewport=MakePanel(info.transform,"Character detail viewport",new Color(.02f,.06f,.07f,.02f));
        Position(detailViewport.rectTransform,Vector2.zero,Vector2.one,new Vector2(.5f,.5f),new Vector2(28,225),new Vector2(-28,-153));
        detailViewport.gameObject.AddComponent<Mask>().showMaskGraphic=false;
        var detailScroll=detailViewport.gameObject.AddComponent<ScrollRect>();
        detailScroll.horizontal=false; detailScroll.vertical=true; detailScroll.movementType=ScrollRect.MovementType.Clamped;
        var detailObject=new GameObject("Character detail content",typeof(RectTransform)); detailObject.transform.SetParent(detailViewport.transform,false);
        var detailRect=detailObject.GetComponent<RectTransform>();
        Position(detailRect,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,-890),Vector2.zero);
        detailScroll.content=detailRect; detailScroll.viewport=detailViewport.rectTransform;
        detailScroll.verticalNormalizedPosition=1f;
        var detailTrack=MakePanel(info.transform,"Detail scrollbar",new Color(.02f,.07f,.08f,.95f));
        Position(detailTrack.rectTransform,new Vector2(1,0),new Vector2(1,1),new Vector2(1,.5f),new Vector2(-24,225),new Vector2(-17,-153));
        var detailHandle=MakePanel(detailTrack.transform,"Detail scroll handle",new Color(.69f,.55f,.32f,.92f));
        Stretch(detailHandle.rectTransform,0,0,0,0);
        var detailBar=detailTrack.gameObject.AddComponent<Scrollbar>();
        detailBar.direction=Scrollbar.Direction.BottomToTop; detailBar.handleRect=detailHandle.rectTransform;
        detailBar.targetGraphic=detailHandle; detailScroll.verticalScrollbar=detailBar;
        detailScroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
        Transform details=detailRect;
        var name=MakeText(info.transform,"Hero name",25,ink,TextAnchor.MiddleLeft,FontStyle.Bold); name.text=selected.name;
        Position(name.rectTransform,new Vector2(0,1),new Vector2(.52f,1),new Vector2(0,1),new Vector2(28,-48),new Vector2(-4,-6));
        var favorite=MakeButton(info.transform,favoriteHeroes.Contains(selected.id)?"★ FAVORITO":"☆ FAVORITAR",new Color(.19f,.27f,.25f),gold,11,()=>
        {
            NacarCollectionRules.ToggleFavorite(favoriteHeroes,selected.id);
            SaveGame(); RenderPage();
        });
        Position(favorite.GetComponent<RectTransform>(),new Vector2(.52f,1),new Vector2(1,1),new Vector2(1,1),new Vector2(0,-38),new Vector2(-28,-6));
        var summary=MakePanel(info.transform,"Combat attributes",new Color(.045f,.16f,.18f,.98f));
        Position(summary.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(28,-106),new Vector2(-28,-51));
        string[] statNames={"VIDA","ATAQUE","VELOCIDADE"};
        string[] statValues={HeroMaxHp(selected.id).ToString(),HeroAttack(selected.id).ToString(),HeroSpeed(selected.id).ToString()};
        for(int i=0;i<3;i++)
        {
            var stat=MakeText(summary.transform,"Attribute "+statNames[i],14,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
            stat.text=statNames[i]+"\n"+statValues[i];
            stat.resizeTextForBestFit=true; stat.resizeTextMinSize=10; stat.resizeTextMaxSize=14;
            Position(stat.rectTransform,new Vector2(i/3f,0),new Vector2((i+1)/3f,1),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        string[] tabs={"PERFIL","TÉCNICAS","EQUIPAMENTO"};
        for(int i=0;i<tabs.Length;i++)
        {
            int tab=i;
            var button=MakeButton(info.transform,tabs[i],crewDetailTab==i?new Color(.28f,.33f,.25f):new Color(.07f,.20f,.21f),
                crewDetailTab==i?gold:muted,11,()=>{crewDetailTab=tab;RenderPage();});
            Position(button.GetComponent<RectTransform>(),new Vector2(i/3f,1),new Vector2((i+1)/3f,1),new Vector2(.5f,1),
                new Vector2(i==0?28:2,-149),new Vector2(i==2?-28:-2,-111));
        }

        var heroTitle=MakeText(details,"Hero title",17,gold,TextAnchor.MiddleLeft,FontStyle.Normal); heroTitle.text=selected.title;
        Position(heroTitle.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-36),new Vector2(-10,-3));
        var rarity=MakeText(details,"Hero rarity",13,gold,TextAnchor.MiddleLeft,FontStyle.Bold); rarity.text=selected.rarity.ToUpper()+"  ·  "+selected.role.ToString().ToUpper()+"\n"+selected.affinity.ToUpper()+"  ·  "+selected.faction.ToUpper();
        Position(rarity.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-88),new Vector2(-10,-38));
        var bio=MakeText(details,"Bio",16,muted,TextAnchor.UpperLeft,FontStyle.Normal); bio.text=selected.biography+"\nTécnica: "+selected.skill+".\nPassiva: "+NacarPassiveRules.Description(selected.passive);
        bio.resizeTextForBestFit=true; bio.resizeTextMinSize=10; bio.resizeTextMaxSize=14;
        bio.verticalOverflow=VerticalWrapMode.Truncate;
        Position(bio.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-204),new Vector2(-10,-96));

        var stats=MakeText(details,"Stats",16,ink,TextAnchor.UpperLeft,FontStyle.Normal); stats.text="VIDA   "+HeroMaxHp(selected.id)+"     ATAQUE   "+HeroAttack(selected.id)+"     VEL.   "+HeroSpeed(selected.id)+"\nNÍVEL   "+levels[selected.id]+" / "+LevelCap(selected.id)+"      ·      XP   "+(levels[selected.id]>=LevelCap(selected.id)?"LIMITE":xp[selected.id]+" / 100")+"\nMATERIAIS   Núcleos "+echoCores+"   Bruma "+tideMist+"   Selos "+skillSeals;
        Position(stats.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-790),new Vector2(-10,-640));
        if(crewDetailTab!=0)
        {
            foreach(Transform child in details) child.gameObject.SetActive(false);
            if(crewDetailTab==1) RenderCrewSkills(details,selected);
            else RenderCrewEquipment(details,selected.id);
        }
        Canvas.ForceUpdateCanvases();
        detailScroll.StopMovement();
        detailRect.anchoredPosition=Vector2.zero;
        var progress=MakePanel(info.transform,"Progression summary",new Color(.045f,.15f,.17f,.98f));
        Position(progress.rectTransform,new Vector2(0,0),new Vector2(1,0),new Vector2(.5f,0),new Vector2(28,171),new Vector2(-28,219));
        string[] progressText={"RUMO "+ranks[selected.id]+"/6","ASC. "+ascensions[selected.id]+"/"+Math.Min(6,ranks[selected.id]),"TÉCN. "+skillRanks[selected.id]+"/5"};
        Color[] progressColors={gold,new Color(.49f,.78f,.87f),new Color(.77f,.64f,.92f)};
        for(int i=0;i<3;i++)
        {
            var item=MakeText(progress.transform,"Progress "+i,13,progressColors[i],TextAnchor.MiddleCenter,FontStyle.Bold);
            item.text=progressText[i]; item.resizeTextForBestFit=true; item.resizeTextMinSize=9; item.resizeTextMaxSize=13;
            Position(item.rectTransform,new Vector2(i/3f,0),new Vector2((i+1)/3f,1),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var train=MakeButton(info.transform,"TREINAR\n80 CONCHAS / VEZ",new Color(.13f,.38f,.36f),Color.white,13,()=>
        { pendingTraining=selected.id; trainingCount=1; RenderPage(); });
        train.interactable=NacarTrainingRules.Available(levels[selected.id],xp[selected.id],LevelCap(selected.id),shells)>0;
        Position(train.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(.5f,0),new Vector2(0,0),new Vector2(20,117),new Vector2(-4,165));
        var promote=MakeButton(info.transform,"PROMOVER\n"+(ranks[selected.id]<6? (ranks[selected.id]*2)+" NÚCLEOS · "+(ranks[selected.id]*60)+" C":"MÁXIMO"),new Color(.36f,.29f,.18f),Color.white,12,()=>{pendingPromotion=selected.id; RenderPage();});
        promote.interactable=ranks[selected.id]<NacarHeroProgression.MaxRank;
        Position(promote.GetComponent<RectTransform>(),new Vector2(.5f,0),new Vector2(1,0),new Vector2(0,0),new Vector2(4,117),new Vector2(-20,165));
        int nextAscension=ascensions[selected.id]+1;
        var ascend=MakeButton(info.transform,"ASCENDER\n"+nextAscension+" BRUMA · "+(nextAscension*70)+" C",new Color(.20f,.31f,.42f),Color.white,12,()=>{pendingAscension=selected.id;RenderPage();});
        ascend.interactable=ascensions[selected.id]<Math.Min(6,ranks[selected.id]);
        Position(ascend.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(.5f,0),new Vector2(0,0),new Vector2(20,65),new Vector2(-4,111));
        var skill=MakeButton(info.transform,skillRanks[selected.id]>=5?"TÉCNICA\nMÁXIMO":"TÉCNICA +\n"+(skillRanks[selected.id]*2)+" SELOS · "+(skillRanks[selected.id]*90)+" C",new Color(.33f,.25f,.39f),Color.white,12,()=>{pendingSkillUpgrade=selected.id; RenderPage();});
        skill.interactable=skillRanks[selected.id]<5;
        Position(skill.GetComponent<RectTransform>(),new Vector2(.5f,0),new Vector2(1,0),new Vector2(0,0),new Vector2(4,65),new Vector2(-20,111));
        var place=MakeButton(info.transform,crew.Contains(selected.id)?"REMOVER DA EQUIPE":"COMPARAR E ADICIONAR",new Color(.66f,.42f,.25f),Color.white,15,()=>
        {
            if(crew.Contains(selected.id)) ToggleCrew(selected.id);
            else { comparisonCandidate=selected.id; comparisonSlot=Math.Min(crew.Count,NacarFormationComparison.Capacity-1); RenderPage(); }
        });
        Position(place.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(1,0),new Vector2(.5f,0),new Vector2(20,12),new Vector2(-20,58));
        if(comparisonCandidate>=0 && comparisonCandidate!=selected.id) comparisonCandidate=-1;
        int factionCount=FactionCount(selected.id); int resonance=FactionResonancePercent(selected.id);
        var mlabel=MakeText(content,"Collection note",12,muted,TextAnchor.MiddleLeft,FontStyle.Normal); mlabel.text="RESSONÂNCIA  /  "+selected.faction.ToUpper()+"   ·   "+factionCount+" NA TRIPULAÇÃO   ·   "+(resonance>0?"+"+resonance+"% VIDA E ATAQUE":"ADICIONE 2 PARA +4%, 3 PARA +8%");
        Position(mlabel.rectTransform,new Vector2(.34f,.105f),new Vector2(.95f,.14f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        if(pendingAscension==selected.id) RenderAscension(selected.id);
        else if(pendingTraining==selected.id) RenderTraining(selected.id);
        else if(pendingSkillUpgrade==selected.id) RenderSkillUpgrade(selected.id);
        else if(pendingPromotion==selected.id) RenderPromotion(selected.id);
        else if(formationPresetsOpen) RenderFormationPresets();
        else if(comparisonCandidate==selected.id) RenderFormationComparison();
    }

    private void RenderCrewSkills(Transform parent,Hero hero)
    {
        var title=MakeText(parent,"Technique heading",19,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        title.text=hero.skill.ToUpper();
        Position(title.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-42),new Vector2(-10,-4));
        var effect=MakeText(parent,"Technique effect",16,ink,TextAnchor.UpperLeft,FontStyle.Normal);
        effect.text=SkillEffectPreview(hero.id,skillRanks[hero.id])+"\nNível da técnica  "+skillRanks[hero.id]+" / 5";
        Position(effect.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-145),new Vector2(-10,-48));
        var passive=MakeText(parent,"Passive heading",16,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        passive.text="PASSIVA";
        Position(passive.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-190),new Vector2(-10,-150));
        var description=MakeText(parent,"Passive description",15,muted,TextAnchor.UpperLeft,FontStyle.Normal);
        description.text=NacarPassiveRules.Description(hero.passive);
        Position(description.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-285),new Vector2(-10,-194));
        for(int grade=1;grade<=5;grade++)
        {
            int level=grade;
            var row=MakePanel(parent,"Technique level "+grade,new Color(.07f,.20f,.22f,.96f));
            Position(row.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-300-grade*66),new Vector2(-10,-304-(grade-1)*66));
            var text=MakeText(row.transform,"Technique rank",14,grade<=skillRanks[hero.id]?gold:muted,TextAnchor.MiddleLeft,FontStyle.Normal);
            text.text="NV. "+level+"  ·  "+SkillEffectPreview(hero.id,level);
            text.resizeTextForBestFit=true; text.resizeTextMinSize=10; text.resizeTextMaxSize=14;
            Stretch(text.rectTransform,8,0,8,0);
        }
    }

    private void RenderCrewEquipment(Transform parent,int heroId)
    {
        var heading=MakeText(parent,"Equipment heading",19,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        heading.text="RELIQUIAS EQUIPADAS";
        Position(heading.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-44),new Vector2(-10,-4));
        string[] slots={"Lente","Casco","Selo"};
        for(int i=0;i<slots.Length;i++)
        {
            string slot=slots[i];
            var relic=relics.FirstOrDefault(r=>r.equippedHero==heroId && r.slot==slot);
            var card=MakePanel(parent,"Equipment slot "+slot,new Color(.07f,.20f,.22f,.96f));
            Position(card.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-135-i*92),new Vector2(-10,-50-i*92));
            var label=MakeText(card.transform,"Equipment detail",15,relic==null?muted:RarityColor(relic.rarity),TextAnchor.MiddleLeft,FontStyle.Bold);
            label.text=slot.ToUpper()+"  ·  "+(relic==null?"VAZIO":relic.name+" +"+relic.upgrade+"\n"+relic.detail);
            label.resizeTextForBestFit=true; label.resizeTextMinSize=10; label.resizeTextMaxSize=15;
            Stretch(label.rectTransform,10,0,10,0);
        }
        int matching=EquipmentResonanceCount(heroId);
        var resonance=MakeText(parent,"Equipment resonance",15,gold,TextAnchor.UpperLeft,FontStyle.Normal);
        resonance.text="RESSONÂNCIA  "+matching+"/3\n2 peças da mesma raridade: +3% vida\n3 peças: +6% ataque";
        Position(resonance.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-440),new Vector2(-10,-332));
        var open=MakeButton(parent,"ABRIR ARSENAL  ›",new Color(.18f,.33f,.31f),gold,15,()=>ChangePage(Page.Armory));
        Position(open.GetComponent<RectTransform>(),new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(10,-500),new Vector2(-10,-446));
    }

    private void RenderTraining(int id)
    {
        int available=NacarTrainingRules.Available(levels[id],xp[id],LevelCap(id),shells);
        trainingCount=Mathf.Clamp(trainingCount,1,Mathf.Max(1,available));
        int level=levels[id],experience=xp[id];
        int gained=NacarTrainingRules.Apply(ref level,ref experience,LevelCap(id),shells,trainingCount);
        int wasted=NacarTrainingRules.WastedExperience(levels[id],xp[id],LevelCap(id),trainingCount);
        var veil=MakePanel(content,"Treino de rota",new Color(.008f,.025f,.03f,.98f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Treino de rota");
        Position(card.rectTransform,new Vector2(.20f,.18f),new Vector2(.80f,.86f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        void Label(string value,int size,Color color,float bottom,float top)
        {
            var label=MakeText(card.transform,"Treino",size,color,TextAnchor.MiddleCenter,FontStyle.Bold);
            label.text=value;
            Position(label.rectTransform,new Vector2(.07f,bottom),new Vector2(.93f,top),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        void Button(string value,float left,float right,float bottom,float top,Action action,bool enabled)
        {
            var button=MakeButton(card.transform,value,new Color(.15f,.30f,.30f),ink,15,action);
            Position(button.GetComponent<RectTransform>(),new Vector2(left,bottom),new Vector2(right,top),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            button.interactable=enabled;
        }
        Label("TREINO  ·  "+Roster[id].name.ToUpper(),24,ink,.79f,.96f);
        Label("NÍVEL  "+levels[id]+"  →  "+level+" / "+LevelCap(id)+"    ·    XP +"+gained+"\n"+
            (level>=LevelCap(id)?"LIMITE DO RUMO"+(wasted>0?" · "+wasted+" XP excedente":""): "XP FINAL  "+experience+" / 100"),18,gold,.50f,.76f);
        Button("−",.05f,.19f,.28f,.46f,()=>{trainingCount--;RenderPage();},trainingCount>1);
        Label(trainingCount+" TREINOS  ·  "+(trainingCount*NacarTrainingRules.Cost)+" C",15,ink,.28f,.46f);
        Button("+",.66f,.77f,.28f,.46f,()=>{trainingCount++;RenderPage();},trainingCount<available);
        Button("MÁX.",.79f,.95f,.28f,.46f,()=>{trainingCount=available;RenderPage();},available>trainingCount);
        Button("CANCELAR",.09f,.47f,.07f,.23f,()=>{pendingTraining=-1;RenderPage();},true);
        Button("CONFIRMAR",.53f,.91f,.07f,.23f,()=>{int count=trainingCount;pendingTraining=-1;TrainHero(id,count);},available>0);
    }

    private void RenderFormationComparison()
    {
        int candidate=comparisonCandidate;
        var projected=NacarFormationComparison.Replace(crew,candidate,comparisonSlot,owned);
        if(projected==null) { comparisonCandidate=-1; return; }
        var veil=MakePanel(content,"Comparação de formação",new Color(.008f,.025f,.03f,.97f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Comparar formação");
        Position(card.rectTransform,new Vector2(.15f,.12f),new Vector2(.85f,.90f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Título da comparação",26,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="Incluir "+Roster[candidate].name+" na formação";
        Position(title.rectTransform,new Vector2(.05f,.86f),new Vector2(.95f,.97f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        for(int slot=0;slot<crew.Count;slot++)
        {
            int index=slot;
            var button=MakeButton(card.transform,"VAGA "+(slot+1)+"\n"+Roster[crew[slot]].name,
                comparisonSlot==slot?new Color(.45f,.32f,.19f):new Color(.09f,.22f,.23f),ink,15,
                ()=>{comparisonSlot=index; RenderPage();});
            float x=.06f+slot*.30f;
            Position(button.GetComponent<RectTransform>(),new Vector2(x,.70f),new Vector2(x+.28f,.84f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        if(crew.Count<NacarFormationComparison.Capacity)
        {
            int index=crew.Count; float x=.06f+index*.30f;
            var empty=MakeButton(card.transform,"VAGA "+(index+1)+"\nLIVRE",comparisonSlot==index?new Color(.45f,.32f,.19f):new Color(.09f,.22f,.23f),ink,15,
                ()=>{comparisonSlot=index; RenderPage();});
            Position(empty.GetComponent<RectTransform>(),new Vector2(x,.70f),new Vector2(x+.28f,.84f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        string Describe(int id,ICollection<int> formation)
        {
            int newFaction=NacarFormationComparison.FactionBonus(id,formation,n=>Roster[n].faction);
            int baseHp=Roster[id].hp+NacarHeroProgression.HealthGrowth(levels[id],ranks[id],ascensions[id])+RelicHealthBonus()+HeroRelicHealthBonus(id);
            int baseAtk=Roster[id].attack+NacarHeroProgression.AttackGrowth(levels[id],ranks[id],ascensions[id])+RelicAttackBonus()+HeroRelicAttackBonus(id);
            int count=EquipmentResonanceCount(id);
            int hp=NacarEquipmentRules.WithBonus(baseHp,newFaction,NacarEquipmentRules.VitalityResonance(count));
            int atk=NacarEquipmentRules.WithBonus(baseAtk,newFaction,NacarEquipmentRules.AttackResonance(count));
            int delta=newFaction-FactionResonancePercent(id);
            return hp+"   ·   "+atk+"   ·   "+HeroSpeed(id)+"   ·   +"+newFaction+"%"+
                (delta!=0?" ("+(delta>0?"+":"")+delta+" p.p.)":"");
        }
        var heading=MakeText(card.transform,"Resumo da troca",16,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        heading.text=comparisonSlot<crew.Count?"FORMAÇÃO RESULTANTE  ·  SAI "+Roster[crew[comparisonSlot]].name.ToUpper():"FORMAÇÃO RESULTANTE  ·  VAGA LIVRE";
        Position(heading.rectTransform,new Vector2(.08f,.59f),new Vector2(.92f,.68f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        for(int i=0;i<projected.Count;i++)
        {
            int id=projected[i]; float top=.58f-i*.105f;
            var row=MakePanel(card.transform,"Navegante projetado",new Color(.07f,.18f,.19f,.96f));
            Position(row.rectTransform,new Vector2(.08f,top-.095f),new Vector2(.92f,top),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var who=MakeText(row.transform,"Nome projetado",16,id==candidate?gold:ink,TextAnchor.MiddleLeft,FontStyle.Bold);
            who.text=Roster[id].name+(id==candidate?"  ·  ENTRA":"");
            Position(who.rectTransform,new Vector2(.03f,0),new Vector2(.40f,1),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var values=MakeText(row.transform,"Vida ataque velocidade facção",15,ink,TextAnchor.MiddleRight,FontStyle.Normal);
            values.text=Describe(id,projected); values.resizeTextForBestFit=true; values.resizeTextMinSize=10; values.resizeTextMaxSize=15;
            Position(values.rectTransform,new Vector2(.40f,0),new Vector2(.97f,1),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var legend=MakeText(card.transform,"Legenda dos atributos",12,muted,TextAnchor.MiddleRight,FontStyle.Normal);
        legend.text="VIDA  ·  ATAQUE  ·  VELOCIDADE  ·  FACÇÃO";
        Position(legend.rectTransform,new Vector2(.08f,.23f),new Vector2(.92f,.28f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(card.transform,"CONFIRMAR FORMAÇÃO",new Color(.55f,.34f,.20f),ink,15,()=>
        {
            var valid=NacarFormationComparison.Replace(crew,candidate,comparisonSlot,owned);
            if(valid==null) return;
            crew.Clear(); crew.AddRange(valid); comparisonCandidate=-1; CreateHubCrewDisplay(); SaveGame();
            notice="Formação atualizada com "+Roster[candidate].name+"."; RenderPage();
        });
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.08f,.07f),new Vector2(.49f,.20f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var cancel=MakeButton(card.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,15,()=>{comparisonCandidate=-1;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.51f,.07f),new Vector2(.92f,.20f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderFormationPresets()
    {
        var veil=MakePanel(uiSafeRoot,"Formation presets",new Color(.008f,.025f,.03f,.96f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Saved formations");
        Position(card.rectTransform,new Vector2(.19f,.14f),new Vector2(.81f,.86f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Formation title",28,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="Formações salvas";
        Position(title.rectTransform,new Vector2(.06f,.85f),new Vector2(.94f,.97f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        for(int i=0;i<formationPresets.Length;i++)
        {
            int slot=i;
            float top=.82f-i*.22f;
            var row=MakePanel(card.transform,"Formation slot",new Color(.055f,.16f,.17f,.96f));
            Position(row.rectTransform,new Vector2(.06f,top-.19f),new Vector2(.94f,top),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var label=MakeText(row.transform,"Formation members",16,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
            label.text="FORMAÇÃO "+(i+1)+"\n"+(formationPresets[i].Count==0?"Vazia":string.Join(" · ",formationPresets[i].Select(id=>Roster[id].name).ToArray()));
            Position(label.rectTransform,new Vector2(.03f,.05f),new Vector2(.58f,.95f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var save=MakeButton(row.transform,"SALVAR",new Color(.17f,.34f,.32f),ink,13,()=>{
                formationPresets[slot]=NacarFormationPresets.Validate(crew,owned);
                SaveGame(); notice="Formação "+(slot+1)+" salva."; RenderPage(); });
            Position(save.GetComponent<RectTransform>(),new Vector2(.59f,.20f),new Vector2(.78f,.80f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var load=MakeButton(row.transform,"USAR",new Color(.55f,.36f,.22f),ink,13,()=>{
                var valid=NacarFormationPresets.Validate(formationPresets[slot],owned);
                if(valid.Count==0) return;
                crew.Clear(); crew.AddRange(valid); CreateHubCrewDisplay();
                SaveGame(); notice="Formação "+(slot+1)+" equipada."; formationPresetsOpen=false; RenderPage(); });
            load.interactable=formationPresets[i].Count>0;
            Position(load.GetComponent<RectTransform>(),new Vector2(.80f,.20f),new Vector2(.98f,.80f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var close=MakeButton(card.transform,"FECHAR",new Color(.10f,.21f,.23f),ink,15,()=>{formationPresetsOpen=false;RenderPage();});
        Position(close.GetComponent<RectTransform>(),new Vector2(.34f,.05f),new Vector2(.66f,.15f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderPromotion(int id)
    {
        int rank=ranks[id], cap=LevelCap(id);
        var veil=MakePanel(content,"Promotion confirmation",new Color(.01f,.025f,.03f,.98f));
        Stretch(veil.rectTransform,0,0,0,0);
        var title=MakeText(veil.transform,"Promotion title",30,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text=Roster[id].name+"  ·  Rumo "+rank+" → "+(rank+1);
        Position(title.rectTransform,new Vector2(.1f,.76f),new Vector2(.9f,.88f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var detail=MakeText(veil.transform,"Promotion details",20,gold,TextAnchor.MiddleCenter,FontStyle.Normal);
        int hpGain=NacarHeroProgression.HealthGrowth(1,rank+1,ascensions[id])-NacarHeroProgression.HealthGrowth(cap,rank,ascensions[id]);
        int attackGain=NacarHeroProgression.AttackGrowth(1,rank+1,ascensions[id])-NacarHeroProgression.AttackGrowth(cap,rank,ascensions[id]);
        detail.text="NÍVEL  "+levels[id]+" / "+cap+" → 1 / "+NacarHeroProgression.LevelCap(rank+1)+
            "\n\nATRIBUTOS-BASE  ·  VIDA +"+hpGain+"  ·  ATAQUE +"+attackGain+
            "\n\nCUSTO  ·  "+(rank*2)+" Núcleos e "+(rank*60)+" Conchas"+
            "\nSALDO  ·  "+echoCores+" Núcleos e "+shells+" Conchas"+
            (levels[id]<cap?"\n\nAlcance o nível máximo do Rumo para promover.":"");
        Position(detail.rectTransform,new Vector2(.12f,.29f),new Vector2(.88f,.75f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(veil.transform,"PROMOVER",new Color(.36f,.29f,.18f),ink,16,()=>{pendingPromotion=-1; PromoteHero(id);});
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.2f,.10f),new Vector2(.48f,.21f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        confirm.interactable=rank<NacarHeroProgression.MaxRank && levels[id]>=cap && echoCores>=rank*2 && shells>=rank*60;
        var cancel=MakeButton(veil.transform,"CANCELAR",new Color(.10f,.18f,.20f),ink,16,()=>{pendingPromotion=-1; RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.52f,.10f),new Vector2(.8f,.21f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderAscension(int id)
    {
        int current=ascensions[id], next=current+1, cost=next*70;
        bool unlocked=next<=Math.Min(6,ranks[id]) && levels[id]>=5;
        var veil=MakePanel(content,"Confirmação de ascensão",new Color(.01f,.025f,.03f,.98f));
        Stretch(veil.rectTransform,0,0,0,0);
        var title=MakeText(veil.transform,"Título da ascensão",28,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text=Roster[id].name+" · Ascensão "+current+" → "+next;
        Position(title.rectTransform,new Vector2(.10f,.76f),new Vector2(.90f,.90f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        int faction=FactionResonancePercent(id), matching=EquipmentResonanceCount(id);
        int baseHp=Roster[id].hp+NacarHeroProgression.HealthGrowth(levels[id],ranks[id],next)+RelicHealthBonus()+HeroRelicHealthBonus(id);
        int baseAtk=Roster[id].attack+NacarHeroProgression.AttackGrowth(levels[id],ranks[id],next)+RelicAttackBonus()+HeroRelicAttackBonus(id);
        int hp=NacarEquipmentRules.WithBonus(baseHp,faction,NacarEquipmentRules.VitalityResonance(matching));
        int atk=NacarEquipmentRules.WithBonus(baseAtk,faction,NacarEquipmentRules.AttackResonance(matching));
        var stats=MakeText(veil.transform,"Atributos após ascensão",21,gold,TextAnchor.MiddleCenter,FontStyle.Normal);
        stats.text="VIDA  "+HeroMaxHp(id)+" → "+hp+"     ·     ATAQUE  "+HeroAttack(id)+" → "+atk;
        Position(stats.rectTransform,new Vector2(.10f,.55f),new Vector2(.90f,.74f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var costLabel=MakeText(veil.transform,"Custo da ascensão",17,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        costLabel.text="CUSTO  ·  "+next+" Brumas e "+cost+" Conchas\nSALDO  ·  "+tideMist+" Brumas e "+shells+" Conchas"+
            (levels[id]<5?"\nRequer nível 5.":"");
        Position(costLabel.rectTransform,new Vector2(.12f,.31f),new Vector2(.88f,.54f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(veil.transform,"ASCENDER",new Color(.20f,.31f,.42f),ink,16,()=>{pendingAscension=-1;AscendHero(id);});
        confirm.interactable=unlocked && tideMist>=next && shells>=cost;
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.20f,.10f),new Vector2(.48f,.22f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var cancel=MakeButton(veil.transform,"CANCELAR",new Color(.10f,.18f,.20f),ink,16,()=>{pendingAscension=-1;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.52f,.10f),new Vector2(.80f,.22f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderSkillUpgrade(int id)
    {
        int grade=skillRanks[id];
        var veil=MakePanel(content,"Technique upgrade",new Color(.01f,.025f,.03f,.98f));
        Stretch(veil.rectTransform,0,0,0,0);
        var title=MakeText(veil.transform,"Upgrade title",30,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text=Roster[id].skill+"  ·  Grau "+grade+" → "+(grade+1);
        Position(title.rectTransform,new Vector2(.10f,.75f),new Vector2(.90f,.88f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var effect=MakeText(veil.transform,"Upgrade comparison",20,gold,TextAnchor.MiddleCenter,FontStyle.Normal);
        effect.text="ATUAL\n"+SkillEffectPreview(id,grade)+"\n\nPRÓXIMO GRAU\n"+SkillEffectPreview(id,grade+1);
        Position(effect.rectTransform,new Vector2(.12f,.38f),new Vector2(.88f,.74f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var cost=MakeText(veil.transform,"Upgrade cost",16,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        cost.text="CUSTO  ·  "+(grade*2)+" Selos e "+(grade*90)+" Conchas\nSALDO  ·  "+skillSeals+" Selos e "+shells+" Conchas";
        Position(cost.rectTransform,new Vector2(.15f,.22f),new Vector2(.85f,.37f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(veil.transform,"APRIMORAR",new Color(.33f,.25f,.39f),ink,16,()=>{pendingSkillUpgrade=-1; ImproveSkill(id);});
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.20f,.09f),new Vector2(.48f,.20f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        confirm.interactable=grade<5 && skillSeals>=grade*2 && shells>=grade*90;
        var cancel=MakeButton(veil.transform,"CANCELAR",new Color(.10f,.18f,.20f),ink,16,()=>{pendingSkillUpgrade=-1; RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.52f,.09f),new Vector2(.80f,.20f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderProgressionTracks(Transform parent,int id)
    {
        int cap=LevelCap(id);
        int ascensionCap=Math.Min(6,ranks[id]);
        MakeProgressionTrack(parent,0f,1f,214,"RUMO  "+ranks[id]+" / 6","NÍVEL "+levels[id]+" / "+cap,levels[id]-1,Math.Max(1,cap-1),new Color(.83f,.69f,.40f));
        MakeProgressionTrack(parent,0f,1f,354,"ASCENSÃO  "+ascensions[id]+" / "+ascensionCap,levels[id]>=5?"ATRIBUTOS-BASE ↑":"DESBLOQUEIA NO NV. 5",ascensions[id],Math.Max(1,ascensionCap),new Color(.35f,.66f,.78f));
        MakeProgressionTrack(parent,0f,1f,494,"TÉCNICA  "+skillRanks[id]+" / 5","EFEITO POR GRAU",skillRanks[id]-1,4,new Color(.65f,.49f,.79f));
    }

    private float SkillDamageMultiplier(Hero hero)
    {
        switch(hero.skillProfile)
        {
            case "sweep": return 1.25f;
            case "double-strike": return .82f;
            case "drag-strike": return 1.22f;
            case "tempo-strike": case "ward-strike": return 1.55f;
            case "recoil-strike": return 1.72f;
            case "fracture-strike": return 2.35f;
            case "mark-strike": return 1.7f;
            case "heavy-strike": return 2.15f;
            case "resonance-strike": return 1.75f;
            default: return 1.85f;
        }
    }

    private string SkillEffectPreview(int id,int grade)
    {
        int cooldown=NacarTechniqueRules.Cooldown(NacarTechniqueRules.BaseCooldown(Roster[id].skillProfile),grade);
        return SkillEffectDescription(id,grade)+"\nRecarga · "+cooldown+" turno(s) do navegante";
    }

    private string SkillEffectDescription(int id,int grade)
    {
        Hero hero=Roster[id];
        int step=Mathf.Clamp(grade,1,5)-1;
        if(hero.role==Role.Guardiao) return "Barreira " +NacarPassiveRules.Ward(hero.passive,24+step*6+hero.barrierBonus)+" por aliado · limite de 60% da vida"+
            (hero.skillProfile=="salt-ward"?" · −1 recarga dos outros aliados":"");
        if(hero.skillProfile=="heal-single") return "Cura "+(38+step*5)+" em 1 aliado";
        if(hero.skillProfile=="heal-team") return "Cura "+(26+step*5)+" por aliado";
        if(hero.skillProfile=="relay-heal") return "Cura "+(18+step*4)+" por aliado · +24 Ritmo";
        if(hero.skillProfile=="revive-heal") return "Reanima 1 aliado com "+(20+step*2.5f).ToString("0.#")+"% de vida · 1 vez por expedição. Sem resgate, cura 1 aliado.";
        int baseDamage=Mathf.Max(8,HeroAttack(id)+step*2);
        int damage=Mathf.RoundToInt(baseDamage*SkillDamageMultiplier(hero));
        string extra=hero.skillProfile=="ward-strike"?" · barreira "+(16+step*4):hero.skillProfile=="tempo-strike"?" · +"+(20+step*3)+" Ritmo":hero.skillProfile=="recoil-strike"?" · dreno "+Mathf.RoundToInt(28+step*2.5f)+"%":hero.skillProfile=="double-strike"?" × 2":hero.skillProfile=="sweep"?" por alvo":"";
        return "Dano base "+damage+extra;
    }

    private void MakeProgressionTrack(Transform parent,float left,float right,float top,string heading,string detail,int current,int total,Color accent)
    {
        var card=MakePanel(parent,"Progression track",new Color(.055f,.16f,.18f,.94f));
        Position(card.rectTransform,new Vector2(left,1),new Vector2(right,1),new Vector2(0,1),new Vector2(8,-top-135),new Vector2(-8,-top));
        var title=MakeText(card.transform,"Track title",13,accent,TextAnchor.MiddleLeft,FontStyle.Bold); title.text=heading;
        Position(title.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(12,-42),new Vector2(-8,-10));
        var sub=MakeText(card.transform,"Track detail",11,muted,TextAnchor.MiddleLeft,FontStyle.Normal); sub.text=detail;
        Position(sub.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(12,-69),new Vector2(-8,-43));
        var back=MakePanel(card.transform,"Track meter background",new Color(.015f,.055f,.06f,.96f));
        Position(back.rectTransform,new Vector2(0,0),new Vector2(1,0),new Vector2(0,0),new Vector2(12,15),new Vector2(-12,24));
        var fill=MakePanel(back.transform,"Track meter fill",accent);
        float amount=total<=0?1f:Mathf.Clamp01((float)current/total);
        Position(fill.rectTransform,new Vector2(0,0),new Vector2(amount,1),new Vector2(0,.5f),Vector2.zero,new Vector2(0,0));
    }

    private void RenderSelectedHero(Hero hero,Vector2 min,Vector2 max)
    {
        var back=MakePanel(content,"Character showcase",new Color(.035f,.13f,.15f,.97f));
        Position(back.rectTransform,min,max,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var scenery=Resources.Load<Texture2D>("Environments/terraces-vigil-v01");
        if(scenery!=null)
        {
            var sceneObject=new GameObject("Showcase scenery",typeof(RectTransform),typeof(RawImage));
            sceneObject.transform.SetParent(back.transform,false);
            var scene=sceneObject.GetComponent<RawImage>(); scene.texture=scenery; scene.raycastTarget=false;
            scene.uvRect=new Rect(.28f,0,.44f,1); scene.color=new Color(.62f,.76f,.78f,.72f);
            Stretch(scene.rectTransform,0,0,0,0);
        }
        var border=MakePanel(back.transform,"Showcase upper band",new Color(.025f,.09f,.11f,.89f));
        border.raycastTarget=false;
        Position(border.rectTransform,new Vector2(0,.90f),Vector2.one,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var heading=MakeText(border.transform,"Showcase name",23,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        heading.text=hero.name.ToUpper(); Stretch(heading.rectTransform,14,0,8,0);
        bool illustrated=AddHeroShowcase(back.transform,hero,new Vector2(.02f,.10f),new Vector2(.98f,.90f));
        if(!illustrated && hero.id==0) illustrated=AddNemiKeyArt(back.transform,new Vector2(.02f,.10f),new Vector2(.98f,.90f));
        if(!illustrated) illustrated=AddFullBodyIllustration(back.transform,hero,new Vector2(.02f,.10f),new Vector2(.98f,.90f));
        if(!illustrated) illustrated=AddPortrait(back.transform,hero,new Vector2(.25f,.17f),new Vector2(.75f,.85f));
        if(!illustrated)
        {
            var initial=MakeText(back.transform,"Hero mark",74,hero.color,TextAnchor.MiddleCenter,FontStyle.Bold);
            initial.text=hero.name.Substring(0,1); Stretch(initial.rectTransform,18,40,18,40);
        }
        var band=MakePanel(back.transform,"Showcase identity",new Color(.025f,.09f,.11f,.94f));
        Position(band.rectTransform,Vector2.zero,new Vector2(1,.10f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var accent=MakePanel(band.transform,"Rarity accent",RarityColor(hero.rarity));
        Position(accent.rectTransform,Vector2.zero,new Vector2(.018f,1),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var label=MakeText(band.transform,"Hero identity",15,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        label.text=hero.rarity.ToUpper()+"  ·  "+hero.affinity.ToUpper()+"  /  NV. "+levels[hero.id];
        label.resizeTextForBestFit=true; label.resizeTextMinSize=11; label.resizeTextMaxSize=15;
        Stretch(label.rectTransform,8,0,8,0);
    }

    private bool AddHeroShowcase(Transform parent,Hero hero,Vector2 min,Vector2 max,bool showHint=true)
    {
        if(showcaseWorld==null || showcaseHero!=hero.id)
        {
        ReleaseShowcase();
        var prefab=hero.id==0?LoadRepresentativeModel():
            string.IsNullOrWhiteSpace(hero.riggedModelResource)?null:Resources.Load<GameObject>(hero.riggedModelResource);
        if(prefab==null) return false;
        showcaseWorld=new GameObject("Character studio");
        showcaseWorld.transform.position=new Vector3(1000,0,0);
        var model=Instantiate(prefab,showcaseWorld.transform,false);
        model.transform.localPosition=Vector3.zero;
        model.transform.localRotation=Quaternion.identity;
        if(hero.id==0) ApplyRepresentativeSurface(model.transform,hero.color,false);
        else NacarCharacterSurfaces.Apply(model.transform);
        foreach(var child in model.GetComponentsInChildren<Transform>(true)) child.gameObject.layer=ShowcaseLayer;
        foreach(var animator in model.GetComponentsInChildren<Animator>(true)) animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        var renderers=model.GetComponentsInChildren<Renderer>(true);
        if(renderers.Length==0) { ReleaseShowcase(); return false; }
        Bounds bounds=renderers[0].bounds;
        foreach(var renderer in renderers) bounds.Encapsulate(renderer.bounds);
        var cameraObject=new GameObject("Character studio camera",typeof(Camera));
        cameraObject.transform.SetParent(showcaseWorld.transform,false);
        showcaseCamera=cameraObject.GetComponent<Camera>();
        showcaseCamera.clearFlags=CameraClearFlags.SolidColor;
        showcaseCamera.backgroundColor=Color.clear;
        showcaseCamera.cullingMask=1<<ShowcaseLayer;
        showcaseCamera.orthographic=true;
        showcaseCamera.orthographicSize=Mathf.Max(bounds.extents.y*1.14f,bounds.extents.x*1.5f);
        showcaseCamera.aspect=.75f;
        showcaseCamera.nearClipPlane=.1f; showcaseCamera.farClipPlane=50f;
        // Imported navigator rigs face +Z in Unity. Start on the face and
        // let the player orbit around to inspect the mantle and equipment.
        Vector3 view=new Vector3(2.2f,.55f,7f).normalized;
        cameraObject.transform.position=bounds.center+view*10f;
        cameraObject.transform.LookAt(bounds.center);
        showcaseTexture=new RenderTexture(480,640,24,RenderTextureFormat.ARGB32){name="Nácar character studio"};
        showcaseTexture.Create(); showcaseCamera.targetTexture=showcaseTexture;
        if(gameCamera!=null) gameCamera.cullingMask &= ~(1<<ShowcaseLayer);
        void StudioLight(string name,Vector3 offset,Color color,float intensity)
        {
            var go=new GameObject(name,typeof(Light)); go.transform.SetParent(showcaseWorld.transform,false);
            go.transform.position=bounds.center+offset;
            var light=go.GetComponent<Light>(); light.type=LightType.Point; light.range=15f;
            light.color=color; light.intensity=intensity; light.cullingMask=1<<ShowcaseLayer;
            go.layer=ShowcaseLayer;
        }
        StudioLight("Key",new Vector3(2,3,4),new Color(1f,.88f,.76f),2.8f);
        StudioLight("Fill",new Vector3(-3,2,3),new Color(.75f,.85f,1f),1.8f);
        StudioLight("Rim",new Vector3(1,2,-3),hero.color,2.1f);
        showcaseHero=hero.id;
        var orbit=cameraObject.AddComponent<NacarShowcaseOrbit>();
        orbit.Initialize(bounds.center,view,10f);
        if(!Application.isPlaying) { showcaseCamera.Render(); orbit.MarkRendered(); }
        }
        // AspectRatioFitter drives its own anchors. Constrain it to a slot
        // first so it cannot expand across the surrounding detail panel.
        var slot=new GameObject("Character studio slot",typeof(RectTransform));
        slot.transform.SetParent(parent,false);
        Position(slot.GetComponent<RectTransform>(),min,max,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var frame=new GameObject("Live character",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));
        frame.transform.SetParent(slot.transform,false);
        var image=frame.GetComponent<RawImage>(); image.texture=showcaseTexture; image.raycastTarget=true;
        var drag=frame.AddComponent<NacarShowcaseDrag>(); drag.orbit=showcaseCamera.GetComponent<NacarShowcaseOrbit>();
        Position(image.rectTransform,Vector2.zero,Vector2.one,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var fit=frame.GetComponent<AspectRatioFitter>(); fit.aspectMode=AspectRatioFitter.AspectMode.FitInParent; fit.aspectRatio=.75f;
        if(showHint)
        {
            var hint=MakeText(parent,"Rotate character hint",11,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
            hint.text="ARRASTE PARA GIRAR"; hint.raycastTarget=false;
            Position(hint.rectTransform,new Vector2(.1f,.105f),new Vector2(.9f,.155f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        return true;
    }

    private void ReleaseShowcase()
    {
        if(showcaseCamera!=null) { showcaseCamera.enabled=false; showcaseCamera.targetTexture=null; }
        if(showcaseWorld!=null)
        {
            showcaseWorld.SetActive(false);
            if(Application.isPlaying) Destroy(showcaseWorld); else DestroyImmediate(showcaseWorld);
        }
        if(showcaseTexture!=null)
        {
            showcaseTexture.Release();
            if(Application.isPlaying) Destroy(showcaseTexture); else DestroyImmediate(showcaseTexture);
        }
        showcaseWorld=null; showcaseTexture=null; showcaseCamera=null; showcaseHero=-1;
    }

    private bool AddNemiKeyArt(Transform parent,Vector2 anchorMin,Vector2 anchorMax)
    {
        Texture2D texture=Resources.Load<Texture2D>("Characters/nemi-tide-cartographer-keyart-v02");
        if(texture==null) return false;
        var frame=new GameObject("Key art frame - Nemi",typeof(RectTransform));
        frame.transform.SetParent(parent,false);
        Position(frame.GetComponent<RectTransform>(),anchorMin,anchorMax,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var go=new GameObject("Key art - Nemi",typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));
        go.transform.SetParent(frame.transform,false);
        var image=go.GetComponent<RawImage>(); image.texture=texture; image.color=Color.white; image.raycastTarget=false;
        Stretch(image.rectTransform,0,0,0,0);
        var fitter=go.GetComponent<AspectRatioFitter>();
        fitter.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
        fitter.aspectRatio=texture.width/(float)texture.height;
        return true;
    }

    private bool AddFullBodyIllustration(Transform parent,Hero hero,Vector2 anchorMin,Vector2 anchorMax)
    {
        Texture2D texture=LoadHeroBattleArt(hero.id);
        if(texture==null) return false;
        var frame=new GameObject("Full body frame - "+hero.name,typeof(RectTransform));
        frame.transform.SetParent(parent,false);
        Position(frame.GetComponent<RectTransform>(),anchorMin,anchorMax,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var go=new GameObject("Full body - "+hero.name,typeof(RectTransform),typeof(RawImage),typeof(AspectRatioFitter));
        go.transform.SetParent(frame.transform,false);
        var image=go.GetComponent<RawImage>(); image.texture=texture; image.color=Color.white; image.raycastTarget=false;
        Stretch(image.rectTransform,0,0,0,0);
        var fitter=go.GetComponent<AspectRatioFitter>();
        fitter.aspectMode=AspectRatioFitter.AspectMode.FitInParent;
        fitter.aspectRatio=texture.width/(float)texture.height;
        return true;
    }

    private bool AddPortrait(Transform parent,Hero hero,Vector2 anchorMin,Vector2 anchorMax)
    {
        Texture2D texture;
        if(!heroPortraits.TryGetValue(hero.id,out texture))
        {
            texture=string.IsNullOrEmpty(hero.portraitResource)?null:Resources.Load<Texture2D>(hero.portraitResource);
            heroPortraits[hero.id]=texture;
        }
        if(texture==null) return false;
        var go=new GameObject("Portrait - "+hero.name,typeof(RectTransform),typeof(NacarPortraitImage));
        go.transform.SetParent(parent,false);
        var image=go.GetComponent<NacarPortraitImage>(); image.SetPortrait(texture); image.color=Color.white; image.raycastTarget=false;
        Position(image.rectTransform,anchorMin,anchorMax,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        return true;
    }

    private void RenderSummon()
    {
        var left=MakeFramedPanel(content,"Summon panel");
        Position(left.rectTransform,new Vector2(.04f,.18f),new Vector2(.39f,.86f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var eyebrow=MakeText(left.transform,"Summon eyebrow",12,gold,TextAnchor.MiddleLeft,FontStyle.Bold); eyebrow.text="BÚSSOLA DO MERIDIANO  /  RECRUTAMENTO";
        Position(eyebrow.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(72,-100),new Vector2(-72,-70));
        var heading=MakeText(left.transform,"Summon title",32,ink,TextAnchor.MiddleLeft,FontStyle.Bold); heading.text="Convocar tripulação";
        Position(heading.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(72,-132),new Vector2(-72,-90));
        var sub=MakeText(left.transform,"Summon description",16,muted,TextAnchor.UpperLeft,FontStyle.Normal); sub.text="A bússola de nácar encontra navegantes perdidos nas correntes do céu.";
        Position(sub.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(72,-188),new Vector2(-72,-138));
        var odds=MakeText(left.transform,"Summon odds",15,ink,TextAnchor.UpperLeft,FontStyle.Normal);
        var chanceLines=rarityRates.Select((rate,index)=>new {rate,index}).GroupBy(item=>item.index/2).Select(row=>string.Join("     ",row.Select(item=>item.rate.chance.ToString("0.##%",CultureInfo.GetCultureInfo("pt-BR"))+"  ·  "+item.rate.name)));
        string guaranteeRarities=GuaranteeRarityLabel;
        odds.text="CHANCES DE PERSONAGEM\n"+string.Join("\n",chanceLines)+"\n\nA cada 10 chamadas: "+(string.IsNullOrEmpty(guaranteeRarities)?"sem garantia de raridade alta":guaranteeRarities+" garantida")+".\nInéditos priorizados na raridade sorteada.\n\nCAIXA DE RELÍQUIAS\nMesmas chances. Lente, Casco ou Selo;\nbônus para quem equipa.";
        Position(odds.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(22,-364),new Vector2(-20,-174));
        var summon=MakeButton(left.transform,"CONVOCAR   ·   "+NacarSummonRules.SingleCost+" CONCHAS",new Color(.68f,.43f,.24f),Color.white,17,()=>RequestSummon(0));
        Position(summon.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(1,0),new Vector2(.5f,0),new Vector2(72,16),new Vector2(-72,76));
        var itemPack=MakeButton(left.transform,"CAIXA DE RELÍQUIAS   ·   "+NacarSummonRules.RelicCost+" CONCHAS",new Color(.11f,.32f,.34f),ink,14,()=>RequestSummon(2));
        Position(itemPack.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(1,0),new Vector2(.5f,0),new Vector2(22,86),new Vector2(-22,138));
        var bundle=MakeButton(content,NacarSummonRules.BundleSize+" ROTAS   ·   "+NacarSummonRules.BundleCost.ToString("N0",CultureInfo.GetCultureInfo("pt-BR"))+" CONCHAS   /   −"+
            (1f-(float)NacarSummonRules.BundleCost/(NacarSummonRules.SingleCost*NacarSummonRules.BundleSize)).ToString("P0",CultureInfo.GetCultureInfo("pt-BR")),new Color(.63f,.39f,.24f),Color.white,16,()=>RequestSummon(1));
        Position(bundle.GetComponent<RectTransform>(),new Vector2(.52f,.30f),new Vector2(.95f,.37f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var pearlPack=MakeButton(content,"GARANTIR "+GuaranteeRarityLabel+"   ·   "+NacarSummonRules.PearlCost+" PÉROLAS",new Color(.34f,.25f,.44f),Color.white,14,()=>RequestSummon(3));
        Position(pearlPack.GetComponent<RectTransform>(),new Vector2(.52f,.22f),new Vector2(.95f,.29f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        RenderAltar();
        int callsUntilGuarantee=NacarSummonRules.CallsUntilGuarantee(summons);
        var small=MakeText(content,"Summon guarantee counter",12,gold,TextAnchor.MiddleRight,FontStyle.Bold);
        small.text="PRÓXIMA GARANTIA "+GuaranteeRarityLabel+" EM "+callsUntilGuarantee+" "+(callsUntilGuarantee==1?"CHAMADA":"CHAMADAS")+"   ·   CONTADOR "+(summons%10)+" / 10";
        Position(small.rectTransform,new Vector2(.48f,.17f),new Vector2(.95f,.21f),new Vector2(1,.5f),Vector2.zero,Vector2.zero);
        var purchaseNote=MakeText(content,"Purchase note",10,muted,TextAnchor.MiddleRight,FontStyle.Normal); purchaseNote.text="Protótipo: compras reais desativadas; moedas vêm de batalhas.";
        Position(purchaseNote.rectTransform,new Vector2(.48f,.13f),new Vector2(.95f,.17f),new Vector2(1,.5f),Vector2.zero,Vector2.zero);
        var shop=MakeButton(content,"LOJA DAS CORRENTES  ›",new Color(.20f,.22f,.34f),gold,13,()=>ChangePage(Page.Shop));
        Position(shop.GetComponent<RectTransform>(),new Vector2(.52f,.055f),new Vector2(.95f,.12f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var details=MakeButton(left.transform,"VER CHANCES E ELENCO",new Color(.10f,.23f,.26f),gold,12,()=>{summonRelicOdds=false;summonBundleOdds=false;summonOddsOpen=true;summonOddsGuaranteed=NacarSummonRules.IsGuaranteed(summons+1);summonOddsScroll=1f;RenderPage();});
        Position(details.GetComponent<RectTransform>(),new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(22,-412),new Vector2(-22,-370));
    }

    private static int SummonCost(int action) { return NacarSummonRules.Cost(action); }
    private static string SummonActionName(int action)
    { return action==0?"Uma rota":action==1?"Dez rotas":action==2?"Caixa de relíquias":"Rota garantida"; }
    private void RequestSummon(int action)
    {
        if(action<0 || action>3) return;
        pendingSummonAction=action; RenderPage();
    }
    private void RenderSummonConfirmation()
    {
        int action=pendingSummonAction, cost=SummonCost(action);
        bool affordable=action==3?pearls>=cost:shells>=cost;
        var veil=MakePanel(uiSafeRoot,"Summon confirmation",new Color(.008f,.025f,.03f,.94f));
        summonDialog=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Confirm route");
        Position(card.rectTransform,new Vector2(.28f,.27f),new Vector2(.72f,.73f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Confirmation title",26,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text=SummonActionName(action);
        Position(title.rectTransform,new Vector2(.08f,.73f),new Vector2(.92f,.94f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var description=MakeText(card.transform,"Confirmation cost",16,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        string outcome=action==2?"Uma relíquia aleatória para o arsenal.":
            action==3?"Um navegante de raridade elegível. Não altera o contador de Conchas.":
            action==1?BundleGuaranteeDescription() :
            NacarSummonRules.CallsUntilGuarantee(summons)==1
                ?"Esta chamada tem garantia de "+GuaranteeRarityLabel+"."
                :"Um navegante aleatório. Garantia em "+NacarSummonRules.CallsUntilGuarantee(summons)+" chamadas.";
        description.text="Custo  ·  "+cost+" "+(action==3?"Pérolas":"Conchas")+"\nSaldo após a troca  ·  "+Mathf.Max(0,(action==3?pearls:shells)-cost)+
            "\n"+outcome+"\n"+(affordable?"Confirme para abrir.":"Saldo insuficiente.");
        Position(description.rectTransform,new Vector2(.08f,.42f),new Vector2(.92f,.73f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var cancel=MakeButton(card.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,14,()=>{pendingSummonAction=-1;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.08f,.10f),new Vector2(.47f,.30f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(card.transform,"CONFIRMAR",new Color(.58f,.37f,.22f),ink,14,()=>
        {
            pendingSummonAction=-1;
            if(action==0) OpenCrewPack(); else if(action==1) OpenCrewBundle();
            else if(action==2) OpenRelicPack(); else OpenPearlRoute();
        });
        confirm.interactable=affordable;
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.53f,.10f),new Vector2(.92f,.30f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        if(action==2)
        {
            var odds=MakeButton(card.transform,"VER CHANCES DAS RELÍQUIAS",new Color(.12f,.25f,.28f),gold,12,()=>
            {
                pendingSummonAction=-1;
                summonRelicOdds=true; summonBundleOdds=false; summonOddsGuaranteed=false; summonOddsScroll=1f; summonOddsOpen=true;
                RenderPage();
            });
            Position(odds.GetComponent<RectTransform>(),new Vector2(.18f,.30f),new Vector2(.82f,.39f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        else
        {
            var odds=MakeButton(card.transform,"VER CHANCES",new Color(.12f,.25f,.28f),gold,12,()=>
            {
                pendingSummonAction=-1; summonRelicOdds=false; summonBundleOdds=action==1;
                summonOddsGuaranteed=action==3 || (action==0 && NacarSummonRules.CallsUntilGuarantee(summons)==1);
                summonOddsScroll=1f; summonOddsOpen=true; RenderPage();
            });
            Position(odds.GetComponent<RectTransform>(),new Vector2(.28f,.30f),new Vector2(.72f,.39f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
    }

    private string BundleGuaranteeDescription()
    {
        int position=NacarSummonRules.GuaranteedPosition(summons,10);
        int count=NacarSummonRules.GuaranteesInBatch(summons,10);
        return "Dez navegantes. "+count+" chamada garantida"+(count==1?"":"s")+
            (position>0?" · posição "+position+" do lote.":".");
    }

    private void RenderSummonOdds()
    {
        var veil=MakePanel(uiSafeRoot,"Summon probabilities",new Color(.008f,.025f,.03f,.96f));
        summonDialog=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Recruitment odds");
        Position(card.rectTransform,new Vector2(.16f,.12f),new Vector2(.84f,.88f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Odds title",25,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        title.text=summonRelicOdds?"Chances das relíquias":"Chances de convocação";
        Position(title.rectTransform,new Vector2(.06f,.86f),new Vector2(.73f,.96f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var mode=MakeButton(card.transform,summonRelicOdds?"RELÍQUIAS":summonBundleOdds?"LOTE DE 10":summonOddsGuaranteed?"GARANTIA":"NORMAL",new Color(.20f,.30f,.33f),gold,13,()=>
        {
            if(summonRelicOdds) { summonRelicOdds=false; summonOddsGuaranteed=false; summonBundleOdds=false; }
            else if(summonBundleOdds) { summonBundleOdds=false; summonRelicOdds=true; }
            else if(summonOddsGuaranteed) { summonOddsGuaranteed=false; summonBundleOdds=true; }
            else summonOddsGuaranteed=true;
            summonOddsScroll=1f; RenderPage();
        });
        Position(mode.GetComponent<RectTransform>(),new Vector2(.75f,.86f),new Vector2(.94f,.96f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var explanation=MakeText(card.transform,"Odds explanation",13,muted,TextAnchor.UpperLeft,FontStyle.Normal);
        explanation.text=summonRelicOdds?
            "Caixa de 120 Conchas. A raridade usa as chances base. Lente, Casco e Selo têm chances iguais dentro de cada raridade.":
            summonBundleOdds?
            "Lote de dez chamadas com uma garantia. A porcentagem individual indica a chance de descobrir o navegante no lote. Inéditos têm prioridade a cada chamada.":
            summonOddsGuaranteed?
            "Na garantia, apenas raridades elegíveis participam, com pesos proporcionais às chances base. A troca por Pérolas usa esta distribuição e não altera o contador.":
            (NacarSummonRules.IsGuaranteed(summons+1)
                ?"A próxima chamada de Conchas tem garantia. Consulte GARANTIA para as chances desta chamada."
                :"Chances de uma chamada comum. A cada 10 chamadas de Conchas há garantia. Inéditos têm prioridade.");
        Position(explanation.rectTransform,new Vector2(.06f,.76f),new Vector2(.94f,.85f),new Vector2(0,1),Vector2.zero,Vector2.zero);
        var viewport=MakePanel(card.transform,"Odds viewport",new Color(.015f,.05f,.06f,.90f));
        Position(viewport.rectTransform,new Vector2(.06f,.19f),new Vector2(.94f,.74f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var mask=viewport.gameObject.AddComponent<Mask>(); mask.showMaskGraphic=true;
        var scroll=viewport.gameObject.AddComponent<ScrollRect>(); scroll.horizontal=false; scroll.vertical=true;
        scroll.viewport=viewport.rectTransform; scroll.movementType=ScrollRect.MovementType.Clamped; scroll.scrollSensitivity=40f;
        var list=new GameObject("Probability rows",typeof(RectTransform)); list.transform.SetParent(viewport.transform,false);
        var listRect=list.GetComponent<RectTransform>();
        var entries=new List<string>();
        float total=rarityRates.Where(r=>!summonOddsGuaranteed || summonRelicOdds || r.guaranteeEligible).Sum(r=>r.chance);
        float guaranteeTotal=rarityRates.Where(r=>r.guaranteeEligible).Sum(r=>r.chance);
        if(summonBundleOdds)
        {
            var freshRates=rarityRates.Where(r=>Roster.Any(h=>h.rarity==r.name && !owned.Contains(h.id))).ToArray();
            double normal=freshRates.Sum(r=>r.chance)/Math.Max(.000001f,rarityRates.Sum(r=>r.chance));
            double guaranteed=freshRates.Where(r=>r.guaranteeEligible).Sum(r=>r.chance)/Math.Max(.000001f,guaranteeTotal);
            double chance=NacarSummonRules.AtLeastOneDiscovery(summons,10,normal,guaranteed);
            entries.Add("AO MENOS UM INÉDITO NO LOTE  ·  "+chance.ToString("0.##%",CultureInfo.GetCultureInfo("pt-BR")));
            entries.Add("    Considera sua coleção e a próxima garantia.");
        }
        foreach(var rate in rarityRates)
        {
            if(summonBundleOdds)
            {
                var bundlePool=Roster.Where(h=>h.rarity==rate.name).ToArray();
                var freshPool=bundlePool.Where(h=>!owned.Contains(h.id)).ToArray();
                double guaranteed=rate.guaranteeEligible && guaranteeTotal>0?rate.chance/guaranteeTotal:0;
                double expected=NacarSummonRules.ExpectedDiscoveries(freshPool.Length,summons,10,rate.chance,guaranteed);
                entries.Add(rate.name.ToUpper()+"  ·  "+expected.ToString("0.##",CultureInfo.GetCultureInfo("pt-BR"))+" inéditos em média");
                foreach(var hero in bundlePool)
                {
                    double individual=owned.Contains(hero.id)
                        ?NacarSummonRules.OwnedHeroInBatch(bundlePool.Length,freshPool.Length,summons,10,rate.chance,guaranteed)
                        :expected/Math.Max(1,freshPool.Length);
                    entries.Add("    "+hero.name+"  ·  "+individual.ToString("0.##%",CultureInfo.GetCultureInfo("pt-BR"))+" no lote");
                }
                continue;
            }
            if(!summonRelicOdds && summonOddsGuaranteed && !rate.guaranteeEligible) continue;
            if(summonRelicOdds)
            {
                float relicChance=rate.chance/total;
                entries.Add(rate.name.ToUpper()+"  ·  "+relicChance.ToString("0.##%",CultureInfo.GetCultureInfo("pt-BR")));
                foreach(string slot in new[]{"Lente","Casco","Selo"})
                    entries.Add("    "+slot+"  ·  "+NacarSummonRules.RelicSlotProbability(rate.chance,total,3).ToString("0.##%",CultureInfo.GetCultureInfo("pt-BR"))+" do total");
                continue;
            }
            var pool=Roster.Where(h=>h.rarity==rate.name).ToArray();
            var fresh=pool.Where(h=>!owned.Contains(h.id)).ToArray();
            var eligible=fresh.Length>0?fresh:pool;
            float chance=NacarSummonRules.RarityProbability(rate.chance,total,!summonOddsGuaranteed || rate.guaranteeEligible);
            entries.Add(rate.name.ToUpper()+"  ·  "+chance.ToString("0.##%",CultureInfo.GetCultureInfo("pt-BR")));
            foreach(var hero in pool)
            {
                float individual=NacarSummonRules.IndividualProbability(chance,pool.Length,fresh.Length,owned.Contains(hero.id));
                entries.Add("    "+hero.name+"  ·  "+individual.ToString("0.##%",CultureInfo.GetCultureInfo("pt-BR"))+
                    (individual==0f?"  ·  já descoberto":""));
            }
        }
        const float rowHeight=29f;
        float height=Mathf.Max(280f,entries.Count*rowHeight);
        Position(listRect,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,-height),Vector2.zero);
        scroll.content=listRect;
        for(int i=0;i<entries.Count;i++)
        {
            var row=MakeText(list.transform,"Chance "+i,14,i==0 || !entries[i].StartsWith("    ")?gold:ink,TextAnchor.MiddleLeft,FontStyle.Normal);
            row.text=entries[i];
            Position(row.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(14,-(i+1)*rowHeight),new Vector2(-14,-i*rowHeight));
        }
        scroll.verticalNormalizedPosition=summonOddsScroll;
        scroll.onValueChanged.AddListener(value=>summonOddsScroll=value.y);
        var close=MakeButton(card.transform,"FECHAR",new Color(.15f,.28f,.29f),ink,14,()=>{summonOddsOpen=false;RenderPage();});
        Position(close.GetComponent<RectTransform>(),new Vector2(.35f,.05f),new Vector2(.65f,.15f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderAltar()
    {
        if(summonAltarRoot==null)
        {
            summonAltarRoot=new GameObject("Bússola do Meridiano - summon altar");
            summonAltarRoot.transform.SetParent(arenaWorld.transform,false);
            summonAltarRoot.transform.localPosition=new Vector3(3.5f,0f,1.3f);

            Primitive(PrimitiveType.Cylinder,"Nacre altar plinth",summonAltarRoot.transform,new Vector3(0f,.12f,0f),new Vector3(2.65f,.34f,2.65f),new Color(.38f,.50f,.47f),.58f);
            Primitive(PrimitiveType.Cylinder,"Inlaid altar cap",summonAltarRoot.transform,new Vector3(0f,.32f,0f),new Vector3(2.18f,.10f,2.18f),new Color(.75f,.72f,.59f),.72f);
            var floorRing=CreateTorus("Meridian floor ring - brass",summonAltarRoot.transform,new Vector3(0f,.39f,0f),1.82f,.052f,72,new Color(.82f,.61f,.35f),.84f,false);
            AddWorldGlow(floorRing.GetComponent<Renderer>(),new Color(.42f,.22f,.08f));
            var innerFloor=CreateTorus("Meridian floor ring - tideglass",summonAltarRoot.transform,new Vector3(0f,.405f,0f),1.34f,.029f,64,new Color(.34f,.78f,.71f),.9f,false);
            AddWorldGlow(innerFloor.GetComponent<Renderer>(),new Color(.12f,.48f,.42f));
            var sigilOuter=CreateTorus("Altar sigil - brass orbit",summonAltarRoot.transform,new Vector3(0f,.425f,0f),.93f,.025f,64,new Color(.68f,.50f,.31f),.82f,false);
            AddWorldGlow(sigilOuter.GetComponent<Renderer>(),new Color(.20f,.105f,.035f));
            var sigilInner=CreateTorus("Altar sigil - tideglass orbit",summonAltarRoot.transform,new Vector3(0f,.437f,0f),.69f,.018f,56,new Color(.38f,.79f,.71f),.9f,false);
            AddWorldGlow(sigilInner.GetComponent<Renderer>(),new Color(.12f,.47f,.39f));
            for(int i=0;i<12;i++)
            {
                float angle=i*Mathf.PI/6f;
                var mark=Primitive(PrimitiveType.Cube,"Compass inlay - altar mark "+(i+1),summonAltarRoot.transform,
                    new Vector3(Mathf.Cos(angle)*.99f,.44f,Mathf.Sin(angle)*.99f),new Vector3(.13f,.05f,.032f),
                    i%3==0?new Color(.40f,.83f,.74f):new Color(.72f,.55f,.34f),.82f);
                mark.transform.localRotation=Quaternion.Euler(0f,-angle*Mathf.Rad2Deg,0f);
                if(i%3==0) AddWorldGlow(mark.GetComponent<Renderer>(),new Color(.10f,.42f,.35f));
            }

            for(int side=-1;side<=1;side+=2)
            {
                var pillar=Primitive(PrimitiveType.Cylinder,"Gate support - brass",summonAltarRoot.transform,new Vector3(side*1.49f,1.02f,.02f),new Vector3(.095f,.77f,.095f),new Color(.68f,.49f,.30f),.78f);
                AddWorldGlow(pillar.GetComponent<Renderer>(),new Color(.14f,.065f,.025f));
                Primitive(PrimitiveType.Sphere,"Gate support - nacre cap",summonAltarRoot.transform,new Vector3(side*1.49f,1.82f,.02f),new Vector3(.19f,.23f,.16f),new Color(.75f,.87f,.79f),.88f);
            }

            summonAltarSpin=new GameObject("Meridian floating frame").transform;
            summonAltarSpin.SetParent(summonAltarRoot.transform,false);
            summonAltarSpin.localPosition=new Vector3(0f,2.12f,.04f);
            var outer=CreateTorus("Gate - aged brass meridian",summonAltarSpin,Vector3.zero,1.47f,.095f,80,new Color(.64f,.47f,.30f),.88f,true);
            AddWorldGlow(outer.GetComponent<Renderer>(),new Color(.13f,.055f,.018f));
            var inner=CreateTorus("Gate - tideglass current",summonAltarSpin,new Vector3(0f,0f,.10f),1.24f,.042f,72,new Color(.36f,.88f,.78f),.96f,true);
            AddWorldGlow(inner.GetComponent<Renderer>(),new Color(.13f,.74f,.64f));
            var crossing=CreateTorus("Gate - crossed route",summonAltarSpin,new Vector3(0f,0f,.17f),1.04f,.027f,64,new Color(.78f,.65f,.43f),.9f,true);
            crossing.transform.localRotation=Quaternion.Euler(52f,26f,18f);
            AddWorldGlow(crossing.GetComponent<Renderer>(),new Color(.24f,.13f,.035f));

            var center=Primitive(PrimitiveType.Sphere,"Meridian pearl nucleus",summonAltarSpin,new Vector3(0f,0f,.28f),Vector3.one*.56f,new Color(.32f,.94f,.84f),.96f);
            summonAltarCore=center.transform;
            AddWorldGlow(center.GetComponent<Renderer>(),new Color(.16f,.88f,.72f));
            var innerPearl=Primitive(PrimitiveType.Sphere,"Nacre nucleus highlight",summonAltarSpin,new Vector3(-.12f,.15f,.64f),Vector3.one*.17f,new Color(.88f,1f,.89f),.98f);
            AddWorldGlow(innerPearl.GetComponent<Renderer>(),new Color(.56f,.92f,.78f));

            summonAltarOrbit=new GameObject("Six pearl route motes").transform;
            summonAltarOrbit.SetParent(summonAltarSpin,false);
            summonAltarOrbit.localPosition=new Vector3(0f,0f,.25f);
            for(int i=0;i<8;i++)
            {
                float angle=i*Mathf.PI/4f;
                float radius=i%2==0?1.10f:1.34f;
                var mote=Primitive(PrimitiveType.Sphere,"Orbiting route pearl - "+(i+1),summonAltarOrbit,
                    new Vector3(Mathf.Cos(angle)*radius,Mathf.Sin(angle)*radius,0f),new Vector3(.095f,.13f,.095f),
                    i%2==0?new Color(.94f,.79f,.50f):new Color(.66f,.95f,.87f),.94f);
                AddWorldGlow(mote.GetComponent<Renderer>(),i%2==0?new Color(.36f,.18f,.04f):new Color(.2f,.82f,.67f));
            }
        }
        summonAltarRoot.SetActive(true);
    }

    private void OpenCrewPack()
    {
        if(shells<NacarSummonRules.SingleCost){notice="Faltam Conchas. Complete uma expedição para receber mais.";RenderPage();return;}
        revealBatchIds.Clear(); revealBatchDuplicates.Clear();
        revealBatchSelected=-1;
        PlaySfx("ui-recruit-reveal-v01");
        shells-=NacarSummonRules.SingleCost; summons++;
        RecordDailySummons(1);
        int id=PickHero();
        bool duplicate=owned.Contains(id);
        if(!duplicate) RegisterFragmentDiscovery(id);
        else pearls+=NacarSummonRules.EchoReward;
        savedReveal=new PendingReveal{hero=id,duplicate=duplicate};
        PersistReveal();
        notice="";
        selectedHero=id;
        revealHeroId=id;
        revealDuplicate=duplicate;
        revealFromPearlExchange=false;
        RenderPage();
    }

    private void OpenCrewBundle()
    {
        const int calls=NacarSummonRules.BundleSize;
        const int cost=NacarSummonRules.BundleCost;
        if(shells<cost){notice="O lote de 10 rotas requer 1.800 Conchas. Complete expedições para acumular mais.";RenderPage();return;}
        PlaySfx("ui-recruit-reveal-v01");
        shells-=cost;
        revealBatchIds.Clear(); revealBatchDuplicates.Clear();
        revealBatchSelected=-1;
        revealBatchAnimated=false;
        revealBatchDetail=false;
        revealBatchSkip=false;
        for(int i=0;i<calls;i++)
        {
            summons++;
            int id=PickHero();
            bool duplicate=owned.Contains(id);
            if(!duplicate) RegisterFragmentDiscovery(id);
            else pearls+=NacarSummonRules.EchoReward;
            revealBatchIds.Add(id);
            revealBatchDuplicates.Add(duplicate);
        }
        RecordDailySummons(calls);
        savedReveal=new PendingReveal{hero=revealBatchIds[0],batch=revealBatchIds.ToArray(),duplicates=revealBatchDuplicates.ToArray()};
        PersistReveal();
        notice="";
        int firstNew=revealBatchDuplicates.FindIndex(isDuplicate=>!isDuplicate);
        revealBatchSelected=NacarRevealRules.FirstNew(revealBatchDuplicates);
        selectedHero=firstNew>=0?revealBatchIds[firstNew]:revealBatchIds[0];
        revealHeroId=revealBatchIds[0];
        revealDuplicate=false;
        revealFromPearlExchange=false;
        RenderPage();
    }

    private void OpenPearlRoute()
    {
        const int cost=NacarSummonRules.PearlCost;
        if(pearls<cost){notice="A rota garantida requer 60 Pérolas de Maré.";RenderPage();return;}
        revealBatchIds.Clear(); revealBatchDuplicates.Clear();
        revealBatchSelected=-1;
        PlaySfx("ui-recruit-reveal-v01");
        int id=PickGuaranteedHighHero();
        pearls-=cost;
        bool duplicate=owned.Contains(id);
        if(!duplicate) RegisterFragmentDiscovery(id);
        else pearls+=NacarSummonRules.EchoReward;
        savedReveal=new PendingReveal{hero=id,duplicate=duplicate,exchange=true};
        PersistReveal();
        notice="";
        selectedHero=id;
        revealHeroId=id;
        revealDuplicate=duplicate;
        revealFromPearlExchange=true;
        RenderPage();
    }

    private void RenderCrewBatchReveal()
    {
        if(crewRevealRoot!=null) Destroy(crewRevealRoot);
        int newCount=revealBatchDuplicates.Count(isDuplicate=>!isDuplicate);
        int duplicateCount=revealBatchDuplicates.Count(isDuplicate=>isDuplicate);
        var veil=MakePanel(uiSafeRoot,"Ten route reveal veil",new Color(.008f,.022f,.028f,.96f));
        crewRevealRoot=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var eyebrow=MakeText(veil.transform,"Batch reveal eyebrow",13,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        eyebrow.text="BÚSSOLA DO MERIDIANO   /   LOTE DE DEZ ROTAS";
        Position(eyebrow.rectTransform,new Vector2(.08f,.91f),new Vector2(.92f,.97f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var heading=MakeText(veil.transform,"Batch reveal title",32,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        heading.text="DEZ ROTAS ABERTAS";
        Position(heading.rectTransform,new Vector2(.08f,.84f),new Vector2(.92f,.91f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var summary=MakeText(veil.transform,"Batch reveal summary",16,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        summary.text="MARÉ OU AURORA GARANTIDA NO LOTE   ·   "+newCount+" NOVAS   /   "+duplicateCount+" ECOS   ·   CADA ECO RENDE 12 PÉROLAS";
        Position(summary.rectTransform,new Vector2(.04f,.80f),new Vector2(.96f,.84f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);

        Transform[] cards=new Transform[revealBatchIds.Count];
        CanvasGroup[] cardGroups=new CanvasGroup[revealBatchIds.Count];
        bool animate=!revealBatchAnimated;
        for(int i=0;i<revealBatchIds.Count;i++)
        {
            Hero hero=Roster[revealBatchIds[i]];
            Color accent=RarityColor(hero.rarity);
            int column=i%5, row=i/5;
            float x=.011f+column*.198f;
            float y=row==0?.17f:.50f;
            var placeholder=MakeText(veil.transform,"Unopened route "+(i+1),20,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
            placeholder.text="◇  "+(i+1).ToString("D2");
            Position(placeholder.rectTransform,new Vector2(x,y),new Vector2(x+.184f,y+.31f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            placeholder.raycastTarget=false;
            var card=MakePanel(veil.transform,"Route card - "+hero.name,new Color(.035f,.105f,.12f,.985f));
            Position(card.rectTransform,new Vector2(x,y),new Vector2(x+.184f,y+.31f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            card.transform.localScale=Vector3.one*.78f;
            cards[i]=card.transform;
            cardGroups[i]=card.gameObject.AddComponent<CanvasGroup>();
            cardGroups[i].alpha=animate?0f:1f;
            cardGroups[i].interactable=!animate;
            cardGroups[i].blocksRaycasts=!animate;
            int index=i;
            var select=card.gameObject.AddComponent<Button>();
            select.targetGraphic=card;
            select.onClick.AddListener(()=>{revealBatchSelected=index;RenderPage();});
            if(i==revealBatchSelected)
            {
                var highlight=MakePanel(card.transform,"Selected route outline",new Color(accent.r,accent.g,accent.b,.85f));
                highlight.raycastTarget=false;
                Position(highlight.rectTransform,new Vector2(.02f,.975f),new Vector2(1,1),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            }
            var rarityBand=MakePanel(card.transform,"Rarity band",accent);
            if(i==revealBatchSelected) rarityBand.color=Color.Lerp(accent,Color.white,.45f);
            rarityBand.raycastTarget=false;
            Position(rarityBand.rectTransform,new Vector2(0,0),new Vector2(.018f,1),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            var rarity=MakeText(card.transform,"Route rarity",12,accent,TextAnchor.MiddleCenter,FontStyle.Bold);
            rarity.text=hero.rarity.ToUpper()+"  ·  "+hero.role.ToString().ToUpper();
            Position(rarity.rectTransform,new Vector2(.04f,.88f),new Vector2(.96f,.99f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            AddFullBodyIllustration(card.transform,hero,new Vector2(.08f,.18f),new Vector2(.92f,.88f));
            var name=MakeText(card.transform,"Route name",18,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
            name.text=hero.name;
            Position(name.rectTransform,new Vector2(.04f,.08f),new Vector2(.96f,.19f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            bool duplicate=i<revealBatchDuplicates.Count && revealBatchDuplicates[i];
            var result=MakeText(card.transform,"Route result",12,duplicate?gold:new Color(.58f,.83f,.72f),TextAnchor.MiddleCenter,FontStyle.Bold);
            result.text=duplicate?"ECO  +12 PÉROLAS":"NOVA ROTA";
            Position(result.rectTransform,new Vector2(.04f,.015f),new Vector2(.96f,.085f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        int selected=NacarRevealRules.ClampSelection(revealBatchSelected,revealBatchIds.Count);
        Hero inspected=Roster[revealBatchIds[selected]];
        var detail=MakeText(veil.transform,"Selected route details",14,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        detail.gameObject.SetActive(!animate);
        detail.text=inspected.name.ToUpper()+"  ·  "+inspected.title+"  /  "+inspected.skill+"  ·  VIDA "+inspected.hp+"  ATQ "+inspected.attack+"  VEL "+inspected.speed;
        Position(detail.rectTransform,new Vector2(.04f,.125f),new Vector2(.96f,.165f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        bool hasNew=!revealBatchDuplicates[selected];
        var close=MakeButton(veil.transform,hasNew?"VER NA TRIPULAÇÃO":"CONTINUAR",new Color(.66f,.42f,.25f),Color.white,18,DismissCrewReveal);
        Position(close.GetComponent<RectTransform>(),new Vector2(.36f,.055f),new Vector2(.64f,.125f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var inspect=MakeButton(veil.transform,"INSPECIONAR ROTA",new Color(.10f,.23f,.25f),gold,14,()=>
        { revealBatchDetail=true; RenderPage(); });
        inspect.interactable=!animate;
        Position(inspect.GetComponent<RectTransform>(),new Vector2(.055f,.055f),new Vector2(.31f,.125f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var group=veil.gameObject.AddComponent<CanvasGroup>();
        group.alpha=1f;
        if(animate)
        {
            revealBatchAnimated=true;
            close.interactable=false;
            var skip=MakeButton(veil.transform,"REVELAR TUDO",new Color(.13f,.27f,.29f),gold,16,()=>revealBatchSkip=true);
            Position(skip.GetComponent<RectTransform>(),new Vector2(.70f,.055f),new Vector2(.94f,.125f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            StartCoroutine(AnimateCrewBatchReveal(group,cards,cardGroups,close,skip,detail,inspect));
        }
        else foreach(var card in cards) card.localScale=Vector3.one;
        if(revealBatchDetail && !animate) RenderBatchRouteDetail(veil.transform,selected);
    }

    private void RenderBatchRouteDetail(Transform parent,int index)
    {
        if(index<0 || index>=revealBatchIds.Count) return;
        Hero hero=Roster[revealBatchIds[index]];
        var overlay=MakePanel(parent,"Inspeção de rota",new Color(.008f,.022f,.028f,.98f));
        Stretch(overlay.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(overlay.transform,"Ficha da rota");
        Position(card.rectTransform,new Vector2(.15f,.12f),new Vector2(.85f,.88f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        AddFullBodyIllustration(card.transform,hero,new Vector2(.05f,.12f),new Vector2(.43f,.89f));
        void Label(string text,int size,Color color,float bottom,float top,FontStyle style)
        {
            var label=MakeText(card.transform,"Detalhe da rota",size,color,TextAnchor.MiddleLeft,style);
            label.text=text; label.resizeTextForBestFit=true; label.resizeTextMinSize=11; label.resizeTextMaxSize=size;
            Position(label.rectTransform,new Vector2(.47f,bottom),new Vector2(.94f,top),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        }
        Label(hero.rarity.ToUpper()+"  ·  "+hero.affinity.ToUpper(),14,RarityColor(hero.rarity),.84f,.94f,FontStyle.Bold);
        Label(hero.name,32,ink,.73f,.84f,FontStyle.Bold);
        Label(hero.title+"  /  "+hero.role,16,gold,.63f,.73f,FontStyle.Normal);
        Label("VIDA "+hero.hp+"   ·   ATAQUE "+hero.attack+"   ·   VEL. "+hero.speed,14,ink,.52f,.63f,FontStyle.Bold);
        Label("TÉCNICA  /  "+hero.skill,16,ink,.41f,.52f,FontStyle.Bold);
        Label(NacarPassiveRules.Description(hero.passive),15,muted,.20f,.41f,FontStyle.Normal);
        var back=MakeButton(card.transform,"VOLTAR AO LOTE",new Color(.12f,.29f,.30f),gold,15,()=>
        { revealBatchDetail=false; RenderPage(); });
        Position(back.GetComponent<RectTransform>(),new Vector2(.47f,.06f),new Vector2(.94f,.17f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private IEnumerator AnimateCrewBatchReveal(CanvasGroup group,Transform[] cards,CanvasGroup[] cardGroups,Button close,Button skip,Text detail,Button inspect)
    {
        float elapsed=0f;
        while(group!=null && elapsed<NacarRevealRules.BatchDuration(cards.Length) && !revealBatchSkip)
        {
            elapsed+=Time.unscaledDeltaTime;
            for(int i=0;i<cards.Length;i++)
            {
                if(cards[i]==null) continue;
                float phase=NacarRevealRules.CardPhase(elapsed,i);
                cardGroups[i].alpha=phase;
                cards[i].localScale=Vector3.one*Mathf.Lerp(.78f,1f,Mathf.SmoothStep(0f,1f,phase));
            }
            yield return null;
        }
        if(group==null) yield break;
        for(int i=0;i<cards.Length;i++)
        {
            if(cards[i]==null) continue;
            cards[i].localScale=Vector3.one;
            cardGroups[i].alpha=1f;
            cardGroups[i].interactable=true;
            cardGroups[i].blocksRaycasts=true;
        }
        if(close!=null) close.interactable=true;
        if(inspect!=null) inspect.interactable=true;
        if(skip!=null) Destroy(skip.gameObject);
        if(detail!=null) detail.gameObject.SetActive(true);
    }

    private void RenderCrewReveal()
    {
        if(crewRevealRoot!=null) Destroy(crewRevealRoot);
        Hero hero=Roster[revealHeroId];
        Color accent=RarityColor(hero.rarity);
        var veil=MakePanel(uiSafeRoot,"Crew reveal veil",new Color(.008f,.022f,.028f,.91f));
        crewRevealRoot=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakePanel(veil.transform,"Nacre recruitment card",new Color(.035f,.105f,.12f,.985f));
        Position(card.rectTransform,new Vector2(.14f,.07f),new Vector2(.86f,.93f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var inlay=MakePanel(card.transform,"Rarity inlay",accent);
        Position(inlay.rectTransform,new Vector2(0,0),new Vector2(.012f,1),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var burst=MakeRevealImage(card.transform,"Tideburst - reveal",GetRevealSprite(false),new Color(accent.r,accent.g,accent.b,.36f));
        Position(burst.rectTransform,new Vector2(.025f,.08f),new Vector2(.47f,.96f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        burst.preserveAspect=true;
        var ringOuter=MakeRevealImage(card.transform,"Outer route ring",GetRevealSprite(true),new Color(accent.r,accent.g,accent.b,.78f));
        Position(ringOuter.rectTransform,new Vector2(.045f,.12f),new Vector2(.45f,.92f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        ringOuter.preserveAspect=true;
        var ringInner=MakeRevealImage(card.transform,"Inner route ring",GetRevealSprite(true),new Color(gold.r,gold.g,gold.b,.64f));
        Position(ringInner.rectTransform,new Vector2(.085f,.20f),new Vector2(.41f,.84f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        ringInner.preserveAspect=true;
        var sparks=new Image[12];
        for(int i=0;i<sparks.Length;i++)
        {
            sparks[i]=MakePanel(card.transform,"Current shard - "+(i+1),new Color(accent.r,accent.g,accent.b,0f));
            RectTransform shard=sparks[i].rectTransform;
            shard.anchorMin=shard.anchorMax=new Vector2(.25f,.52f);
            shard.pivot=new Vector2(.5f,.5f);
            shard.sizeDelta=new Vector2(i%3==0?12f:8f,i%3==0?12f:8f);
            shard.localRotation=Quaternion.Euler(0,0,45f+i*17f);
            sparks[i].raycastTarget=false;
        }
        AddFullBodyIllustration(card.transform,hero,new Vector2(.025f,.08f),new Vector2(.47f,.96f));

        var stamp=MakeText(card.transform,"Reveal stamp",12,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        stamp.text=revealFromFragments?"CÓDICE   /   FRAGMENTOS DE ROTA":revealDirectRecruit?"CÓDICE   /   RECRUTAMENTO DIRETO":revealFromPearlExchange?"FRAGMENTO DO MERIDIANO   /   ROTA GARANTIDA":"BÚSSOLA DO MERIDIANO   /   REGISTRO DE ROTA";
        Position(stamp.rectTransform,new Vector2(.52f,.84f),new Vector2(.95f,.91f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var rarity=MakeText(card.transform,"Reveal rarity",18,accent,TextAnchor.MiddleLeft,FontStyle.Bold);
        rarity.text=hero.rarity.ToUpper()+"   ·   "+hero.role.ToString().ToUpper();
        Position(rarity.rectTransform,new Vector2(.52f,.76f),new Vector2(.95f,.83f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var name=MakeText(card.transform,"Reveal hero name",42,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        name.text=hero.name;
        Position(name.rectTransform,new Vector2(.52f,.65f),new Vector2(.95f,.77f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Reveal hero title",20,gold,TextAnchor.MiddleLeft,FontStyle.Normal);
        title.text=hero.title;
        Position(title.rectTransform,new Vector2(.52f,.59f),new Vector2(.95f,.66f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var bio=MakeText(card.transform,"Reveal hero biography",17,muted,TextAnchor.UpperLeft,FontStyle.Normal);
        bio.text=hero.biography+"\n\nTÉCNICA   /   "+hero.skill;
        Position(bio.rectTransform,new Vector2(.52f,.35f),new Vector2(.95f,.55f),new Vector2(0,1),Vector2.zero,Vector2.zero);

        var result=MakePanel(card.transform,"Reveal result",revealDuplicate?new Color(.18f,.14f,.10f,.96f):new Color(.08f,.24f,.22f,.96f));
        Position(result.rectTransform,new Vector2(.52f,.22f),new Vector2(.95f,.33f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var resultText=MakeText(result.transform,"Reveal result text",15,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        resultText.text=revealDuplicate?"ECO DUPLICADO   ·   +12 PÉROLAS DE MARÉ":"NOVA ROTA DESCOBERTA   ·   ADICIONADA AO CÓDICE";
        Stretch(resultText.rectTransform,14,8,14,8);
        var guarantee=MakeText(card.transform,"Summon guarantee progress",12,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        int callsUntilGuarantee=10-(summons%10);
        guarantee.text=revealFromFragments?"RECRUTAMENTO POR FRAGMENTOS   /   CHAMADAS PRESERVADAS":revealDirectRecruit?"RECRUTAMENTO GARANTIDO   /   CHAMADAS PRESERVADAS":revealFromPearlExchange
            ?"TROCA DE 60 PÉROLAS   /   FORA DA GARANTIA POR CHAMADAS"
            :"PRÓXIMA GARANTIA "+GuaranteeRarityLabel+"   /   "+callsUntilGuarantee+" CHAMADA"+(callsUntilGuarantee==1?"":"S");
        Position(guarantee.rectTransform,new Vector2(.52f,.15f),new Vector2(.95f,.20f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var close=MakeButton(card.transform,revealDuplicate?"CONTINUAR":"VER NA TRIPULAÇÃO",new Color(.66f,.42f,.25f),Color.white,16,DismissCrewReveal);
        Position(close.GetComponent<RectTransform>(),new Vector2(.52f,.06f),new Vector2(.95f,.145f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);

        var group=veil.gameObject.AddComponent<CanvasGroup>();
        group.alpha=0f;
        card.transform.localScale=Vector3.one*.94f;
        StartCoroutine(AnimateCrewReveal(group,card.transform,burst.rectTransform,ringOuter.rectTransform,ringInner.rectTransform,sparks,accent));
    }

    private void RenderRelicReveal()
    {
        if(revealRelicId<0 || revealRelicId>=relics.Count) { revealRelicId=-1; return; }
        if(crewRevealRoot!=null) Destroy(crewRevealRoot);
        Relic relic=relics[revealRelicId];
        Color accent=RarityColor(relic.rarity);
        var veil=MakePanel(uiSafeRoot,"Relic reveal veil",new Color(.008f,.022f,.028f,.93f));
        crewRevealRoot=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakePanel(veil.transform,"Nacre equipment reveal card",new Color(.035f,.105f,.12f,.985f));
        Position(card.rectTransform,new Vector2(.14f,.07f),new Vector2(.86f,.93f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var inlay=MakePanel(card.transform,"Equipment rarity inlay",accent);
        Position(inlay.rectTransform,new Vector2(0,0),new Vector2(.012f,1),new Vector2(0,.5f),Vector2.zero,Vector2.zero);

        var burst=MakeRevealImage(card.transform,"Equipment tideburst",GetRevealSprite(false),new Color(accent.r,accent.g,accent.b,.32f));
        Position(burst.rectTransform,new Vector2(.035f,.12f),new Vector2(.47f,.91f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        burst.preserveAspect=true;
        var ringOuter=MakeRevealImage(card.transform,"Equipment outer meridian",GetRevealSprite(true),new Color(accent.r,accent.g,accent.b,.82f));
        Position(ringOuter.rectTransform,new Vector2(.055f,.17f),new Vector2(.45f,.87f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        ringOuter.preserveAspect=true;
        var ringInner=MakeRevealImage(card.transform,"Equipment inner meridian",GetRevealSprite(true),new Color(gold.r,gold.g,gold.b,.72f));
        Position(ringInner.rectTransform,new Vector2(.105f,.26f),new Vector2(.40f,.78f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        ringInner.preserveAspect=true;
        var emblem=MakePanel(card.transform,"Equipment seal",new Color(.025f,.09f,.10f,.88f));
        Position(emblem.rectTransform,new Vector2(.19f,.35f),new Vector2(.32f,.69f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var glyph=MakeText(emblem.transform,"Equipment slot glyph",76,accent,TextAnchor.MiddleCenter,FontStyle.Bold);
        glyph.text=relic.slot=="Lente"?"L":relic.slot=="Casco"?"C":"S";
        Stretch(glyph.rectTransform,4,4,4,4);
        var slotSeal=MakeText(card.transform,"Equipment slot seal label",13,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        slotSeal.text=relic.slot.ToUpper()+"   /   ESPAÇO";
        Position(slotSeal.rectTransform,new Vector2(.07f,.20f),new Vector2(.43f,.27f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);

        var sparks=new Image[12];
        for(int i=0;i<sparks.Length;i++)
        {
            sparks[i]=MakePanel(card.transform,"Equipment current shard - "+(i+1),new Color(accent.r,accent.g,accent.b,0f));
            RectTransform shard=sparks[i].rectTransform;
            shard.anchorMin=shard.anchorMax=new Vector2(.255f,.52f);
            shard.pivot=new Vector2(.5f,.5f);
            shard.sizeDelta=new Vector2(i%3==0?12f:8f,i%3==0?12f:8f);
            shard.localRotation=Quaternion.Euler(0,0,45f+i*17f);
            sparks[i].raycastTarget=false;
        }

        var stamp=MakeText(card.transform,"Equipment reveal stamp",12,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        stamp.text="CAIXA DE RELÍQUIAS   /   PEÇA DESCOBERTA";
        Position(stamp.rectTransform,new Vector2(.52f,.84f),new Vector2(.95f,.91f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var rarity=MakeText(card.transform,"Equipment reveal rarity",18,accent,TextAnchor.MiddleLeft,FontStyle.Bold);
        rarity.text=relic.rarity.ToUpper()+"   ·   "+relic.slot.ToUpper();
        Position(rarity.rectTransform,new Vector2(.52f,.76f),new Vector2(.95f,.83f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var name=MakeText(card.transform,"Equipment reveal name",36,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        name.text=relic.name;
        Position(name.rectTransform,new Vector2(.52f,.63f),new Vector2(.95f,.77f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var detail=MakeText(card.transform,"Equipment reveal stats",20,ink,TextAnchor.MiddleLeft,FontStyle.Normal);
        detail.text=relic.detail;
        Position(detail.rectTransform,new Vector2(.52f,.48f),new Vector2(.95f,.58f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var bag=MakePanel(card.transform,"Equipment bag status",new Color(.08f,.24f,.22f,.96f));
        Position(bag.rectTransform,new Vector2(.52f,.31f),new Vector2(.95f,.42f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var bagText=MakeText(bag.transform,"Equipment bag status text",15,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        bagText.text="GUARDADA NA BOLSA   ·   EQUIPE NO ARSENAL";
        Stretch(bagText.rectTransform,14,6,12,6);
        var keep=MakeButton(card.transform,"CONTINUAR",new Color(.11f,.32f,.34f),ink,14,()=>DismissRelicReveal(false));
        Position(keep.GetComponent<RectTransform>(),new Vector2(.52f,.07f),new Vector2(.72f,.15f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var armory=MakeButton(card.transform,"IR AO ARSENAL",new Color(.66f,.42f,.25f),Color.white,14,()=>DismissRelicReveal(true));
        Position(armory.GetComponent<RectTransform>(),new Vector2(.75f,.07f),new Vector2(.95f,.15f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);

        var group=veil.gameObject.AddComponent<CanvasGroup>();
        group.alpha=0f;
        card.transform.localScale=Vector3.one*.94f;
        StartCoroutine(AnimateCrewReveal(group,card.transform,burst.rectTransform,ringOuter.rectTransform,ringInner.rectTransform,sparks,accent));
    }

    private void DismissRelicReveal(bool openArmory)
    {
        revealRelicId=-1;
        if(savedReveal!=null) { savedReveal=null; PersistReveal(); }
        if(crewRevealRoot!=null) Destroy(crewRevealRoot);
        crewRevealRoot=null;
        notice="";
        if(openArmory) ChangePage(Page.Armory);
        else RenderPage();
    }

    private Image MakeRevealImage(Transform parent,string name,Sprite sprite,Color color)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Image));
        go.transform.SetParent(parent,false);
        var image=go.GetComponent<Image>(); image.sprite=sprite; image.color=color; image.raycastTarget=false;
        return image;
    }

    private Sprite GetRevealSprite(bool ring)
    {
        if(ring && revealRingSprite!=null) return revealRingSprite;
        if(!ring && revealBurstSprite!=null) return revealBurstSprite;
        const int size=192;
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);
        texture.name=ring?"Nacar Reveal Ring Texture":"Nacar Reveal Tideburst Texture";
        texture.filterMode=FilterMode.Bilinear;
        texture.wrapMode=TextureWrapMode.Clamp;
        var pixels=new Color[size*size];
        for(int y=0;y<size;y++)
        for(int x=0;x<size;x++)
        {
            float nx=(x+.5f)/size*2f-1f, ny=(y+.5f)/size*2f-1f;
            float radius=Mathf.Sqrt(nx*nx+ny*ny), angle=Mathf.Atan2(ny,nx);
            float alpha;
            if(ring)
            {
                float band=Mathf.Exp(-Mathf.Pow((radius-.78f)/.035f,2f));
                float dash=.58f+.42f*Mathf.Max(0f,Mathf.Sin(angle*12f+.6f));
                alpha=band*dash*.9f;
            }
            else
            {
                float rays=Mathf.Pow(Mathf.Max(0f,Mathf.Cos(angle*9f)),20f);
                float edge=Mathf.Clamp01((1.04f-radius)*3.8f);
                alpha=Mathf.Clamp01((.08f+rays*.78f)*edge);
            }
            pixels[y*size+x]=new Color(1f,1f,1f,alpha);
        }
        texture.SetPixels(pixels); texture.Apply(false,true);
        var sprite=Sprite.Create(texture,new Rect(0,0,size,size),new Vector2(.5f,.5f),size);
        sprite.name=ring?"Nacar Reveal Ring":"Nacar Reveal Tideburst";
        if(ring) revealRingSprite=sprite; else revealBurstSprite=sprite;
        return sprite;
    }

    private Color RarityColor(string rarity)
    {
        if(rarity=="Aurora") return new Color(.97f,.76f,.39f);
        if(rarity=="Maré") return new Color(.72f,.55f,.91f);
        if(rarity=="Cardume") return new Color(.49f,.78f,.87f);
        return new Color(.66f,.81f,.72f);
    }

    private IEnumerator AnimateCrewReveal(CanvasGroup group,Transform card,RectTransform burst,RectTransform outer,RectTransform inner,Image[] sparks,Color accent)
    {
        const float duration=.72f; float elapsed=0f;
        while(group!=null && card!=null)
        {
            elapsed+=Time.unscaledDeltaTime;
            float phase=Mathf.Clamp01(elapsed/duration);
            float t=Mathf.SmoothStep(0f,1f,phase);
            group.alpha=t;
            card.localScale=Vector3.one*Mathf.Lerp(.94f,1f,t)*(phase>=1f?1f+Mathf.Sin(elapsed*1.2f)*.006f:1f);
            if(burst!=null) burst.localRotation=Quaternion.Euler(0,0,elapsed*10f);
            if(outer!=null) { outer.localRotation=Quaternion.Euler(0,0,-elapsed*25f); outer.localScale=Vector3.one*(1f+Mathf.Sin(elapsed*1.7f)*.025f); }
            if(inner!=null) inner.localRotation=Quaternion.Euler(0,0,elapsed*38f);
            if(sparks!=null)
            for(int i=0;i<sparks.Length;i++)
            {
                if(sparks[i]==null) continue;
                float angle=(i/(float)sparks.Length)*Mathf.PI*2f+elapsed*.7f;
                float travel=Mathf.SmoothStep(10f,138f,phase);
                sparks[i].rectTransform.anchoredPosition=new Vector2(Mathf.Cos(angle)*travel,Mathf.Sin(angle)*travel);
                sparks[i].rectTransform.localRotation=Quaternion.Euler(0,0,45f+i*17f+elapsed*115f);
                float alpha=(1f-phase)*Mathf.Clamp01(elapsed*4f);
                sparks[i].color=new Color(accent.r,accent.g,accent.b,alpha);
            }
            yield return null;
        }
    }

    private void DismissCrewReveal()
    {
        bool batch=revealBatchIds.Count>0;
        int inspected=batch?NacarRevealRules.ClampSelection(revealBatchSelected,revealBatchIds.Count):-1;
        bool goToCrew=batch?!revealBatchDuplicates[inspected]:!revealDuplicate;
        int id=batch?revealBatchIds[inspected]:revealHeroId;
        revealHeroId=-1;
        if(savedReveal!=null) { savedReveal=null; PersistReveal(); }
        revealFromPearlExchange=false;
        revealDirectRecruit=false;
        revealFromFragments=false;
        revealBatchIds.Clear(); revealBatchDuplicates.Clear();
        revealBatchSelected=-1;
        revealBatchDetail=false;
        if(crewRevealRoot!=null) Destroy(crewRevealRoot);
        crewRevealRoot=null;
        notice="";
        if(goToCrew)
        {
            selectedHero=id;
            page=Page.Crew;
            SetWorldMode(false,false);
        }
        RenderPage();
    }

    private int PickHero()
    {
        if(NacarSummonRules.IsGuaranteed(summons)) return PickGuaranteedHighHero();
        float roll=UnityEngine.Random.value;
        float cumulative=0f;
        foreach(RarityRecord rarity in rarityRates)
        {
            cumulative+=rarity.chance;
            if(roll<cumulative) return PickHeroFromRarity(rarity.name);
        }
        return PickHeroFromRarity(rarityRates[rarityRates.Length-1].name);
    }

    private int PickHeroFromRarity(string rarity)
    {
        Hero[] rarityPool=Roster.Where(hero=>hero.rarity==rarity).ToArray();
        Hero[] undiscovered=rarityPool.Where(hero=>!owned.Contains(hero.id)).ToArray();
        Hero[] eligible=undiscovered.Length>0?undiscovered:rarityPool;
        if(eligible.Length==0)
        {
            eligible=Roster.Where(hero=>hero!=null).ToArray();
            Debug.LogWarning("Nenhum navegante cadastrado para raridade " + rarity + "; usando o elenco completo como contingência.");
        }
        return eligible[UnityEngine.Random.Range(0,eligible.Length)].id;
    }

    private int PickGuaranteedHighHero()
    {
        RarityRecord[] available=rarityRates.Where(rarity=>rarity.guaranteeEligible && Roster.Any(hero=>hero.rarity==rarity.name)).ToArray();
        if(available.Length==0) return PickHeroFromRarity(rarityRates[0].name);

        // Preserve relative configured chances among guarantee-eligible rarities.
        float total=available.Sum(rarity=>rarity.chance);
        float roll=UnityEngine.Random.value*total;
        foreach(RarityRecord rarity in available)
        {
            roll-=rarity.chance;
            if(roll<0f) return PickHeroFromRarity(rarity.name);
        }
        return PickHeroFromRarity(available[available.Length-1].name);
    }

    private void OpenRelicPack()
    {
        if(shells<NacarSummonRules.RelicCost){notice="Faltam Conchas para a caixa de relíquias.";RenderPage();return;}
        PlaySfx("ui-recruit-reveal-v01");
        shells-=NacarSummonRules.RelicCost;
        var relic=CreateRandomRelic();
        relics.Add(relic);
        savedReveal=new PendingReveal{relic=relic.id};
        PersistReveal();
        notice="";
        revealRelicId=relic.id;
        RenderPage();
    }

    private Relic CreateRandomRelic()
    {
        string rarity=PickRelicRarity();
        int tier=rarity=="Aurora"?3:rarity=="Maré"?2:rarity=="Cardume"?1:0;
        int multiplier=tier==3?4:tier==2?3:tier==1?2:1;
        int effect=UnityEngine.Random.Range(0,3);
        string[] attackNames={"Bússola de Vento","Agulha do Horizonte","Fio de Tempestade"};
        string[] healthNames={"Âmbar de Calmaria","Concha-Coração","Nó do Farol"};
        string[] hybridNames={"Astrolábio de Maré","Broche do Arquipélago","Selo das Correntes"};
        int atk=effect==0||effect==2?UnityEngine.Random.Range(2,5)*multiplier:0;
        int hp=effect==1||effect==2?UnityEngine.Random.Range(10,19)*multiplier:0;
        string relicName=effect==0?attackNames[UnityEngine.Random.Range(0,attackNames.Length)]:effect==1?healthNames[UnityEngine.Random.Range(0,healthNames.Length)]:hybridNames[UnityEngine.Random.Range(0,hybridNames.Length)];
        string slot=effect==0?"Lente":effect==1?"Casco":"Selo";
        int speed=effect==2?NacarEquipmentRules.SailingSpeedBonus(tier):0;
        return new Relic { id=relics.Count,name=relicName,rarity=rarity,detail=RelicDetail(atk,hp,speed),attack=atk,health=hp,speed=speed,slot=slot,equippedHero=-1 };
    }

    private string PickRelicRarity()
    {
        float roll=UnityEngine.Random.value;
        foreach(RarityRecord rate in rarityRates)
        {
            roll-=rate.chance;
            if(roll<0f) return rate.name;
        }
        return rarityRates[rarityRates.Length-1].name;
    }

    private string RelicDetail(int attack,int health,int speed=0)
    {
        string detail=attack>0?"ATQ +"+attack:"";
        if(health>0) detail+=(detail.Length>0?"  ·  ":"")+"VIDA +"+health;
        if(speed>0) detail+=(detail.Length>0?"  ·  ":"")+"VEL +"+speed;
        return detail;
    }

    private void EquipRelic(int relicId)
    {
        if(relicId<0 || relicId>=relics.Count || !owned.Contains(selectedHero)) return;
        Relic target=relics[relicId];
        if(target.equippedHero==selectedHero) target.equippedHero=-1;
        else
        {
            foreach(Relic old in relics.Where(x=>x.equippedHero==selectedHero && x.slot==target.slot).ToArray()) old.equippedHero=-1;
            target.equippedHero=selectedHero;
        }
        equipmentResonanceCache.Clear();
        journeyGuideStep=NacarJourneyGuide.AfterEquip(journeyGuideStep,target.equippedHero==selectedHero);
        SaveGame();
        notice=target.equippedHero==selectedHero?target.name+" equipado em "+Roster[selectedHero].name+".":target.name+" voltou à bolsa.";
        RenderPage();
    }

    private Vector3Int EquipmentPreview(int heroId,int relicId)
    {
        var current=relics.Where(x=>x.equippedHero==heroId).ToArray();
        return EquipmentPreview(heroId,relicId,current);
    }

    private Vector3Int EquipmentPreview(int heroId,int relicId,Relic[] current)
    {
        Relic target=relics[relicId];
        bool remove=target.equippedHero==heroId;
        var after=NacarEquipmentRules.AfterEquip(current.Select(EquipmentPiece),EquipmentPiece(target),remove);
        int oldCount=NacarEquipmentRules.MatchingPieces(current.Select(EquipmentPiece));
        int newCount=NacarEquipmentRules.MatchingPieces(after);
        int faction=FactionResonancePercent(heroId);
        int baseAttack=Roster[heroId].attack+NacarHeroProgression.AttackGrowth(levels[heroId],ranks[heroId],ascensions[heroId])+RelicAttackBonus();
        int baseHealth=Roster[heroId].hp+NacarHeroProgression.HealthGrowth(levels[heroId],ranks[heroId],ascensions[heroId])+RelicHealthBonus();
        int attack=NacarEquipmentRules.WithBonus(baseAttack+after.Sum(x=>x.attack),faction,NacarEquipmentRules.AttackResonance(newCount))-
            NacarEquipmentRules.WithBonus(baseAttack+current.Sum(x=>x.attack),faction,NacarEquipmentRules.AttackResonance(oldCount));
        int health=NacarEquipmentRules.WithBonus(baseHealth+after.Sum(x=>x.health),faction,NacarEquipmentRules.VitalityResonance(newCount))-
            NacarEquipmentRules.WithBonus(baseHealth+current.Sum(x=>x.health),faction,NacarEquipmentRules.VitalityResonance(oldCount));
        return new Vector3Int(attack,health,after.Sum(x=>x.speed)-current.Sum(x=>x.speed));
    }

    private Vector3Int SetStats(int heroId,IList<NacarRelicInventory.Entry> set)
    {
        int faction=FactionResonancePercent(heroId);
        int attack=Roster[heroId].attack+NacarHeroProgression.AttackGrowth(levels[heroId],ranks[heroId],ascensions[heroId])+RelicAttackBonus();
        int health=Roster[heroId].hp+NacarHeroProgression.HealthGrowth(levels[heroId],ranks[heroId],ascensions[heroId])+RelicHealthBonus();
        int matching=set.GroupBy(e=>e.rarity).Select(g=>g.Count()).DefaultIfEmpty(0).Max();
        return new Vector3Int(
            NacarEquipmentRules.WithBonus(attack+set.Sum(e=>e.attack),faction,NacarEquipmentRules.AttackResonance(matching)),
            NacarEquipmentRules.WithBonus(health+set.Sum(e=>e.health),faction,NacarEquipmentRules.VitalityResonance(matching)),
            Roster[heroId].speed+set.Sum(e=>e.speed));
    }

    private List<int> RecommendedSet(int heroId)
    {
        int attack=HeroAttack(heroId),health=HeroMaxHp(heroId),speed=HeroSpeed(heroId);
        var entries=RelicEntries().ToArray();
        var result=NacarEquipmentRecommendation.BestSet(entries,heroId,set=>
        {
            Vector3Int stats=SetStats(heroId,set);
            return NacarEquipmentRecommendation.Score(stats.x,stats.y,stats.z,attack,health,speed,EquipmentPriority(heroId));
        });
        var equipped=entries.Where(e=>e.owner==heroId && e.slot!="Legado").ToArray();
        Vector3Int proposed=SetStats(heroId,entries.Where(e=>result.Contains(e.index)).ToArray());
        double improvement=NacarEquipmentRecommendation.Score(proposed.x-attack,proposed.y-health,proposed.z-speed,
            attack,health,speed,EquipmentPriority(heroId));
        return NacarEquipmentRecommendation.Better(improvement,0)?result:equipped.Select(e=>e.index).ToList();
    }

    private void ApplyRecommendedSet()
    {
        bestSetOpen=false;
        if(!owned.Contains(selectedHero)) return;
        var indices=RecommendedSet(selectedHero);
        foreach(var relic in relics.Where(r=>r.equippedHero==selectedHero && r.slot!="Legado")) relic.equippedHero=-1;
        foreach(int index in indices) relics[index].equippedHero=selectedHero;
        equipmentResonanceCache.Clear();
        journeyGuideStep=NacarJourneyGuide.AfterEquip(journeyGuideStep,indices.Count>0);
        SaveGame(); notice="Conjunto atualizado para "+Roster[selectedHero].name+".";
        RenderPage();
    }

    private void RenderRecommendedSet()
    {
        var indices=RecommendedSet(selectedHero);
        var set=RelicEntries().Where(e=>indices.Contains(e.index)).ToArray();
        Vector3Int after=SetStats(selectedHero,set);
        var veil=MakePanel(uiSafeRoot,"Recommended set",new Color(.008f,.025f,.03f,.96f));
        equipmentDialog=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Set comparison");
        Position(card.rectTransform,new Vector2(.23f,.21f),new Vector2(.77f,.79f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Set title",25,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="Conjunto sugerido · "+Roster[selectedHero].name;
        Position(title.rectTransform,new Vector2(.06f,.79f),new Vector2(.94f,.95f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var detail=MakeText(card.transform,"Set details",17,gold,TextAnchor.MiddleCenter,FontStyle.Normal);
        detail.text=string.Join("\n",new[]{"Lente","Casco","Selo"}.Select(slot=>
        {
            var piece=set.Where(e=>e.slot==slot).ToArray();
            return slot+" · "+(piece.Length==0?"Vazio":relics[piece[0].index].name);
        }).ToArray());
        detail.resizeTextForBestFit=true; detail.resizeTextMinSize=11; detail.resizeTextMaxSize=17;
        Position(detail.rectTransform,new Vector2(.06f,.48f),new Vector2(.94f,.78f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var delta=MakeText(card.transform,"Set stat changes",17,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        delta.text="ATQ "+Signed(after.x-HeroAttack(selectedHero))+"    VIDA "+Signed(after.y-HeroMaxHp(selectedHero))+
            "    VEL "+Signed(after.z-HeroSpeed(selectedHero))+"\nInclui ressonância. Peças de outros navegantes são preservadas.";
        delta.resizeTextForBestFit=true; delta.resizeTextMinSize=10; delta.resizeTextMaxSize=17;
        Position(delta.rectTransform,new Vector2(.06f,.28f),new Vector2(.94f,.47f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var cancel=MakeButton(card.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,14,()=>{bestSetOpen=false;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.08f,.07f),new Vector2(.47f,.25f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(card.transform,"EQUIPAR CONJUNTO",new Color(.58f,.37f,.22f),ink,14,ApplyRecommendedSet);
        confirm.interactable=indices.Count>0 && owned.Contains(selectedHero);
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.53f,.07f),new Vector2(.92f,.25f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private NacarEquipmentRecommendation.Priority EquipmentPriority(int id)
    {
        switch(Roster[id].role)
        {
            case Role.Vanguarda: return NacarEquipmentRecommendation.Priority.Damage;
            case Role.Guardiao: return NacarEquipmentRecommendation.Priority.Defense;
            case Role.Tecela: case Role.Vigia: return NacarEquipmentRecommendation.Priority.Support;
            default: return NacarEquipmentRecommendation.Priority.Balanced;
        }
    }

    private string EquipmentPriorityLabel(int id)
    {
        switch(EquipmentPriority(id))
        {
            case NacarEquipmentRecommendation.Priority.Damage: return "ataque";
            case NacarEquipmentRecommendation.Priority.Defense: return "vida";
            case NacarEquipmentRecommendation.Priority.Support: return "velocidade";
            default: return "atributos equilibrados";
        }
    }

    private static string Signed(int value) { return value>0?"+"+value:value.ToString(); }

    private IEnumerable<NacarRelicInventory.Entry> RelicEntries()
    {
        return relics.Select((r,i)=>new NacarRelicInventory.Entry
        {index=i,owner=r.equippedHero,upgrade=r.upgrade,attack=r.attack,health=r.health,speed=r.speed,slot=r.slot,rarity=r.rarity,locked=r.locked});
    }

    private void ConfirmBulkSalvage()
    {
        if(!bulkSalvageOpen) return;
        var indices=NacarRelicInventory.SalvageCandidates(RelicEntries(),bulkSalvageRarity);
        bulkSalvageOpen=false;
        if(indices.Count==0) { RenderPage(); return; }
        int total=indices.Sum(i=>NacarEquipmentRules.SalvageValue(relics[i].rarity,relics[i].upgrade));
        for(int i=indices.Count-1;i>=0;i--) relics.RemoveAt(indices[i]);
        for(int i=0;i<relics.Count;i++) relics[i].id=i;
        shells+=total;
        relicScrollPosition=1f;
        SaveGame(); notice=indices.Count+" relíquias desmontadas. +"+total+" Conchas.";
        RenderPage();
    }

    private void RenderBulkSalvage()
    {
        string[] rarities={"Vela","Cardume","Maré","Aurora"};
        var indices=NacarRelicInventory.SalvageCandidates(RelicEntries(),bulkSalvageRarity);
        int total=indices.Sum(i=>NacarEquipmentRules.SalvageValue(relics[i].rarity,relics[i].upgrade));
        var veil=MakePanel(uiSafeRoot,"Bulk salvage",new Color(.008f,.025f,.03f,.96f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Bulk salvage confirmation");
        Position(card.rectTransform,new Vector2(.24f,.23f),new Vector2(.76f,.77f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Bulk salvage title",25,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="Desmontagem em lote";
        Position(title.rectTransform,new Vector2(.06f,.80f),new Vector2(.94f,.96f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var limit=MakeButton(card.transform,"ATÉ "+rarities[bulkSalvageRarity].ToUpper()+"  ·  ALTERAR",new Color(.12f,.27f,.29f),gold,15,
            ()=>{bulkSalvageRarity=(bulkSalvageRarity+1)%rarities.Length;RenderPage();});
        Position(limit.GetComponent<RectTransform>(),new Vector2(.18f,.60f),new Vector2(.82f,.77f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var detail=MakeText(card.transform,"Bulk salvage return",17,gold,TextAnchor.MiddleCenter,FontStyle.Normal);
        detail.text=indices.Count+" peças · +"+total+" Conchas\nPeças equipadas e aprimoradas ficam protegidas.\nA remoção é permanente.";
        Position(detail.rectTransform,new Vector2(.06f,.27f),new Vector2(.94f,.58f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var cancel=MakeButton(card.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,14,()=>{bulkSalvageOpen=false;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.08f,.07f),new Vector2(.47f,.24f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(card.transform,"DESMONTAR",new Color(.58f,.37f,.22f),ink,14,ConfirmBulkSalvage);
        confirm.interactable=indices.Count>0;
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.53f,.07f),new Vector2(.92f,.24f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void SalvageRelic(int index)
    {
        pendingRelicSalvage=-1;
        if(index<0 || index>=relics.Count) return;
        Relic relic=relics[index];
        int value=NacarEquipmentRules.SalvageValue(relic.rarity,relic.upgrade);
        if(relic.locked || !NacarEquipmentRules.CanSalvage(relic.slot,relic.equippedHero) || value<=0) return;
        string name=relic.name;
        relics.RemoveAt(index);
        for(int i=0;i<relics.Count;i++) relics[i].id=i;
        shells+=value;
        SaveGame(); notice=name+" desmontado. +"+value+" Conchas.";
        RenderPage();
    }

    private void RenderRelicSalvage()
    {
        if(pendingRelicSalvage<0 || pendingRelicSalvage>=relics.Count) return;
        int index=pendingRelicSalvage;
        Relic relic=relics[index];
        int value=NacarEquipmentRules.SalvageValue(relic.rarity,relic.upgrade);
        var veil=MakePanel(uiSafeRoot,"Salvage relic",new Color(.008f,.025f,.03f,.94f));
        equipmentDialog=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Confirm salvage");
        Position(card.rectTransform,new Vector2(.27f,.25f),new Vector2(.73f,.75f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Salvage title",25,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="Desmontar · "+relic.name;
        Position(title.rectTransform,new Vector2(.07f,.72f),new Vector2(.93f,.93f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var detail=MakeText(card.transform,"Salvage return",18,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        detail.text="+"+value+" Conchas\nA peça será removida permanentemente.";
        Position(detail.rectTransform,new Vector2(.07f,.36f),new Vector2(.93f,.71f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var cancel=MakeButton(card.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,14,()=>{pendingRelicSalvage=-1;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.08f,.09f),new Vector2(.47f,.27f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(card.transform,"DESMONTAR",new Color(.58f,.37f,.22f),ink,14,()=>SalvageRelic(index));
        confirm.interactable=value>0 && NacarEquipmentRules.CanSalvage(relic.slot,relic.equippedHero);
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.53f,.09f),new Vector2(.92f,.27f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void UpgradeRelic(int index)
    {
        pendingRelicUpgrade=-1;
        if(index<0 || index>=relics.Count) return;
        Relic relic=relics[index];
        int cost=NacarEquipmentRules.UpgradeCost(relic.upgrade);
        if(cost==0 || relic.slot=="Legado" || shells<cost) { notice="Não foi possível aprimorar a relíquia.";RenderPage();return; }
        var next=NacarEquipmentRules.Upgrade(EquipmentPiece(relic),relic.upgrade);
        shells-=cost;
        relic.attack=next.attack; relic.health=next.health; relic.speed=next.speed;
        relic.upgrade++; relic.detail=RelicDetail(relic.attack,relic.health,relic.speed);
        equipmentResonanceCache.Clear();
        SaveGame(); notice=relic.name+" aprimorado para +"+relic.upgrade+".";
        RenderPage();
    }

    private void RenderRelicUpgrade()
    {
        if(pendingRelicUpgrade<0 || pendingRelicUpgrade>=relics.Count) return;
        int index=pendingRelicUpgrade;
        Relic relic=relics[index];
        int cost=NacarEquipmentRules.UpgradeCost(relic.upgrade);
        var next=NacarEquipmentRules.Upgrade(EquipmentPiece(relic),relic.upgrade);
        var veil=MakePanel(uiSafeRoot,"Relic upgrade",new Color(.008f,.025f,.03f,.94f));
        equipmentDialog=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Upgrade relic");
        Position(card.rectTransform,new Vector2(.27f,.25f),new Vector2(.73f,.75f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Upgrade title",25,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text=relic.name+"  ·  +"+relic.upgrade+" → +"+(relic.upgrade+1);
        Position(title.rectTransform,new Vector2(.07f,.72f),new Vector2(.93f,.93f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var stats=MakeText(card.transform,"Upgrade stats",18,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        stats.text="ATQ "+relic.attack+" → "+next.attack+"    VIDA "+relic.health+" → "+next.health+"\nVEL "+relic.speed+" → "+next.speed;
        Position(stats.rectTransform,new Vector2(.07f,.45f),new Vector2(.93f,.71f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var price=MakeText(card.transform,"Upgrade price",15,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        price.text="Custo · "+cost+" Conchas  /  Saldo · "+shells;
        Position(price.rectTransform,new Vector2(.07f,.29f),new Vector2(.93f,.44f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var cancel=MakeButton(card.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,14,()=>{pendingRelicUpgrade=-1;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.08f,.09f),new Vector2(.47f,.27f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(card.transform,"APRIMORAR",new Color(.58f,.37f,.22f),ink,14,()=>UpgradeRelic(index));
        confirm.interactable=cost>0 && shells>=cost && relic.slot!="Legado";
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.53f,.09f),new Vector2(.92f,.27f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderEquipmentConfirmation()
    {
        if(pendingRelic<0 || pendingRelic>=relics.Count) return;
        int index=pendingRelic;
        Relic relic=relics[index];
        bool remove=relic.equippedHero==selectedHero;
        Vector3Int delta=EquipmentPreview(selectedHero,index);
        var veil=MakePanel(uiSafeRoot,"Equipment comparison",new Color(.008f,.025f,.03f,.94f));
        equipmentDialog=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Confirm equipment");
        Position(card.rectTransform,new Vector2(.27f,.25f),new Vector2(.73f,.75f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Relic title",25,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text=(remove?"Remover · ":"Equipar · ")+relic.name;
        Position(title.rectTransform,new Vector2(.08f,.74f),new Vector2(.92f,.92f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var comparison=MakeText(card.transform,"Stat changes",19,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        comparison.text=Roster[selectedHero].name+"  ·  "+relic.slot+"\nATQ "+Signed(delta.x)+"     VIDA "+Signed(delta.y)+"     VEL "+Signed(delta.z);
        Position(comparison.rectTransform,new Vector2(.08f,.43f),new Vector2(.92f,.73f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var note=MakeText(card.transform,"Equipment note",14,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        note.text=relic.equippedHero>=0 && !remove?"Será removido de "+Roster[relic.equippedHero].name+".":
            "A comparação inclui ressonância. Prioridade sugerida · "+EquipmentPriorityLabel(selectedHero)+".";
        note.resizeTextForBestFit=true; note.resizeTextMinSize=10; note.resizeTextMaxSize=14;
        Position(note.rectTransform,new Vector2(.08f,.30f),new Vector2(.92f,.43f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var cancel=MakeButton(card.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,14,()=>{pendingRelic=-1;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.08f,.09f),new Vector2(.47f,.27f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var confirm=MakeButton(card.transform,remove?"REMOVER":"EQUIPAR",new Color(.58f,.37f,.22f),ink,14,()=>{pendingRelic=-1;EquipRelic(index);});
        Position(confirm.GetComponent<RectTransform>(),new Vector2(.53f,.09f),new Vector2(.92f,.27f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderArmory()
    {
        var panel=MakePanel(content,"Armory",new Color(.03f,.11f,.13f,.92f));
        Position(panel.rectTransform,new Vector2(.12f,.15f),new Vector2(.88f,.87f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(panel.transform,"Armory title",32,ink,TextAnchor.MiddleLeft,FontStyle.Bold); title.text="Arsenal das Correntes";
        Position(title.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(28,-68),new Vector2(-28,-24));
        var sub=MakeText(panel.transform,"Armory sub",15,muted,TextAnchor.MiddleLeft,FontStyle.Normal); sub.text="Equipamento de "+Roster[selectedHero].name+" · ATQ +"+HeroRelicAttackBonus(selectedHero)+" · VIDA +"+HeroRelicHealthBonus(selectedHero)+" · VEL +"+(HeroSpeed(selectedHero)-Roster[selectedHero].speed)+". Uma peça por espaço.";
        Position(sub.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(28,-112),new Vector2(-28,-72));
        int matching=EquipmentResonanceCount(selectedHero);
        var resonance=MakeText(panel.transform,"Equipment resonance",14,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        resonance.text="RESSONÂNCIA  "+matching+"/3  ·  2 peças: VIDA +3%  ·  3 peças: ATQ +6%  ·  Sugestão prioriza "+EquipmentPriorityLabel(selectedHero);
        resonance.resizeTextForBestFit=true; resonance.resizeTextMinSize=10; resonance.resizeTextMaxSize=14;
        Position(resonance.rectTransform,new Vector2(0,1),new Vector2(1,1),new Vector2(0,1),new Vector2(28,-147),new Vector2(-28,-115));
        var heroButton=MakeButton(panel.transform,"TROCAR NAVEGANTE",new Color(.12f,.27f,.29f),ink,13,()=>ChangePage(Page.Crew));
        Position(heroButton.GetComponent<RectTransform>(),new Vector2(.72f,1),new Vector2(.96f,1),new Vector2(.5f,1),new Vector2(0,-72),new Vector2(0,-36));
        var recommendation=MakeButton(panel.transform,"SUGERIR CONJUNTO",
            new Color(.24f,.32f,.25f),gold,13,()=>{bestSetOpen=true;RenderPage();});
        recommendation.interactable=owned.Contains(selectedHero) && relics.Any(r=>r.equippedHero==-1 || r.equippedHero==selectedHero);
        Position(recommendation.GetComponent<RectTransform>(),new Vector2(.45f,1),new Vector2(.70f,1),new Vector2(.5f,1),new Vector2(0,-72),new Vector2(0,-36));
        string[] filters={"TODAS","NA BOLSA","NAVEGANTE","LENTE","CASCO","SELO","TRAVADAS"};
        string[] orders={"RECENTES","RARIDADE","GRAU","VELOCIDADE"};
        var filterButton=MakeButton(panel.transform,"FILTRO · "+filters[relicFilter],new Color(.10f,.24f,.25f),gold,13,()=>
        { relicFilter=(relicFilter+1)%filters.Length; relicScrollPosition=1f; RenderPage(); });
        Position(filterButton.GetComponent<RectTransform>(),new Vector2(.04f,1),new Vector2(.34f,1),new Vector2(.5f,1),new Vector2(0,-190),new Vector2(0,-151));
        var orderButton=MakeButton(panel.transform,"ORDEM · "+orders[relicOrder],new Color(.10f,.24f,.25f),gold,13,()=>
        { relicOrder=(relicOrder+1)%orders.Length; relicScrollPosition=1f; RenderPage(); });
        Position(orderButton.GetComponent<RectTransform>(),new Vector2(.36f,1),new Vector2(.69f,1),new Vector2(.5f,1),new Vector2(0,-190),new Vector2(0,-151));
        var bulk=MakeButton(panel.transform,"DESMONTAR LOTE",new Color(.40f,.25f,.20f),ink,12,()=>{bulkSalvageRarity=0;bulkSalvageOpen=true;RenderPage();});
        Position(bulk.GetComponent<RectTransform>(),new Vector2(.72f,1),new Vector2(.96f,1),new Vector2(.5f,1),new Vector2(0,-190),new Vector2(0,-151));
        var view=NacarRelicInventory.View(RelicEntries(),relicFilter,relicOrder,selectedHero);
        Transform relicList=panel.transform;
        if(view.Count==0)
        {
            var empty=MakeText(panel.transform,"Empty",20,muted,TextAnchor.MiddleCenter,FontStyle.Normal); empty.text=relics.Count==0?"Seu arsenal está vazio.\n\nAbra uma Caixa de Relíquias ou ganhe recompensas nas expedições.":"Nenhuma relíquia neste filtro.";
            Position(empty.rectTransform,new Vector2(.18f,.28f),new Vector2(.82f,.70f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var go=MakeButton(panel.transform,relics.Count==0?"ABRIR CÂMARA DE CARTAS":"VER TODAS",new Color(.66f,.42f,.25f),Color.white,16,()=>
            { if(relics.Count==0) ChangePage(Page.Summon); else { relicFilter=0; relicScrollPosition=1f; RenderPage(); } });
            Position(go.GetComponent<RectTransform>(),new Vector2(.32f,0),new Vector2(.68f,0),new Vector2(.5f,0),new Vector2(0,32),new Vector2(0,88));
        }
        else
        {
            var viewport=MakePanel(panel.transform,"Armory viewport",new Color(.025f,.08f,.09f,.35f));
            RectTransform viewportRt=viewport.rectTransform;
            Position(viewportRt,new Vector2(.035f,.055f),new Vector2(.965f,1),new Vector2(.5f,.5f),Vector2.zero,new Vector2(0,-198));
            viewport.gameObject.AddComponent<RectMask2D>();
            var scroll=viewport.gameObject.AddComponent<ScrollRect>();
            scroll.viewport=viewportRt; scroll.horizontal=false; scroll.vertical=true; scroll.movementType=ScrollRect.MovementType.Clamped; scroll.scrollSensitivity=42f;
            var list=new GameObject("Armory relic list",typeof(RectTransform));
            RectTransform listRt=list.GetComponent<RectTransform>(); listRt.SetParent(viewportRt,false);
            listRt.anchorMin=new Vector2(0,1); listRt.anchorMax=new Vector2(1,1); listRt.pivot=new Vector2(.5f,1);
            listRt.anchoredPosition=Vector2.zero; listRt.sizeDelta=new Vector2(-20f,Mathf.Max(480f,Mathf.Ceil(view.Count/3f)*150f));
            scroll.content=listRt; relicList=listRt;
            var barObject=new GameObject("Armory scroll indicator",typeof(RectTransform),typeof(Image),typeof(Scrollbar));
            RectTransform barRt=barObject.GetComponent<RectTransform>(); barRt.SetParent(viewportRt,false);
            barRt.anchorMin=new Vector2(1f,.08f); barRt.anchorMax=new Vector2(1f,.92f); barRt.pivot=new Vector2(1f,.5f);
            barRt.anchoredPosition=new Vector2(-3f,0); barRt.sizeDelta=new Vector2(5f,0);
            Image barImage=barObject.GetComponent<Image>(); barImage.color=new Color(.20f,.31f,.30f,.9f);
            Scrollbar bar=barObject.GetComponent<Scrollbar>(); bar.direction=Scrollbar.Direction.BottomToTop;
            var handleObject=new GameObject("Armory scroll handle",typeof(RectTransform),typeof(Image));
            RectTransform handleRt=handleObject.GetComponent<RectTransform>(); handleRt.SetParent(barRt,false);
            handleRt.anchorMin=Vector2.zero; handleRt.anchorMax=Vector2.one; handleRt.offsetMin=Vector2.zero; handleRt.offsetMax=Vector2.zero;
            Image handleImage=handleObject.GetComponent<Image>(); handleImage.color=gold;
            bar.targetGraphic=handleImage; bar.handleRect=handleRt;
            scroll.verticalScrollbar=bar; scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.Permanent;
            Canvas.ForceUpdateCanvases(); scroll.verticalNormalizedPosition=relicScrollPosition;
            scroll.onValueChanged.AddListener(value=>relicScrollPosition=value.y);
        }
        for(int i=0;i<view.Count;i++)
        {
            int index=view[i];
            var card=MakePanel(relicList,"Relic card",new Color(.06f,.17f,.18f,.95f));
            RectTransform cardRt=card.rectTransform;
            if(relicList!=panel.transform)
            {
                int col=i%3,row=i/3;
                cardRt.anchorMin=new Vector2(col/3f,1); cardRt.anchorMax=new Vector2((col+1)/3f,1); cardRt.pivot=new Vector2(.5f,1);
                cardRt.anchoredPosition=new Vector2(0,-row*150f-6f); cardRt.sizeDelta=new Vector2(-14f,138f);
            }
            else
            {
                float x=.05f+(i%3)*.31f; float y=.68f-(i/3)*.27f;
                Position(cardRt,new Vector2(x,y-.22f),new Vector2(x+.28f,y),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            }
            var name=MakeText(card.transform,"Relic name",19,ink,TextAnchor.MiddleLeft,FontStyle.Bold); name.text=relics[index].rarity+"  ·  "+relics[index].name+" +"+relics[index].upgrade;
            name.resizeTextForBestFit=true; name.resizeTextMinSize=11; name.resizeTextMaxSize=19;
            Position(name.rectTransform,new Vector2(0,.55f),new Vector2(1,1),new Vector2(0,1),new Vector2(14,0),new Vector2(-12,-8));
            Relic relic=relics[index];
            var detail=MakeText(card.transform,"Relic detail",13,gold,TextAnchor.MiddleLeft,FontStyle.Normal); detail.text=relic.slot=="Legado"?relic.detail:"ESPAÇO "+relic.slot+"  ·  "+relic.detail;
            Position(detail.rectTransform,new Vector2(0,.30f),new Vector2(.72f,.52f),new Vector2(0,1),new Vector2(14,0),new Vector2(-4,0));
            var protect=MakeButton(card.transform,relic.locked?"DESTRAVAR":"TRAVAR",relic.locked?new Color(.43f,.34f,.19f):new Color(.13f,.25f,.27f),gold,10,()=>
            {
                if(index<0 || index>=relics.Count) return;
                relics[index].locked=!relics[index].locked;
                SaveGame(); RenderPage();
            });
            protect.interactable=relic.slot!="Legado";
            Position(protect.GetComponent<RectTransform>(),new Vector2(.74f,.32f),new Vector2(.96f,.54f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            string state=relic.equippedHero==-2?"BÔNUS LEGADO":relic.equippedHero==selectedHero?"REMOVER":relic.equippedHero>=0?"USADO · "+Roster[relic.equippedHero].name:"EQUIPAR";
            var action=MakeButton(card.transform,state,new Color(.16f,.34f,.34f),ink,11,()=>{pendingRelic=index;RenderPage();});
            action.interactable=relic.equippedHero!=-2;
            Position(action.GetComponent<RectTransform>(),new Vector2(.04f,.02f),new Vector2(.46f,.29f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var upgrade=MakeButton(card.transform,relic.upgrade>=NacarEquipmentRules.MaxUpgrade?"MÁX.":"+"+(relic.upgrade+1),
                new Color(.30f,.25f,.40f),ink,11,()=>{pendingRelicUpgrade=index;RenderPage();});
            upgrade.interactable=relic.slot!="Legado" && relic.upgrade<NacarEquipmentRules.MaxUpgrade;
            Position(upgrade.GetComponent<RectTransform>(),new Vector2(.49f,.02f),new Vector2(.70f,.29f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var salvage=MakeButton(card.transform,"DESMONTAR",new Color(.40f,.25f,.20f),ink,9,()=>{pendingRelicSalvage=index;RenderPage();});
            var salvageText=salvage.GetComponentInChildren<Text>();
            if(salvageText!=null) { salvageText.resizeTextForBestFit=true; salvageText.resizeTextMinSize=7; salvageText.resizeTextMaxSize=9; }
            salvage.interactable=!relic.locked && NacarEquipmentRules.CanSalvage(relic.slot,relic.equippedHero) && NacarEquipmentRules.SalvageValue(relic.rarity,relic.upgrade)>0;
            Position(salvage.GetComponent<RectTransform>(),new Vector2(.73f,.02f),new Vector2(.96f,.29f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        if(bestSetOpen) RenderRecommendedSet();
        else if(bulkSalvageOpen) RenderBulkSalvage();
        else if(pendingRelic>=0) RenderEquipmentConfirmation();
        else if(pendingRelicUpgrade>=0) RenderRelicUpgrade();
        else if(pendingRelicSalvage>=0) RenderRelicSalvage();
    }

    private void RenderCodex()
    {
        var title=MakeText(content,"Codex title",34,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
        title.text="Códice de Navegantes";
        Position(title.rectTransform,new Vector2(.06f,.79f),new Vector2(.70f,.86f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var subtitle=MakeText(content,"Codex subtitle",16,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        subtitle.text="Cada retrato guarda uma rota. Descubra a tripulação completa.";
        Position(subtitle.rectTransform,new Vector2(.06f,.73f),new Vector2(.85f,.78f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        string tracking=fragmentTarget>=0 && fragmentTarget<Roster.Length
            ?Roster[fragmentTarget].name+" · "+fragmentCounts[fragmentTarget]+" / "+NacarFragmentHunt.Required(Roster[fragmentTarget].rarity)
            :"Escolha um navegante para rastrear fragmentos nas expedições.";
        var trackingText=MakeText(content,"Rastreamento",13,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        trackingText.text="RASTREAMENTO  ·  "+tracking;
        Position(trackingText.rectTransform,new Vector2(.06f,.86f),new Vector2(.94f,.92f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        string[] ownershipLabels={"TODOS","RECRUTADOS","NÃO RECRUTADOS"};
        var roleFilter=MakeButton(content,codexRoleFilter<0?"FUNÇÃO  ·  TODAS":"FUNÇÃO  ·  "+((Role)codexRoleFilter).ToString().ToUpper(),
            new Color(.09f,.23f,.24f),gold,13,()=>{codexRoleFilter=codexRoleFilter>=3?-1:codexRoleFilter+1;codexScrollPosition=1f;RenderPage();});
        Position(roleFilter.GetComponent<RectTransform>(),new Vector2(.06f,.64f),new Vector2(.25f,.72f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var ownershipFilter=MakeButton(content,"COLEÇÃO  ·  "+ownershipLabels[codexOwnershipFilter],
            new Color(.09f,.23f,.24f),gold,13,()=>{codexOwnershipFilter=(codexOwnershipFilter+1)%3;codexScrollPosition=1f;RenderPage();});
        Position(ownershipFilter.GetComponent<RectTransform>(),new Vector2(.26f,.64f),new Vector2(.47f,.72f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var sort=MakeButton(content,CollectionSortLabel(codexSort),new Color(.09f,.23f,.24f),gold,13,()=>{codexSort=(codexSort+1)%3;codexScrollPosition=1;RenderPage();});
        Position(sort.GetComponent<RectTransform>(),new Vector2(.48f,.64f),new Vector2(.60f,.72f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var search=MakeCollectionSearch(content,codexSearch,value=>{codexSearch=value;codexScrollPosition=1;RenderPage();});
        Position(search.GetComponent<RectTransform>(),new Vector2(.61f,.64f),new Vector2(.81f,.72f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var visible=SortCollection(Roster.Where(h=>(codexRoleFilter<0 || (int)h.role==codexRoleFilter) &&
            (codexOwnershipFilter==0 || (codexOwnershipFilter==1)==owned.Contains(h.id)) &&
            HeroMatches(h,codexSearch)).Select(h=>h.id),codexSort).Select(id=>Roster[id]).ToList();
        var count=MakeText(content,"Codex count",14,muted,TextAnchor.MiddleRight,FontStyle.Bold);
        count.text=visible.Count+" / "+Roster.Length;
        Position(count.rectTransform,new Vector2(.82f,.64f),new Vector2(.93f,.72f),new Vector2(1,.5f),Vector2.zero,Vector2.zero);
        var viewport=MakePanel(content,"Codex viewport",new Color(.01f,.04f,.045f,.025f));
        Position(viewport.rectTransform,new Vector2(.06f,.15f),new Vector2(.91f,.62f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        viewport.gameObject.AddComponent<Mask>().showMaskGraphic=false;
        var scroll=viewport.gameObject.AddComponent<ScrollRect>();
        scroll.horizontal=false; scroll.vertical=true; scroll.movementType=ScrollRect.MovementType.Clamped;
        var list=new GameObject("Codex cards",typeof(RectTransform));
        list.transform.SetParent(viewport.transform,false);
        var rect=list.GetComponent<RectTransform>();
        const float rowHeight=146f;
        const int columns=4;
        float height=Mathf.Max(rowHeight,Mathf.CeilToInt(visible.Count/(float)columns)*rowHeight);
        Position(rect,new Vector2(0,1),new Vector2(1,1),new Vector2(.5f,1),new Vector2(0,-height),Vector2.zero);
        scroll.content=rect; scroll.viewport=viewport.rectTransform;
        for(int i=0;i<visible.Count;i++)
        {
            Hero h=visible[i]; int id=h.id; bool recruited=owned.Contains(id);
            var card=MakeButton(rect,"",recruited?new Color(.07f,.20f,.20f,.98f):new Color(.06f,.12f,.14f,.95f),ink,13,
                ()=>{codexSelected=id;RenderPage();});
            int col=i%columns,row=i/columns;
            float top=-row*rowHeight;
            Position(card.GetComponent<RectTransform>(),new Vector2(col/(float)columns,1),new Vector2((col+1)/(float)columns,1),
                new Vector2(.5f,1),new Vector2(3,top-rowHeight+5),new Vector2(-3,top-3));
            var label=card.GetComponentInChildren<Text>();
            label.text=h.name+"\n"+h.rarity+" · "+h.role+"\n"+(recruited?"Recrutado":"Por descobrir");
            label.alignment=TextAnchor.MiddleLeft; label.fontSize=13;
            Position(label.rectTransform,new Vector2(.40f,0),Vector2.one,new Vector2(0,.5f),new Vector2(2,2),new Vector2(-3,-2));
            AddPortrait(card.transform,h,new Vector2(.025f,.09f),new Vector2(.38f,.91f));
            var mark=MakePanel(card.transform,"Rarity",RarityColor(h.rarity)); mark.raycastTarget=false;
            Position(mark.rectTransform,new Vector2(.385f,.14f),new Vector2(.394f,.86f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        if(visible.Count==0)
        {
            var empty=MakeText(rect,"Empty collection",18,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
            empty.text="Nenhum navegante corresponde aos filtros.";
            Stretch(empty.rectTransform,0,0,0,0);
        }
        var track=MakePanel(content,"Codex scroll track",new Color(.015f,.055f,.06f,.90f));
        Position(track.rectTransform,new Vector2(.92f,.15f),new Vector2(.93f,.62f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var handle=MakePanel(track.transform,"Codex scroll handle",new Color(.72f,.59f,.36f,.92f));
        Stretch(handle.rectTransform,0,0,0,0);
        var bar=track.gameObject.AddComponent<Scrollbar>(); bar.direction=Scrollbar.Direction.BottomToTop;
        bar.handleRect=handle.rectTransform; bar.targetGraphic=handle;
        scroll.verticalScrollbar=bar; scroll.verticalScrollbarVisibility=ScrollRect.ScrollbarVisibility.AutoHide;
        Canvas.ForceUpdateCanvases();
        scroll.verticalNormalizedPosition=codexScrollPosition;
        scroll.onValueChanged.AddListener(value=>codexScrollPosition=value.y);
        if(codexSelected>=0 && codexSelected<Roster.Length) RenderCodexDetail(Roster[codexSelected]);
    }

    private void RenderCodexDetail(Hero h)
    {
        var veil=MakePanel(content,"Codex detail veil",new Color(.01f,.03f,.04f,.86f));
        Stretch(veil.rectTransform,0,0,0,0);
        var panel=MakeFramedPanel(veil.transform,"Codex detail");
        Position(panel.rectTransform,new Vector2(.20f,.17f),new Vector2(.80f,.84f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        if(!AddHeroShowcase(panel.transform,h,new Vector2(.035f,.25f),new Vector2(.375f,.94f),false))
            AddPortrait(panel.transform,h,new Vector2(.05f,.22f),new Vector2(.36f,.91f));
        else
        {
            var hint=MakeText(panel.transform,"Codex rotation hint",10,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
            hint.text="ARRASTE PARA GIRAR"; hint.raycastTarget=false;
            Position(hint.rectTransform,new Vector2(.035f,.23f),new Vector2(.375f,.26f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var name=MakeText(panel.transform,"Name",28,ink,TextAnchor.MiddleLeft,FontStyle.Bold); name.text=h.name;
        Position(name.rectTransform,new Vector2(.40f,.79f),new Vector2(.95f,.92f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var traits=MakeText(panel.transform,"Traits",15,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        traits.text=h.rarity+" · "+h.role+" · "+h.affinity+"\n"+h.faction;
        Position(traits.rectTransform,new Vector2(.40f,.64f),new Vector2(.95f,.79f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var bio=MakeText(panel.transform,"Biography",16,ink,TextAnchor.UpperLeft,FontStyle.Normal);
        bio.text=h.title+"\n"+h.biography+"\nPassiva: "+NacarPassiveRules.Description(h.passive);
        Position(bio.rectTransform,new Vector2(.40f,.32f),new Vector2(.95f,.63f),new Vector2(0,1),Vector2.zero,Vector2.zero);
        var skill=MakeText(panel.transform,"Skill",15,gold,TextAnchor.MiddleLeft,FontStyle.Bold); skill.text="TÉCNICA  ·  "+h.skill;
        Position(skill.rectTransform,new Vector2(.40f,.20f),new Vector2(.95f,.32f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        bool recruited=owned.Contains(h.id);
        if(!recruited)
        {
            int required=NacarFragmentHunt.Required(h.rarity);
            fragmentCounts.TryGetValue(h.id,out int fragments);
            var progress=MakeText(panel.transform,"Fragmentos",13,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
            progress.text="FRAGMENTOS  ·  "+fragments+" / "+required+(fragmentTarget==h.id?"  ·  ALVO ATIVO":"");
            Position(progress.rectTransform,new Vector2(.05f,.17f),new Vector2(.39f,.23f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            var target=MakeButton(panel.transform,NacarFragmentHunt.CanRecruit(fragments,required,false)?"RECRUTAR POR FRAGMENTOS":
                fragmentTarget==h.id?"ALVO ATIVO":"RASTREAR FRAGMENTOS",new Color(.12f,.30f,.32f),gold,12,()=>SelectFragmentTarget(h.id));
            Position(target.GetComponent<RectTransform>(),new Vector2(.40f,.20f),new Vector2(.95f,.30f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            target.interactable=fragmentTarget!=h.id || NacarFragmentHunt.CanRecruit(fragments,required,false);
            skill.text="TÉCNICA  ·  "+h.skill;
            Position(skill.rectTransform,new Vector2(.40f,.31f),new Vector2(.95f,.39f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            Position(bio.rectTransform,new Vector2(.40f,.40f),new Vector2(.95f,.63f),new Vector2(0,1),Vector2.zero,Vector2.zero);
        }
        var close=MakeButton(panel.transform,"FECHAR",new Color(.09f,.23f,.24f),gold,14,()=>{codexSelected=-1;RenderPage();});
        Position(close.GetComponent<RectTransform>(),new Vector2(.05f,.05f),new Vector2(.36f,.17f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var action=MakeButton(panel.transform,recruited?"ABRIR TRIPULAÇÃO":"RECRUTAR · "+NacarRecruitExchange.Cost(h.rarity)+" PÉROLAS",new Color(.55f,.34f,.20f),Color.white,14,()=>{
            codexSelected=-1;
            if(recruited){selectedHero=h.id;crewRoleFilter=-1;crewSearch="";crewScrollPosition=1;ChangePage(Page.Crew);}
            else { pendingRecruit=h.id; codexSelected=h.id; RenderPage(); }
        });
        Position(action.GetComponent<RectTransform>(),new Vector2(.40f,.05f),new Vector2(.95f,.17f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        if(pendingRecruit==h.id && !recruited)
        {
            var confirmVeil=MakePanel(uiSafeRoot,"Recruit confirmation",new Color(.008f,.025f,.03f,.96f));
            recruitDialog=confirmVeil.gameObject;
            Stretch(confirmVeil.rectTransform,0,0,0,0);
            var confirmCard=MakeFramedPanel(confirmVeil.transform,"Recruit navigator");
            Position(confirmCard.rectTransform,new Vector2(.25f,.25f),new Vector2(.75f,.75f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            int cost=NacarRecruitExchange.Cost(h.rarity);
            var prompt=MakeText(confirmCard.transform,"Recruit cost",22,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
            prompt.text="Recrutar "+h.name+"?\n"+cost+" PÉROLAS  ·  SALDO "+pearls;
            Position(prompt.rectTransform,new Vector2(.08f,.40f),new Vector2(.92f,.90f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var cancel=MakeButton(confirmCard.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,14,()=>{pendingRecruit=-1;RenderPage();});
            Position(cancel.GetComponent<RectTransform>(),new Vector2(.08f,.10f),new Vector2(.46f,.34f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var confirm=MakeButton(confirmCard.transform,"CONFIRMAR",new Color(.55f,.34f,.20f),ink,14,()=>ConfirmDirectRecruit(h.id));
            confirm.interactable=NacarRecruitExchange.CanRecruit(h.rarity,owned.Contains(h.id),pearls);
            Position(confirm.GetComponent<RectTransform>(),new Vector2(.54f,.10f),new Vector2(.92f,.34f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
    }

    private void RegisterFragmentDiscovery(int id)
    {
        if(!owned.Contains(id)) owned.Add(id);
        fragmentCounts[id]=0;
        if(fragmentTarget==id) fragmentTarget=-1;
    }

    private void SelectFragmentTarget(int id)
    {
        if(id<0 || id>=Roster.Length || owned.Contains(id)) return;
        fragmentCounts.TryGetValue(id,out int fragments);
        if(NacarFragmentHunt.CanRecruit(fragments,NacarFragmentHunt.Required(Roster[id].rarity),false))
        {
            RegisterFragmentDiscovery(id);
            pendingRecruit=-1; codexSelected=-1; selectedHero=id;
            revealHeroId=id; revealDuplicate=false; revealFromPearlExchange=false; revealDirectRecruit=true; revealFromFragments=true;
            savedReveal=new PendingReveal{hero=id,direct=true,fragments=true};
            PlaySfx("ui-recruit-reveal-v01"); PersistReveal();
            page=Page.Summon; SetWorldMode(true); RenderPage();
            return;
        }
        fragmentTarget=id;
        SaveGame(); notice="Rastreamento ativo · conclua expedições para obter fragmentos."; RenderPage();
    }

    private void ConfirmDirectRecruit(int id)
    {
        if(id<0 || id>=Roster.Length || pendingRecruit!=id) return;
        Hero hero=Roster[id];
        if(!NacarRecruitExchange.TryRecruit(hero.rarity,id,owned,ref pearls)) return;
        RegisterFragmentDiscovery(id);
        pendingRecruit=-1; codexSelected=-1; selectedHero=id;
        revealHeroId=id; revealDuplicate=false; revealFromPearlExchange=false; revealDirectRecruit=true;
        revealFromFragments=false;
        savedReveal=new PendingReveal{hero=id,direct=true};
        PlaySfx("ui-recruit-reveal-v01"); PersistReveal();
        page=Page.Summon; SetWorldMode(true); RenderPage();
    }

    private void RenderExpedition()
    {
        RenderBattle();
    }

    private void StartBattle()
    {
        if(checkpoint!=null)
        {
            if(RestoreBattleCheckpoint()) return;
        }
        RefreshEnergy();
        if(energy<ExpeditionEnergyCost)
        {
            battleStarted=false;
            huntActive=false;
            page=Page.Bastion;
            notice="Energia insuficiente. A expedição requer "+ExpeditionEnergyCost+"; recupera 1 a cada 10 minutos.";
            SetWorldMode(false);
            return;
        }
        ClearBattleCheckpoint();
        energy-=ExpeditionEnergyCost;
        combatHistory.Clear(); combatHistoryOpen=false;
        performance.Reset();
        battleSession++;
        playerResolving=false;
        battleStarted=true;
        revivalUsed=false;
        round=1; campaignWave=1; roundTurnOrder.Clear();
        combatTurnMeters.Clear(); actorsThisRound.Clear(); activeTurnActor=int.MinValue; enemyPhase=false;
        enemyHp=GetWaveEnemyHealth(campaignWave);
        enemiesAlive=enemyHp.Count(h=>h>0);
        Array.Clear(enemyDragTurns,0,enemyDragTurns.Length); Array.Clear(enemyFractureTurns,0,enemyFractureTurns.Length);
        markedEnemy=-1;
        bossAttackCharged=false;
        bossChargeActorsNeeded.Clear();
        ClearBossChargeVisual();
        for(int i=0;i<enemySkillCooldown.Length;i++) enemySkillCooldown[i]=2;
        foreach(int id in Roster.Select(h=>h.id)) wardPoints[id]=0;
        wardSources.Clear();
        foreach(var h in Roster) heroHp[h.id]=HeroMaxHp(h.id);
        guarding.Clear();
        skillCooldown.Clear(); tacticalCooldown.Clear();
        foreach(int id in crew){skillCooldown[id]=0; tacticalCooldown[id]=0;}
        ApplyEnemyArrivalTempo();
        PrepareRoundTurnOrder();
        CreateBattleActors();
        enemyPhase=activeTurnActor<0;
        // The active-turn panel already announces whose action begins. A
        // persistent toast here sits over the battle controls until the first
        // action resolves, so keep the opening HUD clear.
        notice="";
        SaveBattleCheckpoint();
        if(enemyPhase) StartCoroutine(EnemyTurn(-activeTurnActor-1));
    }

    private void CreateBattleActors()
    {
        foreach(int id in wardVisuals.Keys.ToArray()) ClearWardVisual(id);
        foreach(var actor in actors) if(actor.root!=null) Destroy(actor.root.gameObject);
        actors.Clear();
        for(int i=0;i<crew.Count && i<3;i++)
        {
            int id=crew[i];
            Vector3 pos=NacarFormation.FitCauseway(NacarFormation.Crew(i),FormationWidthScale())+new Vector3(CampaignLateralOffset(),0f,CampaignPathOffset());
            VisualActor actor=BuildHeroModel(id,pos,false);
            if(!actor.billboard)
            {
                // Authored models face local -Z. Turn toward the opposing line,
                // retaining a slight camera-facing angle for silhouette readability.
                Vector3 target=new Vector3(CampaignLateralOffset(),0f,3.1f+CampaignPathOffset());
                Quaternion facing=BattleFacing(target-pos);
                Quaternion towardCamera=BattleFacing(gameCamera==null?Vector3.back:gameCamera.transform.position-pos);
                actor.baseRotation=Quaternion.Slerp(facing,towardCamera,.22f);
                actor.root.rotation=actor.baseRotation;
            }
            NacarRegionalLighting.SetActorLayer(actor.root);
            actors.Add(actor);
        }
        CreateEnemyActors();
        foreach(var actor in actors) if(actor.root!=null)
            actor.root.gameObject.SetActive(actor.enemy || !heroHp.ContainsKey(actor.id) || heroHp[actor.id]>0);
        foreach(int id in crew) if(wardPoints.ContainsKey(id) && wardPoints[id]>0 && heroHp.ContainsKey(id) && heroHp[id]>0) SyncWardVisual(id);
    }

    // Keep the same crew objects and their animation state throughout a route.
    private void ReplaceWaveEnemies()
    {
        for(int i=actors.Count-1;i>=0;i--)
        {
            if(!actors[i].enemy) continue;
            if(actors[i].root!=null) { actors[i].root.gameObject.SetActive(false); Destroy(actors[i].root.gameObject); }
            actors.RemoveAt(i);
        }
        CreateEnemyActors();
    }

    private void CreateEnemyActors()
    {
        for(int i=0;i<enemyHp.Length;i++)
        {
            if(enemyHp[i]<=0) continue;
            Vector3 pos=NacarFormation.FitCauseway(NacarFormation.Enemy(i),FormationWidthScale())+new Vector3(CampaignLateralOffset(),0f,CampaignPathOffset());
            CampaignRegionRecord region=CurrentBattleRegion();
            if(region!=null && (region.key=="tormentas" || region.key=="espiral") && EnemyArchetype(i,campaignWave)!=0)
            {
                // Wide fins need lateral clearance from the foreground crew.
                pos.x=CampaignLateralOffset()+(i==0?-2.65f:i==1?2.65f:4.1f);
                pos.z-=.45f;
            }
            VisualActor actor=BuildEnemyModel(i,pos);
            if(!actor.billboard)
            {
                Vector3 target=new Vector3(-1.5f+CampaignLateralOffset(),0f,-1.4f+CampaignPathOffset());
                actor.baseRotation=BattleFacing(target-pos);
                actor.root.rotation=actor.baseRotation;
            }
            NacarRegionalLighting.SetActorLayer(actor.root);
            actors.Add(actor);
        }
    }

    private static Quaternion BattleFacing(Vector3 direction)
    {
        direction.y=0f;
        if(direction.sqrMagnitude<.0001f) return Quaternion.identity;
        return Quaternion.LookRotation(-direction.normalized,Vector3.up);
    }

    // Imported FBX files have different unit conventions. Fit the visible
    // geometry to the catalog height and ground it at the actor's origin.
    private static void FitBattleModel(Transform model,float height)
    {
        var renderers=model.GetComponentsInChildren<Renderer>(true).Where(r=>r.enabled).ToArray();
        if(renderers.Length==0 || height<=0f) return;
        Bounds BoundsOfModel()
        {
            Bounds b=renderers[0].bounds;
            for(int i=1;i<renderers.Length;i++) b.Encapsulate(renderers[i].bounds);
            return b;
        }
        Bounds bounds=BoundsOfModel();
        if(bounds.size.y<.01f) return;
        float floor=model.position.y;
        model.localScale*=height/bounds.size.y;
        bounds=BoundsOfModel();
        model.position+=Vector3.up*(floor-bounds.min.y);
    }

    private VisualActor BuildHeroModel(int id,Vector3 position,bool preview,Transform parent=null,float displayScale=1f)
    {
        Hero h=Roster[id];
        Transform modelParent=parent!=null?parent:arenaWorld.transform;
        // Nemi's reference asset has its own fitted costume and astrolabe.
        // Other navigators use the prefabs declared in the roster.
        bool useRepresentativeCharacter=id==0;
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        useRepresentativeCharacter |= useReferenceActorsForVisualReview;
#endif
        if(useRepresentativeCharacter)
        {
            var prototype=LoadRepresentativeModel();
            if(prototype!=null)
            {
                var representativeRoot=new GameObject("Navegante 3D - "+h.name).transform;
                representativeRoot.SetParent(modelParent,false);
                representativeRoot.localPosition=position;
                var model=Instantiate(prototype,representativeRoot,false).transform;
                model.localPosition=Vector3.zero;
                model.localRotation=Quaternion.identity;
                model.localScale=Vector3.one;
                var renderers=model.GetComponentsInChildren<Renderer>(true);
                if(renderers.Length>0)
                {
                    Bounds bounds=renderers[0].bounds;
                    foreach(var renderer in renderers) bounds.Encapsulate(renderer.bounds);
                    Vector3 foot=representativeRoot.InverseTransformPoint(new Vector3(bounds.center.x,bounds.min.y,bounds.center.z));
                    float factor=2.85f/Mathf.Max(.01f,bounds.size.y);
                    model.localPosition=-foot*factor;
                    model.localScale=Vector3.one*factor;
                }
                representativeRoot.localScale=Vector3.one*displayScale;
                ApplyRepresentativeSurface(model,h.color,false);
                var animator=model.GetComponentInChildren<Animator>(true);
                if(animator!=null) animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                AddIllustratedGroundShadow(representativeRoot,false,true);
                return new VisualActor{root=representativeRoot,home=position,baseScale=representativeRoot.localScale,baseRotation=representativeRoot.rotation,phase=id*.85f,id=id,enemy=false,billboard=false};
            }
        }
        if(!string.IsNullOrWhiteSpace(h.riggedModelResource))
        {
            GameObject prefab;
            if(!heroModelCache.TryGetValue(h.riggedModelResource,out prefab))
            {
                prefab=Resources.Load<GameObject>(h.riggedModelResource);
                heroModelCache[h.riggedModelResource]=prefab;
            }
            if(prefab!=null)
            {
                Transform model=Instantiate(prefab,modelParent,false).transform;
                model.name="Navegante 3D - "+h.name;
                model.localPosition=position;
                model.localRotation=Quaternion.identity;
                model.localScale=Vector3.one*h.riggedModelScale*displayScale;
                NacarCharacterSurfaces.Apply(model);
                if(!preview) FitBattleModel(model,2.85f*Mathf.Max(.1f,h.riggedModelScale/1.5f));
                Animator animator=model.GetComponentInChildren<Animator>(true);
                if(animator!=null) animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                AddIllustratedGroundShadow(model,false,true);
                return new VisualActor{root=model,home=position,baseScale=model.localScale,baseRotation=model.rotation,phase=id*.85f,id=id,enemy=false,billboard=false};
            }
            Debug.LogWarning("Modelo 3D ausente para "+h.name+": "+h.riggedModelResource);
        }
        Texture2D fullBody=LoadHeroBattleArt(id);
        float pixelsPerUnit=(id==3 || id==5 || id==10)?400f:320f;
        // Keep the crew visually dominant against the arena without changing
        // the camera framing used by the mobile layout.
        if(fullBody!=null) return BuildIllustratedActor(modelParent,"Navegante - "+h.name,id,position,fullBody,false,preview?displayScale:1.34f,pixelsPerUnit);
        var root=new GameObject("Navegante - "+h.name).transform;
        root.SetParent(modelParent,false); root.localPosition=position; root.localRotation=Quaternion.Euler(0,0,0); root.localScale=Vector3.one*(preview?displayScale:1.14f);
        Color cloth=h.color;
        Color shadow=Color.Lerp(cloth,new Color(.035f,.10f,.12f),.42f);
        Color metal=Color.Lerp(new Color(.72f,.68f,.55f),h.color,.2f);
        Color skin=new Color(.72f,.54f,.39f);
        Primitive(PrimitiveType.Cylinder,"Pearl-footed stance",root,new Vector3(0,.06f,0),new Vector3(.92f,.09f,.82f),Color.Lerp(cloth,Color.white,.2f),.72f);
        SailCapeMesh("Split-tail sail mantle",root,shadow);
        Primitive(PrimitiveType.Cube,"Wake-thread cape stitch",root,new Vector3(0,1.00f,-.405f),new Vector3(.055f,.92f,.025f),metal,.78f);
        for(int side=-1;side<=1;side+=2)
            Primitive(PrimitiveType.Sphere,"Cape-shell pin",root,new Vector3(side*.20f,1.79f,-.31f),new Vector3(.12f,.10f,.07f),metal,.82f);
        RevolvedMeshPart("Tailored tidecoat",root,new Vector3(0,0,0),new[]{new Vector3(.48f,.38f,.28f),new Vector3(.78f,.53f,.35f),new Vector3(1.08f,.43f,.31f),new Vector3(1.34f,.36f,.28f),new Vector3(1.70f,.48f,.31f),new Vector3(1.88f,.31f,.24f)},10,cloth,.3f);
        Primitive(PrimitiveType.Cube,"Split sail tabard",root,new Vector3(-.20f,.72f,.31f),new Vector3(.23f,.52f,.08f),cloth,.24f);
        Primitive(PrimitiveType.Cube,"Split sail tabard",root,new Vector3(.20f,.72f,.31f),new Vector3(.23f,.52f,.08f),Color.Lerp(cloth,Color.white,.16f),.24f);
        Primitive(PrimitiveType.Cube,"Cross-current chestguard",root,new Vector3(0,1.53f,.31f),new Vector3(.46f,.47f,.12f),Color.Lerp(shadow,metal,.46f),.56f);
        Primitive(PrimitiveType.Cube,"Gilt waist clasp",root,new Vector3(0,1.05f,.27f),new Vector3(.34f,.15f,.10f),metal,.74f);
        for(int side=-1;side<=1;side+=2)
        {
            Primitive(PrimitiveType.Capsule,"Legging",root,new Vector3(side*.19f,.57f,.01f),new Vector3(.18f,.46f,.2f),shadow,.16f);
            Primitive(PrimitiveType.Cube,"Deck boot",root,new Vector3(side*.20f,.15f,.15f),new Vector3(.32f,.24f,.48f),new Color(.17f,.20f,.20f),.23f);
            Primitive(PrimitiveType.Capsule,"Sleeve",root,new Vector3(side*.48f,1.50f,.01f),new Vector3(.20f,.48f,.21f),cloth,.22f);
            var pauldron=Primitive(PrimitiveType.Sphere,"Brass-shell pauldron",root,new Vector3(side*.48f,1.78f,0),new Vector3(.34f,.22f,.34f),metal,.66f);
            Primitive(PrimitiveType.Cube,"Forearm tideguard",root,new Vector3(side*.55f,1.27f,.20f),new Vector3(.25f,.18f,.22f),metal,.58f);
            Primitive(PrimitiveType.Sphere,"Gloved hand",root,new Vector3(side*.52f,1.18f,.12f),new Vector3(.19f,.17f,.18f),skin,.18f);
        }
        Primitive(PrimitiveType.Sphere,"Nacre compass brooch",root,new Vector3(0,1.58f,.34f),new Vector3(.17f,.19f,.08f),new Color(.48f,.94f,.86f),.91f);
        if(h.id==6) for(int i=0;i<3;i++) Primitive(PrimitiveType.Capsule,"Saelu wind-feather",root,new Vector3(-.52f+i*.08f,1.77f,-.22f),new Vector3(.06f,.34f,.06f),new Color(.76f,.78f,.71f),.22f);
        if(h.id==7) for(int side=-1;side<=1;side+=2) Primitive(PrimitiveType.Sphere,"Maela coral pauldron",root,new Vector3(side*.53f,1.86f,.03f),new Vector3(.28f,.20f,.24f),new Color(.84f,.55f,.39f),.32f);
        if(h.id==9) for(int i=0;i<3;i++) Primitive(PrimitiveType.Sphere,"Amaru shell ridge",root,new Vector3(.91f,1.12f+i*.28f,.35f),new Vector3(.16f,.13f,.08f),Color.Lerp(h.color,Color.white,.35f),.62f);
        if(h.id==11) { var prism=Primitive(PrimitiveType.Cube,"Iara skyglass prism",root,new Vector3(-.24f,2.48f,.28f),new Vector3(.14f,.27f,.12f),new Color(.52f,.91f,.91f),.9f); prism.transform.rotation=Quaternion.Euler(0,0,26); AddWorldGlow(prism.GetComponent<Renderer>(),new Color(.28f,.76f,.82f)); }
        Primitive(PrimitiveType.Capsule,"Neck",root,new Vector3(0,2.03f,.02f),new Vector3(.16f,.19f,.16f),skin,.12f);
        Primitive(PrimitiveType.Sphere,"Face",root,new Vector3(0,2.28f,.08f),new Vector3(.37f,.41f,.32f),skin,.18f);
        if(h.role==Role.Guardiao)
        {
            Primitive(PrimitiveType.Sphere,"Harbor-guard helm",root,new Vector3(0,2.49f,-.04f),new Vector3(.42f,.37f,.38f),metal,.62f);
            Primitive(PrimitiveType.Cube,"Helm nose ridge",root,new Vector3(0,2.29f,.36f),new Vector3(.12f,.40f,.11f),shadow,.36f);
        }
        else
        {
            Primitive(PrimitiveType.Sphere,"Wind-woven hood",root,new Vector3(0,2.48f,-.08f),new Vector3(.43f,.37f,.38f),id==1?new Color(.20f,.18f,.16f):shadow,.14f);
            var brow=RevolvedMeshPart("Tideglass hood brow",root,new Vector3(0,0,0),new[]{new Vector3(2.36f,.39f,.23f),new Vector3(2.48f,.33f,.20f),new Vector3(2.56f,.10f,.08f)},10,metal,.72f);
        }
        for(int side=-1;side<=1;side+=2)
            Primitive(PrimitiveType.Sphere,"Pearl eye",root,new Vector3(side*.115f,2.30f,.373f),new Vector3(.052f,.052f,.026f),new Color(.10f,.28f,.28f),.78f);
        AddHeroWeapon(root,h,metal);
        return new VisualActor{root=root,home=position,phase=id*.85f,id=id,enemy=false};
    }

    private void AddHeroWeapon(Transform root,Hero h,Color metal)
    {
        float x=.69f;
        if(h.role==Role.Guardiao)
        {
            Primitive(PrimitiveType.Cylinder,"Tideward shield grip",root,new Vector3(.65f,1.05f,.12f),new Vector3(.085f,.48f,.085f),metal,.66f);
            var shield=Primitive(PrimitiveType.Cube,"Tideward shell shield",root,new Vector3(.70f,1.43f,.25f),new Vector3(.58f,.82f,.16f),Color.Lerp(h.color,metal,.35f),.58f);
            shield.transform.rotation=Quaternion.Euler(0,0,-10);
            Primitive(PrimitiveType.Sphere,"Shield pearl",root,new Vector3(.70f,1.43f,.35f),new Vector3(.18f,.18f,.07f),new Color(.57f,.95f,.86f),.93f);
            return;
        }
        if(h.id==10)
        {
            var haft=Primitive(PrimitiveType.Cylinder,"Ruun forge-hammer haft",root,new Vector3(x,1.18f,.10f),new Vector3(.08f,1.03f,.08f),new Color(.25f,.19f,.15f),.48f);
            haft.transform.rotation=Quaternion.Euler(0,0,-12);
            var head=Primitive(PrimitiveType.Cube,"Ruun cloud-forge hammer",root,new Vector3(x+.19f,2.23f,.11f),new Vector3(.72f,.34f,.30f),metal,.78f);
            head.transform.rotation=Quaternion.Euler(0,0,-12);
            var core=Primitive(PrimitiveType.Sphere,"Ruun pearl forge core",root,new Vector3(x+.19f,2.23f,.28f),new Vector3(.18f,.18f,.08f),new Color(.96f,.73f,.37f),.92f);
            AddWorldGlow(core.GetComponent<Renderer>(),new Color(.88f,.46f,.17f));
            return;
        }
        if(h.role==Role.Tecela)
        {
            var staff=Primitive(PrimitiveType.Cylinder,"Current-weaver staff",root,new Vector3(x,1.20f,.13f),new Vector3(.075f,1.08f,.075f),metal,.72f);
            staff.transform.rotation=Quaternion.Euler(0,0,-5);
            if(h.id==8) for(int i=-1;i<=1;i++) { var bell=Primitive(PrimitiveType.Sphere,"Yori tide bell",root,new Vector3(x+i*.19f,2.05f,.13f),new Vector3(.17f,.20f,.14f),metal,.8f); }
            var orb=Primitive(PrimitiveType.Sphere,"Tideglass focus",root,new Vector3(x+.08f,2.30f,.13f),new Vector3(.28f,.28f,.28f),new Color(.30f,.92f,.82f),.96f);
            AddWorldGlow(orb.GetComponent<Renderer>(),new Color(.17f,.75f,.69f));
            return;
        }
        if(h.role==Role.Vigia)
        {
            var bow=Primitive(PrimitiveType.Capsule,"Tideglass longbow",root,new Vector3(x,1.48f,.1f),new Vector3(.13f,.88f,.12f),metal,.72f);
            bow.transform.rotation=Quaternion.Euler(0,0,-18);
            Primitive(PrimitiveType.Cylinder,"Bow grip",root,new Vector3(x,1.48f,.20f),new Vector3(.035f,.28f,.035f),h.color,.45f);
            if(h.id==6) for(int i=0;i<3;i++) { var arrow=Primitive(PrimitiveType.Cylinder,"Saelu arrow",root,new Vector3(.25f+i*.11f,.86f,-.25f),new Vector3(.025f,.48f,.025f),metal,.35f); arrow.transform.rotation=Quaternion.Euler(0,0,-65); }
            if(h.id==11) { var lens=Primitive(PrimitiveType.Sphere,"Iara bow lens",root,new Vector3(x+.06f,1.86f,.20f),new Vector3(.20f,.20f,.12f),new Color(.51f,.88f,.90f),.94f); AddWorldGlow(lens.GetComponent<Renderer>(),new Color(.25f,.65f,.7f)); }
            return;
        }
        var spear=Primitive(PrimitiveType.Cylinder,"Windspear haft",root,new Vector3(x,1.25f,.08f),new Vector3(.065f,1.15f,.065f),new Color(.48f,.31f,.22f),.32f);
        spear.transform.rotation=Quaternion.Euler(0,0,-12);
        var blade=Primitive(PrimitiveType.Capsule,"Pearl spearhead",root,new Vector3(x+.23f,2.40f,.08f),new Vector3(.15f,.35f,.14f),metal,.72f);
        blade.transform.rotation=Quaternion.Euler(0,0,-12);
    }

    private Texture2D LoadHeroBattleArt(int id)
    {
        Texture2D art;
        if(heroBattleArt.TryGetValue(id,out art)) return art;
        string path=id>=0 && id<Roster.Length?Roster[id].battleArtResource:null;
        art=string.IsNullOrEmpty(path)?null:Resources.Load<Texture2D>(path);
        heroBattleArt[id]=art;
        return art;
    }

    private VisualActor BuildIllustratedActor(string actorName,int id,Vector3 position,Texture2D art,bool enemy,float scale,float pixelsPerUnit=320f)
    {
        return BuildIllustratedActor(arenaWorld.transform,actorName,id,position,art,enemy,scale,pixelsPerUnit);
    }

    private VisualActor BuildIllustratedActor(Transform parent,string actorName,int id,Vector3 position,Texture2D art,bool enemy,float scale,float pixelsPerUnit=320f)
    {
        var root=new GameObject(actorName).transform;
        root.SetParent(parent,false);
        root.localPosition=position;
        root.localScale=Vector3.one*scale;
        Vector3 facing=gameCamera!=null?gameCamera.transform.position-position:Vector3.back;
        facing.y=0f;
        if(facing.sqrMagnitude<.001f) facing=Vector3.back;
        root.rotation=Quaternion.LookRotation(facing.normalized,Vector3.up);
        AddIllustratedGroundShadow(root,enemy);
        var image=new GameObject("Illustrated battle figure",typeof(SpriteRenderer));
        image.transform.SetParent(root,false);
        image.transform.localPosition=Vector3.zero;
        var spriteRenderer=image.GetComponent<SpriteRenderer>();
        int textureKey=art.GetInstanceID();
        Sprite sprite;
        if(!battleSprites.TryGetValue(textureKey,out sprite))
        {
            sprite=Sprite.Create(art,new Rect(0,0,art.width,art.height),new Vector2(.5f,0f),pixelsPerUnit);
            battleSprites[textureKey]=sprite;
        }
        spriteRenderer.sprite=sprite;
        spriteRenderer.sortingOrder=0;
        return new VisualActor{root=root,home=position,baseScale=root.localScale,baseRotation=root.rotation,phase=id*.85f,id=id,enemy=enemy,billboard=true};
    }

    private void AddIllustratedGroundShadow(Transform actor,bool enemy,bool rigged=false)
    {
        Material spriteBase=Resources.Load<Material>("NacarSprite");
        if(spriteBase==null) return;
        var shadow=GameObject.CreatePrimitive(PrimitiveType.Quad);
        shadow.name="Soft contact shadow";
        shadow.transform.SetParent(actor,false);
        shadow.transform.localPosition=new Vector3(0,rigged?.025f:.105f,0);
        shadow.transform.localRotation=Quaternion.Euler(-90f,0,0);
        shadow.transform.localScale=rigged?new Vector3(1.05f,.62f,1f):new Vector3(1.55f,.76f,1f);
        var collider=shadow.GetComponent<Collider>();
        if(collider!=null)
        {
            if(Application.isPlaying) Destroy(collider);
            else DestroyImmediate(collider);
        }
        var material=enemy?enemyContactMaterial:crewContactMaterial;
        if(material==null)
        {
            material=new Material(spriteBase);
            material.mainTexture=IllustratedShadowTexture();
            material.color=enemy?new Color(.13f,.052f,.038f,.42f):new Color(.018f,.06f,.068f,.39f);
            if(enemy) enemyContactMaterial=material; else crewContactMaterial=material;
        }
        var renderer=shadow.GetComponent<Renderer>();
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows=false;
    }

    private Texture2D IllustratedShadowTexture()
    {
        if(illustratedShadowTexture!=null) return illustratedShadowTexture;
        const int size=96;
        illustratedShadowTexture=new Texture2D(size,size,TextureFormat.RGBA32,false);
        illustratedShadowTexture.name="Nacar soft ground shadow";
        illustratedShadowTexture.wrapMode=TextureWrapMode.Clamp;
        illustratedShadowTexture.filterMode=FilterMode.Bilinear;
        var pixels=new Color[size*size];
        for(int y=0;y<size;y++)
        for(int x=0;x<size;x++)
        {
            float u=((x+.5f)/size)*2f-1f;
            float v=((y+.5f)/size)*2f-1f;
            float radius=Mathf.Sqrt(u*u+v*v);
            float alpha=1f-Mathf.SmoothStep(.16f,1f,radius);
            pixels[y*size+x]=new Color(1f,1f,1f,alpha);
        }
        illustratedShadowTexture.SetPixels(pixels);
        illustratedShadowTexture.Apply(false,true);
        return illustratedShadowTexture;
    }

    private static void ApplyRepresentativeSurface(Transform model,Color identity,bool hostile)
    {
        var animation=model.GetComponentInChildren<Animator>(true);
        if(animation!=null)
        {
            animation.runtimeAnimatorController=Resources.Load<RuntimeAnimatorController>("Characters/Models/NemiFinal/NemiPrototype");
            animation.cullingMode=AnimatorCullingMode.AlwaysAnimate;
        }
        // The imported hand may inherit FBX unit conversions. Size the prop
        // using world-space bounds and retain its grip at the hand origin.
        Transform hand=model.GetComponentsInChildren<Transform>(true).FirstOrDefault(t=>t.name=="RightHand");
        var instrument=Resources.Load<GameObject>("Characters/Models/NemiFinal/Astrolabe");
        if(hand!=null && instrument!=null)
        {
            var prop=Instantiate(instrument,hand,false).transform;
            var pieces=prop.GetComponentsInChildren<Renderer>(true);
            if(pieces.Length>0)
            {
                Bounds bounds=pieces[0].bounds;
                foreach(var piece in pieces) bounds.Encapsulate(piece.bounds);
                float length=Mathf.Max(bounds.size.x,Mathf.Max(bounds.size.y,bounds.size.z));

                float characterHeight=0f;
                foreach(var skin in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
                    characterHeight=Mathf.Max(characterHeight,skin.bounds.size.y);
                // The instrument's authored origin is the grip. Preserve it
                // at the palm while orienting the shaft in world space.
                float factor=characterHeight*1.05f/Mathf.Max(.001f,length);
                prop.localScale*=factor;
                prop.position=hand.position;
                var meshFilter=prop.GetComponentInChildren<MeshFilter>(true);
                if(meshFilter!=null && meshFilter.sharedMesh!=null)
                {
                    Vector3 extent=meshFilter.sharedMesh.bounds.size;
                    Vector3 shaft=extent.x>extent.y && extent.x>extent.z?Vector3.right:
                        extent.z>extent.y?Vector3.forward:Vector3.up;
                    Vector3 direction=meshFilter.transform.TransformDirection(shaft);
                    // FBX axis conversion reverses the authored shaft axis.
                    if(Vector3.Dot(direction,Vector3.up)>0) direction=-direction;
                    prop.rotation=Quaternion.Euler(0f,0f,12f)*Quaternion.FromToRotation(direction,Vector3.up)*prop.rotation;
                }
            }
        }
        var surface=Resources.Load<Material>("Characters/Models/NemiFinal/NemiSurface");
        if(surface==null) return;
        foreach(var renderer in model.GetComponentsInChildren<SkinnedMeshRenderer>(true))
        {
            string part=renderer.gameObject.name;
            string detail=part.StartsWith("NemiEyeWhite",StringComparison.Ordinal)?"NemiEyeWhite":
                part.StartsWith("NemiEyeLight",StringComparison.Ordinal)?"NemiEyeLight":
                part.StartsWith("NemiLid",StringComparison.Ordinal)?"NemiLid":
                part.StartsWith("NemiIris",StringComparison.Ordinal)?"NemiIris":
                part.StartsWith("NemiPupil",StringComparison.Ordinal)?"NemiPupil":
                part.StartsWith("NemiBrows",StringComparison.Ordinal)?"NemiHair":
                part.StartsWith("NemiBraidBrass",StringComparison.Ordinal)?"NemiMantleTrim":
                part.StartsWith("NemiSurveyCases",StringComparison.Ordinal)?"NemiChartLeather":
                part.StartsWith("NemiChartBelt",StringComparison.Ordinal)?"NemiChartLeather":
                part.StartsWith("NemiShellArmorTrim",StringComparison.Ordinal)?"NemiMantleTrim":
                part.StartsWith("NemiShellArmor",StringComparison.Ordinal)?"NemiShellPearl":
                part.StartsWith("NemiEnamelCuirass",StringComparison.Ordinal)?"NemiMantle":null;
            if(detail!=null)
            {
                var detailMaterial=Resources.Load<Material>("Characters/Models/NemiFinal/"+detail);
                if(detailMaterial!=null) renderer.sharedMaterials=new[]{detailMaterial};
                continue;
            }
            if(renderer.gameObject.name.Contains("NemiHair"))
            {
                var hair=Resources.Load<Material>("Characters/Models/NemiFinal/NemiHair");
                if(hair!=null) renderer.sharedMaterials=new[]{hair};
                if(hostile) renderer.enabled=false;
                continue;
            }
            if(renderer.gameObject.name.Contains("NemiMantle"))
            {
                string name=(renderer.gameObject.name.Contains("Trim") || renderer.gameObject.name.Contains("Clasp"))?"NemiMantleTrim":
                    renderer.gameObject.name.Contains("Tidecoat")?"NemiCoatIvory":"NemiMantle";
                var fabric=Resources.Load<Material>("Characters/Models/NemiFinal/"+name);
                if(fabric!=null) renderer.sharedMaterials=new[]{fabric};
                if(hostile) { renderer.enabled=false; continue; }
                if(name=="NemiMantle")
                {
                    var clothTint=new MaterialPropertyBlock();
                    clothTint.SetColor("_Color",hostile?new Color(.85f,.22f,.15f):Color.Lerp(Color.white,identity,.48f));
                    renderer.SetPropertyBlock(clothTint);
                }
                continue;
            }
            var materials=renderer.sharedMaterials;
            for(int i=0;i<materials.Length;i++) materials[i]=surface;
            renderer.sharedMaterials=materials;
            var tint=new MaterialPropertyBlock();
            tint.SetColor("_Color",hostile?new Color(.91f,.64f,.53f):
                Color.Lerp(Color.white,identity,.38f));
            renderer.SetPropertyBlock(tint);
        }
    }
    private static GameObject LoadRepresentativeModel()
    {
        const string folder="Characters/Models/NemiFinal/";
        if(Application.isMobilePlatform)
        {
            var mobile=Resources.Load<GameObject>(folder+"NemiMobile");
            if(mobile!=null) return mobile;
        }
        return Resources.Load<GameObject>(folder+"NemiPrototype");
    }
    private VisualActor BuildEnemyModel(int id,Vector3 position)
    {
#if UNITY_EDITOR || DEVELOPMENT_BUILD
        if(useReferenceActorsForVisualReview)
        {
            var reference=BuildHeroModel(0,position,false);
            reference.id=id;
            reference.enemy=true;
            reference.root.name="Visual review - enemy "+id;
            return reference;
        }
#endif
        CampaignRegionRecord region=CurrentBattleRegion();
        int archetype=EnemyArchetype(id,campaignWave);
        bool boss=archetype==2;
        string modelPath=region==null?null:archetype==0?region.enemy0ModelResource:
            boss?region.bossModelResource:region.enemy1ModelResource;
        if(!string.IsNullOrWhiteSpace(modelPath))
        {
            if(!enemyModelCache.TryGetValue(modelPath,out GameObject prefab))
            {
                prefab=Resources.Load<GameObject>(modelPath);
                enemyModelCache[modelPath]=prefab;
            }
            if(prefab!=null)
            {
                Transform model=Instantiate(prefab,arenaWorld.transform,false).transform;
                model.name="Inimigo 3D - "+EnemyName(id);
                model.localPosition=position;
                model.localRotation=Quaternion.identity;
                float modelScale=archetype==0?region.enemy0ModelScale:boss?region.bossModelScale:region.enemy1ModelScale;
                model.localScale=Vector3.one*modelScale;
                NacarCharacterSurfaces.Apply(model);
                FitBattleModel(model,2.85f*Mathf.Max(.1f,modelScale/1.6f));
                var animator=model.GetComponentInChildren<Animator>(true);
                if(animator!=null) animator.cullingMode=AnimatorCullingMode.AlwaysAnimate;
                AddIllustratedGroundShadow(model,true,true);
                return new VisualActor{root=model,home=position,baseScale=model.localScale,
                    baseRotation=model.rotation,phase=id*1.6f,id=id,enemy=true,billboard=false};
            }
            Debug.LogWarning("Modelo de inimigo ausente: "+modelPath);
        }
        string artPath=region==null?string.Empty:archetype==0?region.enemy0ArtResource:region.enemy1ArtResource;
        Texture2D fullBody=Resources.Load<Texture2D>(artPath);
        float illustratedScale=region==null?1f:archetype==0?region.enemy0Scale:boss?region.enemyBossScale:region.enemy1Scale;
        float pixelsPerUnit=region==null?320f:archetype==0?region.enemy0PixelsPerUnit:region.enemy1PixelsPerUnit;
        illustratedScale*=1.15f;
        if(id==1 && EnemyArchetype(0,campaignWave)==archetype) illustratedScale*=.88f;
        if(fullBody!=null) return BuildIllustratedActor("Inimigo - "+EnemyName(id),id,position,fullBody,true,illustratedScale,pixelsPerUnit);
        var root=new GameObject("Salt wraith "+(id+1)).transform;
        root.SetParent(arenaWorld.transform,false); root.localPosition=position; root.localRotation=Quaternion.Euler(0,180,0);
        bool keeper=archetype==0;
        Color body=keeper?new Color(.36f,.39f,.35f):new Color(.23f,.36f,.37f);
        Color shell=keeper?new Color(.63f,.56f,.42f):new Color(.35f,.58f,.55f);
        float scale=illustratedScale;
        root.localScale=Vector3.one*scale;
        Primitive(PrimitiveType.Cylinder,"Saltworn foot ring",root,new Vector3(0,.06f,0),new Vector3(.92f,.10f,.78f),new Color(.36f,.27f,.21f),.2f);
        RevolvedMeshPart("Eroded salt cuirass",root,Vector3.zero,new[]{new Vector3(.48f,.44f,.30f),new Vector3(.72f,.57f,.36f),new Vector3(1.12f,.39f,.30f),new Vector3(1.52f,.52f,.34f),new Vector3(1.78f,.28f,.24f)},9,body,.18f);
        RevolvedMeshPart("Broken salt skirt",root,Vector3.zero,new[]{new Vector3(.48f,.56f,.38f),new Vector3(.70f,.42f,.32f),new Vector3(.92f,.32f,.28f)},8,shell,.22f);
        Primitive(PrimitiveType.Sphere,"Carved wraith mask",root,new Vector3(0,2.30f,.08f),new Vector3(.49f,.52f,.38f),shell,.24f);
        Primitive(PrimitiveType.Cube,"Mask brow",root,new Vector3(0,2.49f,.36f),new Vector3(.82f,.16f,.18f),body,.18f);
        for(int side=-1;side<=1;side+=2)
        {
            var arm=Primitive(PrimitiveType.Capsule,"Brine-worn arm",root,new Vector3(side*.53f,1.43f,0),new Vector3(.23f,.54f,.24f),body,.12f);
            arm.transform.localRotation=Quaternion.Euler(0,0,side*14f);
            Primitive(PrimitiveType.Sphere,"Amber eye",root,new Vector3(side*.17f,2.31f,.415f),new Vector3(.075f,.085f,.035f),new Color(.96f,.50f,.16f),.8f);
            var crest=Primitive(PrimitiveType.Capsule,"Coral salt crest",root,new Vector3(side*.28f,2.78f,-.04f),new Vector3(.18f,.56f,.18f),shell,.16f);
            crest.transform.localRotation=Quaternion.Euler(0,0,side*-18f);
        }
        Primitive(PrimitiveType.Cube,"Tide-etched breastplate",root,new Vector3(0,1.56f,.40f),new Vector3(.55f,.46f,.16f),shell,.55f);
        var weapon=Primitive(PrimitiveType.Cylinder,keeper?"Keeper's tide staff":"Raker's reef cleaver",root,new Vector3(.70f,1.25f,.02f),new Vector3(.095f,1.13f,.095f),new Color(.31f,.24f,.20f),.21f);
        weapon.transform.rotation=Quaternion.Euler(0,0,-12);
        var shard=Primitive(PrimitiveType.Capsule,"Saltglass weapon head",root,new Vector3(.94f,2.40f,.02f),new Vector3(.20f,.48f,.20f),new Color(.69f,.82f,.71f),.7f);
        shard.transform.rotation=Quaternion.Euler(0,0,-12);
        return new VisualActor{root=root,home=position,phase=id*1.6f,id=id,enemy=true};
    }

    private TextMesh WorldLabel(Transform parent,string text,Vector3 pos,Color color)
    {
        var go=new GameObject("Nameplate"); go.transform.SetParent(parent,false); go.transform.localPosition=pos;
        if(Camera.main!=null) go.transform.rotation=Camera.main.transform.rotation*Quaternion.Euler(0,180,0);
        go.transform.localScale=new Vector3(-1,1,1);
        var tm=go.AddComponent<TextMesh>(); tm.text=text; tm.fontSize=52; tm.characterSize=.09f; tm.anchor=TextAnchor.MiddleCenter; tm.alignment=TextAlignment.Center; tm.color=color;
        return tm;
    }

    private int CurrentHero()
    {
        if(crew.Count==0) return 0;
        if(activeTurnActor>=0 && activeTurnActor<Roster.Length && heroHp.ContainsKey(activeTurnActor) && heroHp[activeTurnActor]>0) return activeTurnActor;
        return crew.FirstOrDefault(id=>heroHp.ContainsKey(id) && heroHp[id]>0);
    }

    private void PrepareRoundTurnOrder()
    {
        roundTurnOrder.Clear();
        var living=crew.Where(id=>heroHp.ContainsKey(id) && heroHp[id]>0).ToList();
        for(int i=0;i<enemyHp.Length;i++) if(enemyHp[i]>0) living.Add(-i-1);
        activeTurnActor=NacarCombatRules.AdvanceInitiative(living,combatTurnMeters,CombatActorSpeed);
        if(activeTurnActor==int.MinValue){enemyPhase=false;return;}
        if(activeTurnActor>=0)
        {
            if(tacticalCooldown.ContainsKey(activeTurnActor))
                tacticalCooldown[activeTurnActor]=NacarCombatRules.TickCooldown(tacticalCooldown[activeTurnActor]);
            if(skillCooldown.ContainsKey(activeTurnActor))
                skillCooldown[activeTurnActor]=NacarCombatRules.TickCooldown(skillCooldown[activeTurnActor]);
        }
        else if(activeTurnActor!=int.MinValue)
        {
            int enemy=-activeTurnActor-1;
            if(enemy>=0 && enemy<enemySkillCooldown.Length)
                enemySkillCooldown[enemy]=NacarCombatRules.TickCooldown(enemySkillCooldown[enemy]);
        }
        roundTurnOrder.AddRange(living.OrderByDescending(actor=>combatTurnMeters[actor]));
    }

    private int CombatActorSpeed(int actor)
    {
        if(actor>=0) return Mathf.Max(1,HeroSpeed(actor));
        int enemy=-actor-1;
        int archetype=EnemyArchetype(enemy,campaignWave);
        int speed=24+(archetype==1?4:archetype==2?2:0)+Mathf.Max(0,campaignWave-1)*2+Mathf.Max(0,CombatStage-1)/2;
        if(enemy>=0 && enemy<enemyDragTurns.Length && enemyDragTurns[enemy]>0) speed=Mathf.RoundToInt(speed*.68f);
        return Mathf.Max(1,speed);
    }

    private void ApplyEnemyArrivalTempo()
    {
        int index=(CombatRoute-1)%StagesPerRegion;
        for(int slot=0;slot<enemyHp.Length;slot++)
        {
            float tempo=NacarRouteRules.ArrivalTempo(BattleRegionIndex(),index,campaignWave,slot)+
                (huntActive?NacarHuntContracts.Arrival(huntContract):0f);
            if(enemyHp[slot]>0 && tempo>0) combatTurnMeters[-slot-1]=tempo;
        }
    }

    private NacarEnemyIntent.Action EnemyIntent(int slot)
    {
        var region=CurrentBattleRegion();
        bool needsAction=bossChargeActorsNeeded.Any(id=>heroHp.ContainsKey(id) && heroHp[id]>0);
        return NacarEnemyIntent.Decide(EnemyArchetype(slot,campaignWave),campaignWave,
            enemySkillCooldown[slot],region==null?null:region.enemy0SkillType,bossAttackCharged,needsAction);
    }

    private int IntentTarget(NacarEnemyIntent.Action action,int slot,int[] living)
    {
        return NacarEnemyIntent.Target(action,living,id=>heroHp[id]/(float)Mathf.Max(1,HeroMaxHp(id)),
            id=>NacarCombatRules.AffinityRelation(EnemyAffinity(slot),Roster[id].affinity),
            id=>wardPoints.ContainsKey(id)?wardPoints[id]:0,
            id=>combatTurnMeters.ContainsKey(id)?combatTurnMeters[id]:0f,EnemyArchetype(slot,campaignWave));
    }

    private void RenderBattle()
    {
        SetWorldMode(true);
        if(victoryPending){RenderVictory();return;}
        if(defeatPending){RenderDefeat();return;}
        if(!battleStarted)
        {
            StartBattle();
            if(!battleStarted){RenderBastion();return;}
        }
        var top=MakePanel(battleTopLayer,"Battle info",new Color(.025f,.09f,.10f,.91f));
        Position(top.rectTransform,new Vector2(.16f,.89f),new Vector2(.45f,.99f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(top.transform,"Stage title",16,ink,TextAnchor.MiddleLeft,FontStyle.Bold); title.text=BattleRegionShortName().ToUpper()+"   /   "+(huntActive?"CAÇADA "+huntTier+" · "+NacarHuntContracts.Name(huntContract).ToUpper():"FASE "+stage.ToString("00")+(campaignDifficulty>0?" · "+NacarCampaignDifficulty.Names[campaignDifficulty].ToUpper():""));
        title.resizeTextForBestFit=true; title.resizeTextMinSize=10; title.resizeTextMaxSize=16;
        Position(title.rectTransform,new Vector2(.035f,.48f),new Vector2(.97f,.96f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        var subtitle=MakeText(top.transform,"Stage sub",11,muted,TextAnchor.MiddleLeft,FontStyle.Normal);
        var waveProfile=WaveProfile(campaignWave);
        subtitle.text="Onda  "+campaignWave+" de 3      ·      "+(waveProfile==null?"Rodada "+round:waveProfile.name)+"      ·      "+CurrentRouteCondition.name;
        subtitle.resizeTextForBestFit=true; subtitle.resizeTextMinSize=9; subtitle.resizeTextMaxSize=11;
        Position(subtitle.rectTransform,new Vector2(.035f,.05f),new Vector2(.97f,.46f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        RenderTurnForecast();
        RenderBattleRoster();
        bool compact=CompactBattleLayout();
        var action=MakePanel(content,"Battle actions",new Color(.025f,.09f,.10f,.94f));
        Rect actionRect=NacarBattleLayout.Actions(compact);
        Position(action.rectTransform,actionRect.min,actionRect.max,new Vector2(1,0),Vector2.zero,Vector2.zero);
        int active=CurrentHero(); Hero hero=Roster[active];
        var prompt=MakeText(action.transform,"Active prompt",15,gold,TextAnchor.MiddleLeft,FontStyle.Bold); prompt.text=enemyPhase?"TURNO DA MARÉ":"TURNO DE  "+hero.name.ToUpper();
        Position(prompt.rectTransform,new Vector2(0,1),new Vector2(compact?.32f:1f,1),new Vector2(0,1),new Vector2(18,-44),new Vector2(-16,-14));
        if(!compact) { prompt.fontSize=17; }
        var target=MakeText(action.transform,"Target prompt",compact?11:14,muted,TextAnchor.MiddleLeft,FontStyle.Normal); target.text="Alvo: "+EnemyName(selectedTarget)+"  ["+EnemyAffinity(selectedTarget)+"]    ·    Onda "+campaignWave;
        if(!enemyPhase && selectedTarget>=0 && selectedTarget<enemyHp.Length)
        {
            int relation=AffinityRelation(hero.affinity,EnemyAffinity(selectedTarget));
            target.text+="\n"+AffinityReadout(hero.affinity,EnemyAffinity(selectedTarget));
            target.color=relation>0?new Color(.76f,.91f,.67f):relation<0?new Color(.88f,.66f,.51f):muted;
        }
        if(selectedTarget>=0 && selectedTarget<enemyHp.Length)
        {
            List<string> states=new List<string>();
            if(enemyFractureTurns[selectedTarget]>0) states.Add("CASCO ROMPIDO  "+enemyFractureTurns[selectedTarget]);
            if(enemyDragTurns[selectedTarget]>0) states.Add("ARRASTO  "+enemyDragTurns[selectedTarget]);
            if(states.Count>0) target.text+="\n"+string.Join("    /    ",states.ToArray());
            if(enemyHp[selectedTarget]>0)
            {
                int[] living=crew.Where(id=>heroHp.ContainsKey(id) && heroHp[id]>0).ToArray();
                var intent=EnemyIntent(selectedTarget);
                int recipient=IntentTarget(intent,selectedTarget,living);
                target.text+="\nPREPARA · "+NacarEnemyIntent.Label(intent)+
                    (recipient>=0?" → "+Roster[recipient].name:"");
                if(bossAttackCharged)
                {
                    target.text+="\nDESCARGA DO CHEFE · interrompa antes de completar";
                    var region=CurrentBattleRegion();
                    int focus=NacarBossEffects.FocusTarget(region==null?null:region.key,living,id=>wardPoints[id],id=>heroHp[id]/(float)Mathf.Max(1,HeroMaxHp(id)));
                    if(focus>=0) target.text+="\nFOCO · "+Roster[focus].name;
                }
            }
        }
        if(!Application.isMobilePlatform && !compact && enemyHp.Count(hp=>hp>0)>1)
            target.text+="\nTAB · alternar alvo";
        if(compact)
        {
            target.resizeTextForBestFit=true;
            target.resizeTextMinSize=9;
            target.resizeTextMaxSize=11;
            target.verticalOverflow=VerticalWrapMode.Truncate;
        }
        Position(target.rectTransform,new Vector2(compact?.32f:0f,1),new Vector2(1,1),new Vector2(0,1),new Vector2(18,compact?-53:-142),new Vector2(-16,compact?-14:-50));
        string basicDamage="";
        bool validTarget=!enemyPhase && !playerResolving && selectedTarget>=0 && selectedTarget<enemyHp.Length && enemyHp[selectedTarget]>0;
        if(validTarget)
            basicDamage="\n"+PreviewHitRange(active,selectedTarget,Mathf.Max(8,HeroAttack(active)))+" DANO";
        string[] keys=Application.isMobilePlatform?new[]{"","","",""}:new[]{"1 · ","2 · ","3 · ","4 · "};
        var basic=MakeButton(action.transform,keys[0]+"GOLPE"+basicDamage,new Color(.20f,.36f,.35f),Color.white,12,()=>PlayerAction(false));
        Position(basic.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(.23f,0),new Vector2(0,0),new Vector2(12,15),new Vector2(-3,68));
        string skillDetail=string.Empty;
        int skillCd=skillCooldown.ContainsKey(active)?skillCooldown[active]:0;
        if(skillCd>0) skillDetail="\nRECARGA  "+skillCd;
        else if(validTarget) skillDetail=SkillDamageReadout(active,selectedTarget);
        var special=MakeButton(action.transform,keys[1]+hero.skill.ToUpper()+skillDetail,new Color(.69f,.43f,.24f),Color.white,12,RequestManualSpecial);
        var skillLabel=special.GetComponentInChildren<Text>();
        if(skillLabel!=null)
        {
            skillLabel.resizeTextForBestFit=true;
            skillLabel.resizeTextMinSize=9;
            skillLabel.resizeTextMaxSize=12;
        }
        Position(special.GetComponent<RectTransform>(),new Vector2(.25f,0),new Vector2(.52f,0),new Vector2(0,0),new Vector2(3,15),new Vector2(-3,68));
        int tacticalCd=tacticalCooldown.ContainsKey(active)?tacticalCooldown[active]:0;
        string tacticalDetail=tacticalCd>0?"\nRECARGA  "+tacticalCd:validTarget?TacticalReadout(active,selectedTarget):"";
        var tactical=MakeButton(action.transform,keys[2]+TacticalName(hero.role).ToUpper()+tacticalDetail,new Color(.31f,.27f,.46f),Color.white,12,()=>UseTacticalAction());
        var tacticalLabel=tactical.GetComponentInChildren<Text>();
        if(tacticalLabel!=null){tacticalLabel.resizeTextForBestFit=true;tacticalLabel.resizeTextMinSize=9;tacticalLabel.resizeTextMaxSize=12;}
        Position(tactical.GetComponent<RectTransform>(),new Vector2(.54f,0),new Vector2(.77f,0),new Vector2(1,0),new Vector2(3,15),new Vector2(-3,68));
        basic.interactable=!autoBattle && !enemyPhase && !playerResolving; special.interactable=!autoBattle && !enemyPhase && !playerResolving && (!skillCooldown.ContainsKey(active) || skillCooldown[active]==0);
        tactical.interactable=!autoBattle && !enemyPhase && !playerResolving && tacticalCd==0;
        var defend=MakeButton(action.transform,keys[3]+(guarding.Contains(active)?"EM GUARDA":"DEFENDER"),new Color(.16f,.30f,.36f),ink,11,UseGuard);
        Position(defend.GetComponent<RectTransform>(),new Vector2(.79f,0),new Vector2(1,0),new Vector2(1,0),new Vector2(3,15),new Vector2(-12,68));
        defend.interactable=!autoBattle && !enemyPhase && !playerResolving && NacarGuardRules.CanGuard(heroHp[active]>0,guarding.Contains(active));
        AddBattleIcon(basic,"Strike");
        AddBattleIcon(special,"Skill");
        AddBattleIcon(tactical,"Tactic");
        AddBattleIcon(defend,"Guard");
        var targetButtons=MakeButton(content,"ESCOLHER ALVO",new Color(.035f,.10f,.12f,.9f),gold,13,()=>
        { targetPickerOpen=true; RenderPage(); });
        targetButtons.interactable=!enemyPhase && !playerResolving && !autoBattle && enemyHp.Any(hp=>hp>0);
        PositionBattleUtility(targetButtons.GetComponent<RectTransform>(),compact,0);
        var auto=MakeButton(content,autoBattle?"AUTO   /   LIGADO":"AUTO   /   DESLIGADO",autoBattle?new Color(.20f,.36f,.30f,.96f):new Color(.035f,.10f,.12f,.9f),autoBattle?new Color(.72f,.92f,.68f):gold,12,ToggleAutoBattle);
        PositionBattleUtility(auto.GetComponent<RectTransform>(),compact,1);
        var speed=MakeButton(content,"VELOCIDADE  ×"+battleSpeed,new Color(.035f,.10f,.12f,.91f),gold,11,CycleBattleSpeed);
        if(compact)
        {
            PositionBattleUtility(speed.GetComponent<RectTransform>(),true,3);
            var autoTarget=MakeButton(content,"ALVO AUTO · "+AutomaticTargetPolicyLabel(),new Color(.035f,.10f,.12f,.91f),gold,11,CycleAutomaticTargetPolicy);
            PositionBattleUtility(autoTarget.GetComponent<RectTransform>(),true,2);
            var retreat=MakeButton(content,"RECUAR",new Color(.035f,.10f,.12f,.82f),muted,12,()=>ChangePage(Page.Bastion));
            PositionBattleUtility(retreat.GetComponent<RectTransform>(),true,4);
            var history=MakeButton(content,"HISTÓRICO",new Color(.035f,.10f,.12f,.9f),gold,12,()=>{combatHistoryPage=0;combatHistoryOpen=true;RenderPage();});
            history.interactable=!enemyPhase && !playerResolving && !autoBattle;
            PositionBattleUtility(history.GetComponent<RectTransform>(),true,5);
        }
        else
        {
            var options=MakeButton(content,"OPÇÕES",new Color(.035f,.10f,.12f,.9f),gold,12,()=>{battleOptionsOpen=true;RenderPage();});
            var controls=new[]{targetButtons,auto,speed,options};
            for(int i=0;i<controls.Length;i++)
            {
                Rect r=NacarBattleLayout.WideQuickControl(i);
                Position(controls[i].GetComponent<RectTransform>(),r.min,r.max,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
                var label=controls[i].GetComponentInChildren<Text>();
                if(label!=null){label.resizeTextForBestFit=true;label.resizeTextMinSize=9;label.resizeTextMaxSize=12;}
            }
        }
        if(targetPickerOpen)
        {
            if(enemyPhase || playerResolving || autoBattle || !enemyHp.Any(hp=>hp>0)) targetPickerOpen=false;
            else RenderTargetPicker();
        }
        if(supportPickerOpen)
        {
            if(enemyPhase || playerResolving || autoBattle || skillCd>0) supportPickerOpen=false;
            else RenderSupportPicker(active);
        }
        if(combatHistoryOpen) RenderCombatHistory();
        if(battleOptionsOpen) RenderBattleOptions();
    }

    private void RenderBattleOptions()
    {
        var veil=MakePanel(content,"Battle options veil",new Color(.008f,.025f,.03f,.94f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Battle options");
        Position(card.rectTransform,new Vector2(.32f,.19f),new Vector2(.68f,.81f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Options title",22,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="OPÇÕES DE COMBATE";
        Position(title.rectTransform,new Vector2(.05f,.83f),new Vector2(.95f,.96f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        Button Option(string label,float y,Action action)
        {
            var button=MakeButton(card.transform,label,new Color(.10f,.22f,.23f),ink,14,action);
            Position(button.GetComponent<RectTransform>(),new Vector2(.08f,y),new Vector2(.92f,y+.15f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            return button;
        }
        Option("ALVO AUTO · "+AutomaticTargetPolicyLabel(),.63f,()=>{CycleAutomaticTargetPolicy();});
        Option("HISTÓRICO",.43f,()=>{battleOptionsOpen=false;combatHistoryPage=0;combatHistoryOpen=true;RenderPage();}).interactable=!enemyPhase && !playerResolving && !autoBattle;
        Option("RECUAR AO BASTIÃO",.23f,()=>{battleOptionsOpen=false;ChangePage(Page.Bastion);});
        Option("FECHAR",.04f,()=>{battleOptionsOpen=false;RenderPage();});
    }

    private void RenderCombatHistory()
    {
        var veil=MakePanel(content,"Combat history veil",new Color(.008f,.025f,.03f,.97f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Combat history");
        Position(card.rectTransform,new Vector2(.16f,.12f),new Vector2(.84f,.88f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"History title",24,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="HISTÓRICO DE COMBATE";
        Position(title.rectTransform,new Vector2(.05f,.86f),new Vector2(.95f,.96f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var body=MakeText(card.transform,"History entries",16,muted,TextAnchor.UpperLeft,FontStyle.Normal);
        int pages=Math.Max(1,(combatHistory.Count+7)/8);
        combatHistoryPage=Mathf.Clamp(combatHistoryPage,0,pages-1);
        body.text=combatHistory.Count==0?"Nenhuma ação registrada.":string.Join("\n\n",combatHistory.AsEnumerable().Reverse().Skip(combatHistoryPage*8).Take(8).ToArray());
        body.resizeTextForBestFit=true; body.resizeTextMinSize=11; body.resizeTextMaxSize=16;
        Position(body.rectTransform,new Vector2(.07f,.23f),new Vector2(.93f,.84f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var previous=MakeButton(card.transform,"‹",new Color(.10f,.21f,.23f),ink,16,()=>{combatHistoryPage--;RenderPage();});
        previous.interactable=combatHistoryPage>0;
        Position(previous.GetComponent<RectTransform>(),new Vector2(.07f,.05f),new Vector2(.18f,.17f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var next=MakeButton(card.transform,"›",new Color(.10f,.21f,.23f),ink,16,()=>{combatHistoryPage++;RenderPage();});
        next.interactable=combatHistoryPage<pages-1;
        Position(next.GetComponent<RectTransform>(),new Vector2(.82f,.05f),new Vector2(.93f,.17f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var close=MakeButton(card.transform,"FECHAR",new Color(.13f,.29f,.30f),ink,14,()=>{combatHistoryOpen=false;RenderPage();});
        Position(close.GetComponent<RectTransform>(),new Vector2(.32f,.035f),new Vector2(.68f,.15f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private bool IsRescueAvailable(int caster)
    {
        return NacarSupportTargetRules.IsRescue(Roster[caster].skillProfile,revivalUsed,crew,id=>heroHp[id]);
    }

    private void RequestManualSpecial()
    {
        if(enemyPhase || playerResolving || enemiesAlive<=0) return;
        int caster=CurrentHero();
        string profile=Roster[caster].skillProfile;
        bool rescue=IsRescueAvailable(caster);
        bool any=crew.Any(id=>NacarSupportTargetRules.CanTarget(id,rescue,i=>heroHp[i]) &&
            (rescue || heroHp[id]<HeroMaxHp(id)));
        if(!autoBattle && NacarSupportTargetRules.RequiresSelection(profile) && any)
        { supportTarget=-1; supportPickerOpen=true; RenderPage(); return; }
        supportTarget=-1; PlayerAction(true);
    }

    private void RenderSupportPicker(int caster)
    {
        bool rescue=IsRescueAvailable(caster);
        var veil=MakePanel(content,"Seleção de aliado",new Color(.008f,.025f,.03f,.97f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Aliados disponíveis");
        Position(card.rectTransform,new Vector2(.16f,.20f),new Vector2(.84f,.80f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Support title",24,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text=rescue?"ESCOLHER ALIADO PARA RESGATE":"ESCOLHER ALIADO PARA CURA";
        Position(title.rectTransform,new Vector2(.04f,.76f),new Vector2(.96f,.96f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        for(int i=0;i<crew.Count;i++)
        {
            int id=crew[i];
            string label=Roster[id].name+"\n"+heroHp[id]+" / "+HeroMaxHp(id)+" PV";
            var button=MakeButton(card.transform,label,new Color(.12f,.28f,.29f),ink,15,()=>
            {
                if(enemyPhase || playerResolving || CurrentHero()!=caster ||
                   !NacarSupportTargetRules.CanTarget(id,IsRescueAvailable(caster),n=>heroHp[n])) return;
                supportPickerOpen=false; supportTarget=id; PlayerAction(true); supportTarget=-1;
            });
            button.interactable=NacarSupportTargetRules.CanTarget(id,rescue,n=>heroHp[n]) && (rescue || heroHp[id]<HeroMaxHp(id));
            float width=.90f/crew.Count;
            Position(button.GetComponent<RectTransform>(),new Vector2(.05f+i*width,.31f),new Vector2(.05f+(i+1)*width-.015f,.71f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var cancel=MakeButton(card.transform,"CANCELAR",new Color(.10f,.21f,.23f),ink,14,()=>{supportPickerOpen=false;supportTarget=-1;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.30f,.06f),new Vector2(.70f,.24f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RenderTargetPicker()
    {
        var veil=MakePanel(content,"Seleção de alvo",new Color(.008f,.025f,.03f,.94f));
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Alvos disponíveis");
        Position(card.rectTransform,new Vector2(.12f,.13f),new Vector2(.88f,.87f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Target picker title",24,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="ANÁLISE DE ALVOS";
        Position(title.rectTransform,new Vector2(.05f,.86f),new Vector2(.95f,.97f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        int[] living=crew.Where(id=>heroHp.ContainsKey(id) && heroHp[id]>0).ToArray();
        int[] slots=Enumerable.Range(0,enemyHp.Length).Where(i=>enemyHp[i]>0).ToArray();
        for(int i=0;i<slots.Length;i++)
        {
            int slot=slots[i];
            var panel=MakePanel(card.transform,"Ficha inimiga",new Color(.045f,.15f,.17f,.97f));
            float width=.88f/slots.Length;
            float left=.06f+i*width;
            Position(panel.rectTransform,new Vector2(left,.23f),new Vector2(left+width-.015f,.84f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var name=MakeText(panel.transform,"Enemy name",19,ink,TextAnchor.MiddleLeft,FontStyle.Bold);
            name.text=EnemyName(slot);
            Position(name.rectTransform,new Vector2(.05f,.81f),new Vector2(.95f,.98f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            var details=MakeText(panel.transform,"Enemy details",15,muted,TextAnchor.UpperLeft,FontStyle.Normal);
            var intent=EnemyIntent(slot);
            int target=IntentTarget(intent,slot,living);
            details.text=EnemyAffinity(slot)+" · "+enemyHp[slot]+" / "+GetWaveEnemyHealth(campaignWave)[slot]+" PV"
                +"\n\n"+NacarEnemyIntent.Label(intent)+(target>=0?" → "+Roster[target].name:"")
                +"\n"+NacarEnemyIntent.Explanation(intent)
                +"\n\n"+NacarStatusLabels.EnemyDetails(markedEnemy==slot,enemyFractureTurns[slot],enemyDragTurns[slot]);
            if(EnemyArchetype(slot,campaignWave)==2 && bossAttackCharged)
            {
                var region=CurrentBattleRegion();
                int focus=NacarBossEffects.FocusTarget(region==null?null:region.key,living,id=>wardPoints[id],id=>heroHp[id]/(float)Mathf.Max(1,HeroMaxHp(id)));
                if(focus>=0) details.text+="\nFoco da descarga · "+Roster[focus].name;
            }
            details.resizeTextForBestFit=true; details.resizeTextMinSize=11; details.resizeTextMaxSize=15;
            Position(details.rectTransform,new Vector2(.05f,.23f),new Vector2(.95f,.79f),new Vector2(0,1),Vector2.zero,Vector2.zero);
            var button=MakeButton(panel.transform,slot==selectedTarget?"ALVO ATUAL":"SELECIONAR",new Color(.18f,.32f,.29f),ink,14,()=>
            {
                if(!enemyPhase && !playerResolving && slot<enemyHp.Length && enemyHp[slot]>0) selectedTarget=slot;
                targetPickerOpen=false; PlaySfx("ui-shell-click-v01"); RenderPage();
            });
            Position(button.GetComponent<RectTransform>(),new Vector2(.06f,.04f),new Vector2(.94f,.20f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        var cancel=MakeButton(card.transform,"FECHAR",new Color(.10f,.21f,.23f),ink,14,()=>{targetPickerOpen=false;RenderPage();});
        Position(cancel.GetComponent<RectTransform>(),new Vector2(.32f,.04f),new Vector2(.68f,.17f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void PositionBattleUtility(RectTransform element,bool compact,int index)
    {
        if(Application.isMobilePlatform)
        {
            Rect touch=NacarBattleLayout.TouchUtility(compact,index,uiSafeRoot.rect.height);
            Position(element,touch.min,touch.max,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            Text touchLabel=element.GetComponentInChildren<Text>();
            if(touchLabel!=null)
            {
                touchLabel.resizeTextForBestFit=true;
                touchLabel.resizeTextMinSize=11;
                touchLabel.resizeTextMaxSize=16;
            }
            return;
        }
        Rect rect=NacarBattleLayout.Utility(compact,index);
        Position(element,rect.min,rect.max,new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        Text label=element.GetComponentInChildren<Text>();
        if(label!=null){label.resizeTextForBestFit=true;label.resizeTextMinSize=9;label.resizeTextMaxSize=13;}
    }

    private bool CompactBattleLayout()
    {
#if UNITY_EDITOR
        if(forceCompactBattlePreview) return true;
        if(forceWideBattlePreview) return false;
#endif
        return uiSafeRoot!=null && NacarBattleLayout.Compact(uiSafeRoot.rect.width,uiSafeRoot.rect.height);
    }

    private void RenderTurnForecast()
    {
        var living=crew.Where(id=>heroHp.ContainsKey(id) && heroHp[id]>0)
            .Concat(Enumerable.Range(0,enemyHp.Length).Where(i=>enemyHp[i]>0).Select(i=>-i-1)).ToList();
        var forecast=NacarCombatRules.PredictTurns(living,combatTurnMeters,CombatActorSpeed,activeTurnActor,6);
        var panel=MakeFramedPanel(battleTopLayer,"Previsão de iniciativa");
        bool compact=CompactBattleLayout();
        Position(panel.rectTransform,compact?new Vector2(.52f,.77f):new Vector2(.54f,.89f),
            compact?new Vector2(.965f,.875f):new Vector2(.82f,.99f),new Vector2(1,1),Vector2.zero,Vector2.zero);
        var heading=MakeText(panel.transform,"Initiative label",11,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        heading.text="RITMO  /  PRÓXIMOS TURNOS";
        Position(heading.rectTransform,new Vector2(.04f,.60f),new Vector2(.96f,.88f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        for(int i=0;i<forecast.Count;i++)
        {
            int actor=forecast[i];
            bool enemy=actor<0;
            Color accent=enemy?new Color(.92f,.46f,.29f):Roster[actor].color;
            var tile=MakePanel(panel.transform,"Turn forecast",Color.Lerp(new Color(.035f,.10f,.11f),accent,i==0?.48f:.19f));
            float x=.035f+i*.155f;
            Position(tile.rectTransform,new Vector2(x,.10f),new Vector2(x+.145f,.57f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var label=MakeText(tile.transform,"Actor",12,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
            label.text=enemy?"INIM. "+(-actor):Roster[actor].name;
            label.resizeTextForBestFit=true; label.resizeTextMinSize=9; label.resizeTextMaxSize=12;
            Stretch(label.rectTransform,1,1,1,1);
        }
    }

    private void RenderBattleRoster()
    {
        var bar=MakePanel(content,"Battle roster",new Color(.025f,.09f,.10f,.91f));
        Rect rosterRect=NacarBattleLayout.Roster(CompactBattleLayout());
        Position(bar.rectTransform,rosterRect.min,rosterRect.max,new Vector2(.5f,0),Vector2.zero,Vector2.zero);
        for(int i=0;i<crew.Count && i<3;i++)
        {
            int id=crew[i]; Hero h=Roster[id];
            float left=.03f+i*.32f;
            bool active=!enemyPhase && id==activeTurnActor;
            var card=MakePanel(bar.transform,"Hero battle card",active?new Color(.17f,.32f,.29f,.98f):new Color(.05f,.16f,.17f,.96f));
            Position(card.rectTransform,new Vector2(left,.1f),new Vector2(left+.29f,.9f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            bool illustrated=AddPortrait(card.transform,h,new Vector2(.02f,.10f),new Vector2(.41f,.90f));
            if(!illustrated)
            {
                var dot=MakePanel(card.transform,"Hero color",h.color);
                Position(dot.rectTransform,new Vector2(0,.18f),new Vector2(.20f,.82f),new Vector2(.5f,.5f),new Vector2(10,0),new Vector2(-4,0));
            }
            var name=MakeText(card.transform,"Hero name",15,ink,TextAnchor.MiddleLeft,FontStyle.Bold); name.text=h.name+"   Nv."+levels[id];
            Position(name.rectTransform,new Vector2(illustrated ? .43f : .23f,.45f),new Vector2(.98f,1),new Vector2(0,1),new Vector2(0,-6),new Vector2(-6,-32));
            var hp=MakeText(card.transform,"Hero hp",12,muted,TextAnchor.MiddleLeft,FontStyle.Normal); hp.text="VIDA   "+heroHp[id]+" / "+HeroMaxHp(id)+
                (wardPoints[id]>0?"   ·   BAR. "+wardPoints[id]+"/"+NacarGuardRules.WardCapacity(HeroMaxHp(id)):"");
            hp.resizeTextForBestFit=true; hp.resizeTextMinSize=9; hp.resizeTextMaxSize=12;
            Position(hp.rectTransform,new Vector2(illustrated ? .43f : .23f,.18f),new Vector2(.98f,.48f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            float meter=active?100f:(combatTurnMeters.ContainsKey(id)?Mathf.Clamp(combatTurnMeters[id],0f,100f):0f);
            var speed=MakeText(card.transform,"Hero turn speed",10,gold,TextAnchor.MiddleRight,FontStyle.Bold); speed.text="RITMO  "+Mathf.RoundToInt(meter)+"%   ·   VEL. "+HeroSpeed(id);
            Position(speed.rectTransform,new Vector2(.58f,.02f),new Vector2(.98f,.16f),new Vector2(1,.5f),Vector2.zero,Vector2.zero);
            var meterBack=MakePanel(card.transform,"Current meter track",new Color(.015f,.055f,.06f,.95f));
            Position(meterBack.rectTransform,new Vector2(illustrated ? .43f : .23f,.03f),new Vector2(.56f,.13f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            var meterFill=MakePanel(meterBack.transform,"Current meter fill",active?gold:Color.Lerp(h.color,gold,.28f));
            Position(meterFill.GetComponent<RectTransform>(),new Vector2(0,0),new Vector2(Mathf.Max(.01f,meter/100f),1),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
        }
    }

    private string TacticalName(Role role)
    {
        switch(role)
        {
            case Role.Vanguarda: return "Quebra casco";
            case Role.Vigia: return "Desvio";
            case Role.Tecela: return "Restauração";
            default: return "Bastião";
        }
    }

    private void UseTacticalAction()
    {
        if(enemyPhase || playerResolving || enemiesAlive<=0 || victoryPending) return;
        int id=CurrentHero(); Hero hero=Roster[id];
        if(tacticalCooldown.ContainsKey(id) && tacticalCooldown[id]>0) return;
        tacticalCooldown[id]=3;
        bossChargeActorsNeeded.Remove(id);
        PlayHeroSkillAnimation(id);
        if(hero.role==Role.Vanguarda || hero.role==Role.Vigia) StartCoroutine(LungeActor(id,false,selectedTarget));
        string result;
        if(hero.role==Role.Vanguarda)
        {
            PlaySfx("skill-fracture-crack-v02");
            int target=Mathf.Clamp(selectedTarget,0,enemyHp.Length-1);
            QueueStrikeEffect(id,target,hero.color,true);
            int damage=DealHeroDamage(target,Mathf.RoundToInt(HeroAttack(id)*1.35f));
            if(enemyHp[target]>0)
            {
                enemyFractureTurns[target]=Mathf.Max(enemyFractureTurns[target],2);
                PlaySfx("combat-fracture-v01");
            }
            result=damage+" de dano e ruptura por 2 ações";
            if(InterruptBossCharge(target)) result+=" · descarga interrompida";
        }
        else if(hero.role==Role.Vigia)
        {
            PlaySfx("skill-tempo-pulse-v02");
            int target=Mathf.Clamp(selectedTarget,0,enemyHp.Length-1);
            QueueStrikeEffect(id,target,hero.color,true);
            int damage=DealHeroDamage(target,Mathf.RoundToInt(HeroAttack(id)*1.15f));
            int key=-target-1;
            if(enemyHp[target]>0) combatTurnMeters[key]=Mathf.Max(0f,(combatTurnMeters.ContainsKey(key)?combatTurnMeters[key]:0f)-22f);
            PlaySfx("combat-initiative-v01");
            result=damage+" de dano e atraso de 22 no Ritmo";
        }
        else if(hero.role==Role.Tecela)
        {
            PlaySfx("skill-heal-chime-v02");
            int amount=20+(skillRanks[id]-1)*3;
            foreach(int ally in crew) RestoreHeroHealth(ally,amount,id);
            PlayTeamSupportEffect(id,hero.color,false);
            result="cura de "+amount+" para a tripulação";
        }
        else
        {
            PlaySfx("skill-ward-ring-v02");
            int amount=18+(skillRanks[id]-1)*3;
            amount=NacarPassiveRules.Ward(hero.passive,amount);
            int granted=0;
            foreach(int ally in crew) if(heroHp[ally]>0) granted+=GrantWard(ally,id,amount);
            PlayTeamSupportEffect(id,hero.color,true);
            result="+"+granted+" de barreira distribuída à tripulação";
        }
        notice=hero.name+" usa "+TacticalName(hero.role)+" · "+result+".";
        FinishPlayerAction();
    }

    private void UseGuard()
    {
        if(enemyPhase || playerResolving || victoryPending || enemiesAlive<=0) return;
        int id=CurrentHero();
        if(!NacarGuardRules.CanGuard(heroHp[id]>0,guarding.Contains(id))) return;
        guarding.Add(id); bossChargeActorsNeeded.Remove(id);
        PlayPrototypeReaction(id,"Guard");
        PlayTeamSupportEffect(id,new Color(.48f,.83f,.98f),true);
        notice=Roster[id].name+" se defende. O próximo golpe causa 30% menos dano.";
        FinishPlayerAction();
    }

    private int GrantWard(int ally,int source,int amount)
    {
        int gain=NacarGuardRules.WardGain(wardPoints[ally],amount,HeroMaxHp(ally));
        if(gain<=0) return 0;
        wardPoints[ally]+=gain;
        wardSources[ally]=source;
        performance.AddWard(ally,source,gain);
        SyncWardVisual(ally);
        return gain;
    }

    private int GuardIncoming(int id,int damage)
    {
        damage=NacarPassiveRules.Incoming(Roster[id].passive,damage,heroHp[id],HeroMaxHp(id));
        if(damage<=0 || !guarding.Remove(id)) return damage;
        int reduced=NacarGuardRules.Damage(damage,true);
        performance.Protect(id,damage-reduced);
        return reduced;
    }

    private void PlayerAction(bool special)
    {
        if(enemyPhase || playerResolving || enemiesAlive<=0) return;
        int heroId=CurrentHero(); Hero hero=Roster[heroId];
        if(special && skillCooldown.ContainsKey(heroId) && skillCooldown[heroId]>0)
        {
            notice=hero.skill+" recarrega por mais "+skillCooldown[heroId]+" turno(s) do navegante."; RenderPage(); return;
        }
        if(special) PlayHeroSkillAnimation(heroId);
        bossChargeActorsNeeded.Remove(heroId);
        if(special && hero.role==Role.Guardiao)
        {
            PlaySfx(SkillAudioKey(hero.skillProfile));
            int ward=NacarPassiveRules.Ward(hero.passive,24+(skillRanks[heroId]-1)*6+hero.barrierBonus);
            int granted=0;
            foreach(int id in crew) if(heroHp[id]>0) granted+=GrantWard(id,heroId,ward);
            PlayTeamSupportEffect(heroId,new Color(.44f,.76f,.96f),true);
            foreach(int id in crew) if(heroHp[id]>0) SyncWardVisual(id);
            notice=hero.name+" ergue "+hero.skill+" · "+granted+" de proteção distribuída.";
            if(hero.skillProfile=="salt-ward")
            {
                int accelerated=0;
                foreach(int ally in crew)
                {
                    if(NacarWardSupportRules.CanAccelerate(heroId,ally,heroHp[ally]>0,skillCooldown[ally]))
                    {
                        skillCooldown[ally]=NacarWardSupportRules.CooldownAfterPulse(skillCooldown[ally]);
                        accelerated++;
                        VisualActor actor=actors.FirstOrDefault(a=>a.id==ally && !a.enemy);
                        if(actor!=null && actor.root!=null)
                        {
                            Vector3 point=actor.root.position+Vector3.up*(actor.billboard?1.05f:1.2f);
                            SpawnOrbitHalo(point,new Color(.96f,.79f,.46f),.85f);
                        }
                    }
                }
                notice+=" "+accelerated+" aliado(s) recuperam 1 turno de técnica.";
            }
            SetTechniqueCooldown(heroId);
        }
        else if(special && IsRescueAvailable(heroId))
        {
            PlaySfx(SkillAudioKey("heal-single"));
            PlayTeamSupportEffect(heroId,new Color(.45f,.91f,.86f),false);
            int fallen=crew.Contains(supportTarget) && heroHp[supportTarget]<=0?supportTarget:crew.First(id=>heroHp[id]<=0);
            heroHp[fallen]=NacarCombatRules.RevivalHealth(HeroMaxHp(fallen),skillRanks[heroId]);
            performance.Heal(heroId,heroHp[fallen]);
            revivalUsed=true;
            VisualActor rescued=actors.FirstOrDefault(a=>a.id==fallen && !a.enemy);
            if(rescued!=null && rescued.root!=null)
            {
                rescued.fallStarted=-1f; rescued.motionOffset=Vector3.zero; rescued.impactWeight=0f;
                rescued.root.gameObject.SetActive(true);
                SpawnHealingSpiral(rescued.root.position+Vector3.up*.9f);
            }
            notice=hero.name+" usa "+hero.skill+" e reanima "+Roster[fallen].name+" com "+heroHp[fallen]+" de vida.";
            SetTechniqueCooldown(heroId);
        }
        else if(special && (hero.skillProfile=="heal-single" || hero.skillProfile=="revive-heal"))
        {
            PlaySfx(SkillAudioKey("heal-single"));
            var caster=actors.FirstOrDefault(a=>a.id==heroId && !a.enemy && a.root!=null);
            if(caster!=null) SpawnGroundRipple(caster.root.position+Vector3.up*.12f,new Color(.45f,.91f,.86f),1.2f);
            if(heroId==0) PlayNemiChartEffect(heroId);
            int lowest=crew.Contains(supportTarget) && heroHp[supportTarget]>0?supportTarget:HealingTarget();
            int healed=38+(skillRanks[heroId]-1)*5;
            int recovered=lowest>=0?RestoreHeroHealth(lowest,healed,heroId):0;
            notice=hero.name+" entoa "+hero.skill+(recovered>0?" · "+Roster[lowest].name+" recupera "+recovered+" de vida.":" · nenhum aliado precisa de cura.");
            SetTechniqueCooldown(heroId);
        }
        else if(special && hero.skillProfile=="heal-team")
        {
            PlaySfx(SkillAudioKey(hero.skillProfile));
            PlayTeamSupportEffect(heroId,new Color(.55f,.94f,.78f),false);
            int healed=26+(skillRanks[heroId]-1)*5;
            foreach(int id in crew) RestoreHeroHealth(id,healed,heroId);
            notice=hero.name+" toca "+hero.skill+" e restaura toda a equipe.";
            SetTechniqueCooldown(heroId);
        }
        else if(special && hero.skillProfile=="relay-heal")
        {
            PlaySfx(SkillAudioKey(hero.skillProfile));
            PlayTeamSupportEffect(heroId,new Color(.43f,.93f,.86f),false);
            int healed=18+(skillRanks[heroId]-1)*4;
            int advanced=0;
            foreach(int allyId in crew.Where(id=>heroHp.ContainsKey(id) && heroHp[id]>0))
            {
                RestoreHeroHealth(allyId,healed,heroId);
                if(allyId==heroId) continue;
                combatTurnMeters[allyId]=Mathf.Min(100f,(combatTurnMeters.ContainsKey(allyId)?combatTurnMeters[allyId]:0f)+24f);
                VisualActor ally=actors.FirstOrDefault(actor=>actor.id==allyId && !actor.enemy);
                if(ally!=null && ally.root!=null)
                {
                    Vector3 point=ally.root.position+Vector3.up*(ally.billboard?1.02f:.92f);
                    SpawnGroundRipple(point,new Color(.36f,.91f,.84f),.86f);
                    SpawnOrbitHalo(point,new Color(.52f,.96f,.88f),.9f);
                }
                advanced++;
            }
            notice=hero.name+" usa "+hero.skill+" · a tripulação recupera "+healed+" de vida e "+advanced+" aliado(s) avançam 24 pontos no Ritmo.";
            SetTechniqueCooldown(heroId);
        }
        else if(hero.role==Role.Tecela && special)
        {
            PlaySfx(SkillAudioKey(hero.skillProfile));
            PlayTeamSupportEffect(heroId,new Color(.55f,.94f,.78f),false);
            int lowest=HealingTarget();
            if(lowest>=0) RestoreHeroHealth(lowest,38+(skillRanks[heroId]-1)*5,heroId);
            notice=hero.name+" usa "+hero.skill+" e restaura a tripulação.";
            SetTechniqueCooldown(heroId);
        }
        else
        {
            PlaySfx(special?SkillAudioKey(hero.skillProfile):"combat-blade-air-v02");
            int target=Mathf.Clamp(selectedTarget,0,enemyHp.Length-1);
            int damage=Mathf.Max(8,HeroAttack(heroId)+(special?(skillRanks[heroId]-1)*2:0));
            Color strikeColor=Color.Lerp(hero.color,new Color(1f,.84f,.52f),special?.42f:.12f);
            StartCoroutine(LungeActor(heroId,false,target,special?NacarAttackPose.ForProfile(hero.skillProfile):NacarAttackPose.Style.Strike));
            if(special && hero.skillProfile=="sweep")
            {
                int total=0;
                for(int i=0;i<enemyHp.Length;i++) if(enemyHp[i]>0){QueueStrikeEffect(heroId,i,strikeColor,true);total+=DealHeroDamage(i,Mathf.RoundToInt(damage*SkillDamageMultiplier(hero)));}
                notice=hero.name+" gira "+hero.skill+" e atinge a linha inimiga · "+total+" de dano.";
                SetTechniqueCooldown(heroId);
            }
            else if(special && hero.skillProfile=="double-strike")
            {
                QueueStrikeEffect(heroId,target,strikeColor,true);
                int first=DealHeroDamage(target,Mathf.RoundToInt(damage*SkillDamageMultiplier(hero)));
                int secondTarget=NacarCombatRules.SecondStrikeTarget(target,enemyHp);
                int second=0;
                if(secondTarget>=0)
                {
                    QueueStrikeEffect(heroId,secondTarget,strikeColor,true);
                    second=DealHeroDamage(secondTarget,Mathf.RoundToInt(damage*SkillDamageMultiplier(hero)));
                }
                notice=hero.name+" dispara "+hero.skill+" · "+(secondTarget>=0?"dois impactos":"um impacto")+", "+(first+second)+" de dano.";
                SetTechniqueCooldown(heroId);
            }
            else if(special && hero.skillProfile=="drag-strike")
            {
                QueueStrikeEffect(heroId,target,strikeColor,true);
                int total=DealHeroDamage(target,Mathf.RoundToInt(damage*SkillDamageMultiplier(hero)));
                if(enemyHp[target]>0)
                {
                    int actorKey=-target-1;
                    enemyDragTurns[target]=1;
                    combatTurnMeters[actorKey]=Mathf.Max(0f,(combatTurnMeters.ContainsKey(actorKey)?combatTurnMeters[actorKey]:0f)-28f);
                    VisualActor targetActor=actors.FirstOrDefault(x=>x.id==target && x.enemy);
                    if(targetActor!=null && targetActor.root!=null)
                    {
                        Vector3 point=targetActor.root.position+Vector3.up*(targetActor.billboard?1.0f:.9f);
                        SpawnGroundRipple(point,new Color(.43f,.72f,1f),1.05f);
                        SpawnOrbitHalo(point,new Color(.43f,.72f,1f),.85f);
                    }
                    notice=hero.name+" refrata "+hero.skill+" · "+total+" de dano; Arrasto reduz o Ritmo do alvo.";
                }
                else notice=hero.name+" refrata "+hero.skill+" · "+total+" de dano.";
                SetTechniqueCooldown(heroId);
            }
            else if(special && (hero.skillProfile=="tempo-strike" || hero.skillProfile=="ward-strike"))
            {
                QueueStrikeEffect(heroId,target,strikeColor,true);
                int dealt=DealHeroDamage(target,Mathf.RoundToInt(damage*SkillDamageMultiplier(hero)));
                if(hero.skillProfile=="tempo-strike")
                {
                    PlaySfx("combat-initiative-v01");
                    float gain=20f+(skillRanks[heroId]-1)*3f;
                    combatTurnMeters[heroId]=Mathf.Min(100f,(combatTurnMeters.ContainsKey(heroId)?combatTurnMeters[heroId]:0f)+gain);
                    notice=hero.name+" usa "+hero.skill+" · "+dealt+" de dano e +"+gain+" de Ritmo próprio.";
                }
                else
                {
                    int ally=NacarCombatRules.HealingTarget(crew,id=>heroHp[id],HeroMaxHp);
                    if(ally<0) ally=crew.Where(id=>heroHp[id]>0).OrderBy(id=>heroHp[id]/(float)HeroMaxHp(id)).ThenBy(id=>id).First();
                    int ward=NacarPassiveRules.Ward(hero.passive,16+(skillRanks[heroId]-1)*4);
                    int granted=GrantWard(ally,heroId,ward);
                    notice=hero.name+" usa "+hero.skill+" · "+dealt+" de dano e concede "+granted+" de barreira a "+Roster[ally].name+".";
                }
                SetTechniqueCooldown(heroId);
            }
            else if(special && hero.skillProfile=="recoil-strike")
            {
                PlaySfx("skill-nacre-heal-v01");
                QueueStrikeEffect(heroId,target,strikeColor,true);
                int dealt=DealHeroDamage(target,Mathf.RoundToInt(damage*SkillDamageMultiplier(hero)));
                int restored=Mathf.CeilToInt(dealt*(.28f+(skillRanks[heroId]-1)*.025f));
                RestoreHeroHealth(heroId,restored,heroId);
                VisualActor actor=actors.FirstOrDefault(x=>x.id==heroId && !x.enemy);
                if(actor!=null && actor.root!=null)
                {
                    Vector3 point=actor.root.position+Vector3.up*(actor.billboard?1.05f:.95f);
                    SpawnGroundRipple(point,new Color(.42f,.88f,.77f),.92f);
                    SpawnOrbitHalo(point,new Color(.55f,.94f,.78f),.96f);
                    SpawnImpactBurst(point,new Color(.55f,.94f,.78f),12,.82f);
                }
                notice=hero.name+" rasga a corrente com "+hero.skill+" e recupera "+restored+" de vida.";
                SetTechniqueCooldown(heroId);
            }
            else
            {
                float multiplier=special?SkillDamageMultiplier(hero):1f;
                QueueStrikeEffect(heroId,target,strikeColor,special);
                int total=DealHeroDamage(target,Mathf.RoundToInt(damage*multiplier));
                if(special){SetTechniqueCooldown(heroId); if(hero.skillProfile=="mark-strike" && enemyHp[target]>0) markedEnemy=target;}
                if(hero.skillProfile=="fracture-strike" && special && enemyHp[target]>0)
                {
                    PlaySfx("combat-fracture-v01");
                    enemyFractureTurns[target]=Mathf.Max(enemyFractureTurns[target],2);
                    VisualActor targetActor=actors.FirstOrDefault(x=>x.id==target && x.enemy);
                    if(targetActor!=null && targetActor.root!=null)
                    {
                        Vector3 point=targetActor.root.position+Vector3.up*(targetActor.billboard?1.0f:.9f);
                        SpawnGroundRipple(point,new Color(1f,.55f,.30f),1.15f);
                        SpawnImpactBurst(point,new Color(1f,.55f,.30f),14,.92f);
                    }
                    notice=hero.name+" rompe o casco com "+hero.skill+" · "+total+" de dano; o alvo recebe 25% a mais por 2 ações.";
                    if(InterruptBossCharge(target)) notice+=" Descarga interrompida!";
                }
                else if(hero.skillProfile=="mark-strike" && special) notice=hero.name+" revela a brecha com "+hero.skill+" · "+total+" de dano; o próximo golpe contra o alvo será ampliado.";
                else if(hero.skillProfile=="resonance-strike" && special)
                {
                    int advanced=0;
                    foreach(int allyId in crew.Where(id=>id!=heroId && heroHp.ContainsKey(id) && heroHp[id]>0))
                    {
                        combatTurnMeters[allyId]=Mathf.Min(100f,(combatTurnMeters.ContainsKey(allyId)?combatTurnMeters[allyId]:0f)+18f);
                        VisualActor ally=actors.FirstOrDefault(actor=>actor.id==allyId && !actor.enemy);
                        if(ally!=null && ally.root!=null)
                        {
                            Vector3 point=ally.root.position+Vector3.up*(ally.billboard?1.02f:.92f);
                            SpawnGroundRipple(point,new Color(.34f,.91f,.83f),.82f);
                            SpawnOrbitHalo(point,new Color(.44f,.96f,.86f),.88f);
                        }
                        advanced++;
                    }
                    notice=hero.name+" devolve o pulso com "+hero.skill+" · "+total+" de dano; "+advanced+" aliado(s) avançam 18 pontos no Ritmo.";
                }
                else notice=special?hero.name+" ativa "+hero.skill+" · "+total+" de dano!":hero.name+" ataca · "+total+" de dano.";
            }
        }
        FinishPlayerAction();
    }

    private void SetTechniqueCooldown(int id)
    {
        skillCooldown[id]=NacarTechniqueRules.Cooldown(NacarTechniqueRules.BaseCooldown(Roster[id].skillProfile),skillRanks[id]);
    }

    private void FinishPlayerAction()
    {
        playerResolving=true;
        RenderPage();
        StartCoroutine(CompletePlayerAction(battleSession));
    }

    private IEnumerator CompletePlayerAction(int session)
    {
        yield return new WaitForSeconds(NacarStrikeMotion.ImpactDelay+.12f);
        while(IsBattleSession(session) && page==Page.Settings) yield return null;
        if(!IsBattleSession(session)) yield break;
        playerResolving=false;
        AdvanceTurn();
        RenderPage();
        QueueAutoBattleAction();
    }

    private void PlayHeroSkillAnimation(int heroId)
    {
        Hero hero=Roster[heroId];
        if(string.IsNullOrWhiteSpace(hero.skillAnimationTrigger)) return;
        VisualActor actor=actors.FirstOrDefault(item=>item.id==heroId && !item.enemy);
        if(actor==null || actor.root==null) return;
        Animator animator=actor.root.GetComponentInChildren<Animator>(true);
        if(animator!=null && animator.runtimeAnimatorController!=null)
            animator.SetTrigger(animator.runtimeAnimatorController.name=="NemiPrototype" ? "Cast" : hero.skillAnimationTrigger);
    }
    private void PlayPrototypeReaction(int heroId,string trigger)
    {
        VisualActor actor=actors.FirstOrDefault(item=>item.id==heroId && !item.enemy);
        if(actor==null || actor.root==null) return;
        Animator animator=actor.root.GetComponentInChildren<Animator>(true);
        if(animator!=null && animator.runtimeAnimatorController!=null && animator.runtimeAnimatorController.name=="NemiPrototype")
            animator.SetTrigger(trigger);
    }
    private void PlayEnemyAttackAnimation(int enemyId)
    {
        if(CurrentBattleRegion()==null) return;
        VisualActor actor=actors.FirstOrDefault(item=>item.id==enemyId && item.enemy);
        if(actor==null || actor.root==null) return;
        Animator animator=actor.root.GetComponentInChildren<Animator>(true);
        if(animator!=null && animator.runtimeAnimatorController!=null)
            animator.SetTrigger(animator.runtimeAnimatorController.name=="NemiPrototype" ? "Cast" : "Attack");
    }

    private int HealingTarget()
    {
        return NacarCombatRules.HealingTarget(crew,id=>heroHp[id],HeroMaxHp);
    }

    private void ToggleAutoBattle()
    {
        autoBattle=!autoBattle;
        if(!autoBattle && autoBattleRoutine!=null)
        {
            StopCoroutine(autoBattleRoutine);
            autoBattleRoutine=null;
        }
        PlaySfx("ui-shell-click-v01");
        RenderPage();
        QueueAutoBattleAction();
    }

    private void CycleBattleSpeed()
    {
        battleSpeed=NacarBattleSpeed.Next(battleSpeed);
        Time.timeScale=NacarBattleSpeed.TimeScale(page==Page.Settings,page==Page.Expedition,battleSpeed);
        SaveGame(); PlaySfx("ui-shell-click-v01"); RenderPage();
    }

    private string AutomaticTargetPolicyLabel()
    {
        switch(automaticTargetPolicy)
        {
            case AutomaticTargetPolicy.MenorVida: return "MENOR VIDA";
            case AutomaticTargetPolicy.ProximoTurno: return "PRÓXIMO TURNO";
            case AutomaticTargetPolicy.Finalizar: return "FINALIZAR";
            default: return "BRECHA";
        }
    }

    private void CycleAutomaticTargetPolicy()
    {
        automaticTargetPolicy=(AutomaticTargetPolicy)(((int)automaticTargetPolicy+1)%4);
        SaveGame();
        PlaySfx("ui-shell-click-v01");
        notice="Prioridade automática: "+AutomaticTargetPolicyLabel()+".";
        RenderPage();
    }

    private int ChooseAutomaticTarget()
    {
        int[] alive=Enumerable.Range(0,enemyHp.Length).Where(i=>enemyHp[i]>0).ToArray();
        if(alive.Length==0) return -1;
        int chargedBoss=NacarAutoTargetRules.ChargedBoss(alive,bossAttackCharged,i=>EnemyArchetype(i,campaignWave));
        if(chargedBoss>=0) return chargedBoss;
        int weakest=alive.OrderBy(i=>enemyHp[i]/(float)GetWaveEnemyHealth(campaignWave)[i]).ThenBy(i=>i).First();
        switch(automaticTargetPolicy)
        {
            case AutomaticTargetPolicy.MenorVida:
                return weakest;
            case AutomaticTargetPolicy.ProximoTurno:
                return NacarAutoTargetRules.NextEnemy(alive,combatTurnMeters,CombatActorSpeed);
            case AutomaticTargetPolicy.Finalizar:
                int hero=CurrentHero();
                return NacarAutoTargetRules.Finish(alive,i=>enemyHp[i],
                    i=>PreviewHitDamage(hero,i,Mathf.Max(8,HeroAttack(hero))),
                    i=>Mathf.Max(0f,100f-(combatTurnMeters.TryGetValue(-i-1,out float meter)?meter:0f))/Mathf.Max(1,CombatActorSpeed(-i-1)));
            default:
                if(markedEnemy>=0 && markedEnemy<enemyHp.Length && enemyHp[markedEnemy]>0) return markedEnemy;
                int fractured=alive.Where(i=>enemyFractureTurns[i]>0).OrderBy(i=>enemyHp[i]/(float)GetWaveEnemyHealth(campaignWave)[i]).ThenBy(i=>i).DefaultIfEmpty(-1).First();
                int active=CurrentHero();
                int affinityTarget=alive.OrderByDescending(i=>AffinityRelation(Roster[active].affinity,EnemyAffinity(i)))
                    .ThenBy(i=>enemyHp[i]/(float)GetWaveEnemyHealth(campaignWave)[i]).ThenBy(i=>i).First();
                return fractured>=0?fractured:affinityTarget;
        }
    }

    private void QueueAutoBattleAction()
    {
        if(!autoBattle || autoBattleRoutine!=null || !CanDispatchAutomaticAction()) return;
        autoBattleRoutine=StartCoroutine(AutoBattleAction());
    }

    private bool CanDispatchAutomaticAction()
    {
        return autoBattle && page==Page.Expedition && battleStarted && !enemyPhase && !playerResolving &&
            !victoryPending && !defeatPending && enemiesAlive>0;
    }

    private IEnumerator AutoBattleAction()
    {
        yield return new WaitForSeconds(.38f);
        autoBattleRoutine=null;
        if(!CanDispatchAutomaticAction()) yield break;
        int heroId=CurrentHero();
        Hero hero=Roster[heroId];
        selectedTarget=ChooseAutomaticTarget();
        if(selectedTarget<0) yield break;
        bool special=skillCooldown.ContainsKey(heroId) && skillCooldown[heroId]<=0;
        bool interruptTarget=NacarBossBreakRules.Interrupts(bossAttackCharged,EnemyArchetype(selectedTarget,campaignWave),enemyHp[selectedTarget]);
        bool tacticalReady=!tacticalCooldown.ContainsKey(heroId) || tacticalCooldown[heroId]==0;
        if(interruptTarget && hero.role==Role.Vanguarda)
        {
            if(special && hero.skillProfile=="fracture-strike") { PlayerAction(true); yield break; }
            if(tacticalReady) { UseTacticalAction(); yield break; }
        }
        if(special && hero.role==Role.Guardiao)
            special=crew.Any(id=>heroHp[id]>0 && (!wardPoints.ContainsKey(id) || wardPoints[id]<8)) ||
                (hero.skillProfile=="salt-ward" && crew.Any(id=>NacarWardSupportRules.CanAccelerate(heroId,id,heroHp[id]>0,skillCooldown[id])));
        else if(special && hero.role==Role.Tecela)
        {
            if(hero.skillProfile=="revive-heal" && !revivalUsed && crew.Any(id=>heroHp[id]<=0)) special=true;
            else if(hero.skillProfile=="heal-team")
                special=crew.Where(id=>heroHp[id]>0).Sum(id=>HeroMaxHp(id)-heroHp[id])>=26+(skillRanks[heroId]-1)*5;
            else if(hero.skillProfile=="relay-heal")
                special=crew.Any(id=>heroHp[id]>0 && heroHp[id]<=HeroMaxHp(id)*.78f) ||
                    crew.Any(id=>id!=heroId && heroHp[id]>0 && (!combatTurnMeters.ContainsKey(id) || combatTurnMeters[id]<65f));
            else special=HealingTarget()>=0 && crew.Any(id=>heroHp[id]>0 && heroHp[id]<=HeroMaxHp(id)*.68f);
        }
        else if(special && hero.skillProfile=="drag-strike")
            special=enemyDragTurns[selectedTarget]<=0;
        if(!special && tacticalCooldown.ContainsKey(heroId) && tacticalCooldown[heroId]==0)
        {
            bool useful=hero.role==Role.Tecela?crew.Any(id=>heroHp[id]>0 && heroHp[id]<HeroMaxHp(id)*.75f):
                hero.role==Role.Guardiao?crew.Any(id=>heroHp[id]>0 && wardPoints[id]<8):
                hero.role==Role.Vanguarda?enemyFractureTurns[selectedTarget]==0:true;
            if(useful){UseTacticalAction();yield break;}
        }
        if(!special && NacarGuardRules.CanGuard(heroHp[heroId]>0,guarding.Contains(heroId)) &&
           heroHp[heroId]<=HeroMaxHp(heroId)*.22f && wardPoints[heroId]==0 && hero.role==Role.Vigia &&
           tacticalCooldown.ContainsKey(heroId) && tacticalCooldown[heroId]>0)
        { UseGuard(); yield break; }
        PlayerAction(special);
    }

    private void QueueStrikeEffect(int heroId,int enemyId,Color tint,bool charged)
    {
        VisualActor source=actors.FirstOrDefault(x=>x.id==heroId && !x.enemy);
        VisualActor target=actors.FirstOrDefault(x=>x.id==enemyId && x.enemy);
        if(source==null || target==null || source.root==null || target.root==null) return;
        Vector3 from=source.root.position+Vector3.up*(source.billboard?1.30f:1.48f);
        Vector3 to=target.root.position+Vector3.up*(target.billboard?1.28f:1.42f);
        var style=NacarStrikeMotion.ForProfile(Roster[heroId].skillProfile,charged);
        StartCoroutine(StrikeEffect(from,to,tint,charged,style));
    }

    private static string SkillAudioKey(string profile)
    {
        switch(profile)
        {
            case "salt-ward": return "skill-shell-ward-v01";
            case "strike": case "barrier": case "heal-single": case "heal-team":
            case "revive-heal": return "skill-heal-single-v03";
            case "relay-heal": case "sweep": case "double-strike": case "drag-strike":
            case "recoil-strike": case "fracture-strike": case "mark-strike":
            case "heavy-strike": case "resonance-strike": case "tempo-strike": case "ward-strike":
                return "skill-"+profile+"-v03";
            default: return "skill-strike-v03";
        }
    }

    private IEnumerator StrikeEffect(Vector3 from,Vector3 to,Color tint,bool charged,NacarStrikeMotion.Style style)
    {
        int session=battleSession;
        var beamObject=new GameObject(charged?"Skill wake arc":"Nacre wake slash");
        var beam=beamObject.AddComponent<LineRenderer>();
        beam.useWorldSpace=true; beam.positionCount=25; beam.loop=false; beam.alignment=LineAlignment.View;
        beam.numCapVertices=3; beam.widthMultiplier=charged?.17f:.095f;
        Material beamMaterial=CreateVfxMaterial(); beam.material=beamMaterial;
        Gradient gradient=new Gradient();
        gradient.SetKeys(new[]{new GradientColorKey(Color.white,0f),new GradientColorKey(tint,.42f),new GradientColorKey(tint,1f)},new[]{new GradientAlphaKey(.96f,0f),new GradientAlphaKey(.78f,.72f),new GradientAlphaKey(.02f,1f)});
        beam.colorGradient=gradient;
        // Reveal the wake from caster to target before the impact resolves.
        float windup=0f;
        while(windup<NacarStrikeMotion.ImpactDelay)
        {
            if(!IsBattleSession(session)) { Destroy(beamObject); Destroy(beamMaterial); yield break; }
            Vector2 interval=NacarStrikeMotion.WakeInterval(windup);
            for(int i=0;i<beam.positionCount;i++)
            {
                float u=Mathf.Lerp(interval.x,interval.y,i/(float)(beam.positionCount-1));
                beam.SetPosition(i,NacarStrikeMotion.Point(from,to,u,style));
            }
            windup+=Time.deltaTime;
            yield return null;
        }
        if(!IsBattleSession(session))
        {
            Destroy(beamObject); Destroy(beamMaterial); yield break;
        }
        TriggerCameraShake(charged?.14f:.07f);
        if(charged) TriggerBattleFocus(to);
        if(charged) SpawnStrikeAccent(from,to,tint,style);
        SpawnGroundRipple(to,tint,charged?1.5f:1f);
        PlaySfx(charged?"combat-glass-hit-v02":"combat-heavy-hit-v02");
        SpawnOrbitHalo(to,tint,charged?1.08f:.78f);
        SpawnImpactShards(to,to-from,tint,style,charged);
        SpawnImpactBurst(to,tint,charged?32:22,charged?1.45f:1.18f);
        for(int i=0;i<beam.positionCount;i++)
            beam.SetPosition(i,NacarStrikeMotion.Point(from,to,Mathf.Lerp(.52f,1f,i/(float)(beam.positionCount-1)),style));
        float time=0f; const float duration=.28f;
        while(time<duration)
        {
            time+=Time.deltaTime;
            float fade=1f-Mathf.Clamp01(time/duration);
            beam.widthMultiplier=(charged?.17f:.095f)*fade;
            yield return null;
        }
        Destroy(beamObject); Destroy(beamMaterial);
    }

    private void SpawnImpactShards(Vector3 position,Vector3 direction,Color tint,NacarStrikeMotion.Style style,bool charged)
    {
        var root=new GameObject("Fragmentos do impacto",typeof(MeshFilter),typeof(MeshRenderer));
        root.transform.position=position;
        var mesh=new Mesh{name="Fragmentos do impacto"};
        mesh.MarkDynamic();
        mesh.vertices=NacarImpactShards.Vertices(direction,gameCamera==null?Vector3.forward:gameCamera.transform.forward,style,charged,0);
        mesh.triangles=NacarImpactShards.Triangles(NacarImpactShards.Count(style,charged));
        root.GetComponent<MeshFilter>().sharedMesh=mesh;
        var renderer=root.GetComponent<MeshRenderer>();
        var material=new Material(Resources.Load<Material>("NacarSprite"));
        material.color=Color.Lerp(tint,Color.white,.55f);
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        StartCoroutine(AnimateImpactShards(root,mesh,material,direction,style,charged));
    }

    private IEnumerator AnimateImpactShards(GameObject root,Mesh mesh,Material material,Vector3 direction,
        NacarStrikeMotion.Style style,bool charged)
    {
        float elapsed=0;
        Color original=material.color;
        while(root!=null && elapsed<.48f)
        {
            elapsed+=Time.deltaTime;
            float t=Mathf.Clamp01(elapsed/.48f);
            mesh.vertices=NacarImpactShards.Vertices(direction,gameCamera==null?Vector3.forward:gameCamera.transform.forward,style,charged,t);
            mesh.RecalculateBounds();
            Color fade=original; fade.a=1f-t; material.color=fade;
            yield return null;
        }
        if(root!=null) Destroy(root);
        if(mesh!=null) Destroy(mesh);
        if(material!=null) Destroy(material);
    }

    private void SpawnStrikeAccent(Vector3 from,Vector3 to,Color tint,NacarStrikeMotion.Style style)
    {
        var root=new GameObject("Skill trajectory pearls");
        var material=CreateVfxMaterial();
        material.color=Color.Lerp(tint,Color.white,.35f);
        const int count=7;
        var pearls=new Transform[count];
        for(int i=0;i<count;i++)
        {
            var pearl=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            pearl.name="Trajectory pearl";
            pearl.transform.SetParent(root.transform,false);
            var collider=pearl.GetComponent<Collider>();
            if(collider!=null) Destroy(collider);
            var renderer=pearl.GetComponent<Renderer>();
            renderer.sharedMaterial=material;
            renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
            pearls[i]=pearl.transform;
        }
        StartCoroutine(AnimateStrikeAccent(root,pearls,material,from,to,style));
    }

    private IEnumerator AnimateStrikeAccent(GameObject root,Transform[] pearls,Material material,
        Vector3 from,Vector3 to,NacarStrikeMotion.Style style)
    {
        float elapsed=0f;
        while(root!=null && elapsed<.65f)
        {
            elapsed+=Time.deltaTime;
            for(int i=0;i<pearls.Length;i++)
            {
                float u=Mathf.Clamp01(elapsed/.42f-i*.035f);
                if(pearls[i]==null) continue;
                pearls[i].position=NacarStrikeMotion.Point(from,to,u,style);
                pearls[i].localScale=Vector3.one*Mathf.Max(.001f,Mathf.Sin(u*Mathf.PI)*(.13f-i*.009f));
            }
            yield return null;
        }
        if(root!=null) Destroy(root);
        if(material!=null) Destroy(material);
    }

    private Color BossChargeColor(CampaignRegionRecord region)
    {
        if(region==null) return new Color(.42f,.88f,.82f);
        if(region.key=="agulhas") return new Color(.64f,.58f,1f);
        if(region.key=="tormentas") return new Color(.43f,.84f,1f);
        return new Color(1f,.72f,.36f);
    }

    private void ShowBossChargeVisual(int enemyIndex,CampaignRegionRecord region)
    {
        ClearBossChargeVisual();
        VisualActor boss=actors.FirstOrDefault(actor=>actor.enemy && actor.id==enemyIndex);
        if(boss==null || boss.root==null) return;
        bossChargeVisual=new GameObject("Boss telegraph - "+region.key);
        bossChargeVisual.transform.SetParent(boss.root,false);
        bossChargeVisual.transform.localPosition=Vector3.up*3.0f;
        Color tint=BossChargeColor(region);
        GameObject outer=CreateTorus("Boss charge - outer meridian",bossChargeVisual.transform,Vector3.zero,.55f,.032f,56,tint,.96f,true);
        GameObject inner=CreateTorus("Boss charge - inner meridian",bossChargeVisual.transform,new Vector3(0,0,.035f),.36f,.021f,48,Color.Lerp(tint,Color.white,.38f),.94f,true);
        bossChargeOuter=outer.transform;
        bossChargeInner=inner.transform;
        AddWorldGlow(outer.GetComponent<Renderer>(),tint);
        AddWorldGlow(inner.GetComponent<Renderer>(),Color.Lerp(tint,Color.white,.4f));
        GameObject core=Primitive(PrimitiveType.Sphere,"Boss charge - pearl core",bossChargeVisual.transform,new Vector3(0,0,.07f),Vector3.one*.14f,Color.Lerp(tint,Color.white,.62f),1f);
        AddWorldGlow(core.GetComponent<Renderer>(),tint);
        StartCoroutine(AnimateBossChargeVisual());
    }

    private bool InterruptBossCharge(int target)
    {
        if(target<0 || target>=enemyHp.Length ||
           !NacarBossBreakRules.Interrupts(bossAttackCharged,EnemyArchetype(target,campaignWave),enemyHp[target]))
            return false;
        bossAttackCharged=false;
        bossChargeActorsNeeded.Clear();
        ClearBossChargeVisual();
        combatTurnMeters[-target-1]=0f;
        return true;
    }

    private IEnumerator AnimateBossChargeVisual()
    {
        float time=0f;
        while(bossAttackCharged && bossChargeVisual!=null)
        {
            time+=Time.deltaTime;
            float pulse=.91f+Mathf.Sin(time*7.5f)*.12f;
            bossChargeVisual.transform.localScale=Vector3.one*pulse;
            if(bossChargeOuter!=null) bossChargeOuter.Rotate(Vector3.up,82f*Time.deltaTime,Space.Self);
            if(bossChargeInner!=null) bossChargeInner.Rotate(Vector3.up,-116f*Time.deltaTime,Space.Self);
            yield return null;
        }
    }

    private void ClearBossChargeVisual()
    {
        if(bossChargeVisual!=null)
        {
            foreach(Renderer renderer in bossChargeVisual.GetComponentsInChildren<Renderer>())
                if(renderer!=null && renderer.material!=null) Destroy(renderer.material);
            foreach(MeshFilter filter in bossChargeVisual.GetComponentsInChildren<MeshFilter>())
                if(filter!=null && filter.sharedMesh!=null && filter.sharedMesh.name.StartsWith("Boss charge -")) Destroy(filter.sharedMesh);
            Destroy(bossChargeVisual);
        }
        bossChargeVisual=null;
        bossChargeOuter=null;
        bossChargeInner=null;
    }

    private void QueueIncomingImpact(int heroId,int damage)
    {
        VisualActor target=actors.FirstOrDefault(x=>x.id==heroId && !x.enemy);
        if(target==null || target.root==null) return;
        Vector3 point=target.root.position+Vector3.up*(target.billboard?1.18f:1.35f);
        int attacker=activeTurnActor<0?-activeTurnActor-1:-1;
        StartCoroutine(IncomingImpactEffect(point,target,damage,attacker));
    }

    private IEnumerator IncomingImpactEffect(Vector3 point,VisualActor target,int damage,int attacker)
    {
        int session=battleSession;
        yield return new WaitForSeconds(NacarStrikeMotion.ImpactDelay);
        if(!IsBattleSession(session)) yield break;
        SpawnCombatNumber(point,damage,new Color(1f,.55f,.32f));
        if(target!=null && target.root!=null)
        {
            if(heroHp.ContainsKey(target.id) && heroHp[target.id]<=0) BeginFall(target,attacker);
            else
            {
                PlayPrototypeReaction(target.id,"Flinch");
                StartCoroutine(ReactToHit(target,damage>=30,attacker));
            }
        }
        Color impact=new Color(1f,.48f,.25f);
        TriggerCameraShake(.055f);
        PlaySfx(damage>=30?"combat-heavy-hit-v02":"combat-shell-impact-v01");
        SpawnImpactBurst(point,impact,10,.85f);
        SpawnGroundRipple(point,impact,.72f);
    }

    private int RestoreHeroHealth(int id,int amount,int caster=-1)
    {
        if(!heroHp.ContainsKey(id) || heroHp[id]<=0 || amount<=0) return 0;
        if(caster>=0 && caster<Roster.Length)
            amount=NacarPassiveRules.Healing(Roster[caster].passive,amount,heroHp[id],HeroMaxHp(id));
        int restored=Mathf.Min(amount,Mathf.Max(0,HeroMaxHp(id)-heroHp[id]));
        heroHp[id]+=restored;
        performance.Heal(caster>=0?caster:id,restored);
        if(restored>0)
        {
            VisualActor actor=actors.FirstOrDefault(a=>a.id==id && !a.enemy);
            if(actor!=null && actor.root!=null)
            {
                Vector3 point=actor.root.position+Vector3.up*(actor.billboard?1.65f:1.9f);
                SpawnCombatNumber(point,restored,new Color(.38f,.98f,.70f),true);
                SpawnHealingSpiral(point-Vector3.up*.85f);
                if(caster>=0 && caster!=id)
                {
                    var source=actors.FirstOrDefault(a=>a.id==caster && !a.enemy && a.root!=null);
                    if(source!=null) StartCoroutine(HealingRelay(source.root.position+Vector3.up*1.25f,point));
                }
            }
        }
        return restored;
    }

    private IEnumerator HealingRelay(Vector3 from,Vector3 to)
    {
        var root=new GameObject("Healing current relay");
        var material=CreateVfxMaterial();
        material.color=new Color(.43f,1f,.78f);
        var motes=new Transform[5];
        for(int i=0;i<motes.Length;i++)
        {
            var mote=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            mote.transform.SetParent(root.transform,false);
            var collider=mote.GetComponent<Collider>();
            if(collider!=null) Destroy(collider);
            mote.GetComponent<Renderer>().sharedMaterial=material;
            motes[i]=mote.transform;
        }
        float elapsed=0f;
        const float duration=.48f;
        while(elapsed<duration && root!=null)
        {
            elapsed+=Time.deltaTime;
            for(int i=0;i<motes.Length;i++)
            {
                float t=Mathf.Clamp01(elapsed/duration*1.45f-i*.11f);
                motes[i].position=Vector3.Lerp(from,to,t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*(.48f+i*.07f));
                motes[i].localScale=Vector3.one*Mathf.Max(.001f,.11f*Mathf.Sin(t*Mathf.PI));
            }
            yield return null;
        }
        if(root!=null) Destroy(root);
        if(material!=null) Destroy(material);
    }

    private GameObject SpawnHealingSpiral(Vector3 center,bool animate=true)
    {
        // Rising motes trace two opposing helices around the healed ally.
        var root=new GameObject("Healing current");
        root.transform.position=center;
        var motes=new Transform[10];
        var material=CreateVfxMaterial();
        material.color=new Color(.43f,1f,.74f);
        // The shared material also drives the ribbons around the rising pearls.
        var ribbons=new LineRenderer[2];
        for(int strand=0;strand<ribbons.Length;strand++)
        {
            var ribbonObject=new GameObject("Healing ribbon");
            ribbonObject.transform.SetParent(root.transform,false);
            var ribbon=ribbonObject.AddComponent<LineRenderer>();
            ribbons[strand]=ribbon;
            ribbon.useWorldSpace=false; ribbon.positionCount=33;
            ribbon.widthMultiplier=.042f; ribbon.numCapVertices=3;
            ribbon.material=material;
            ribbon.startColor=new Color(.65f,1f,.78f,.92f);
            ribbon.endColor=new Color(.25f,.9f,.70f,.12f);
            for(int j=0;j<33;j++)
            {
                float t=j/32f, angle=t*Mathf.PI*2.5f+strand*Mathf.PI;
                float radius=.65f*(1f-t*.38f);
                ribbon.SetPosition(j,new Vector3(Mathf.Cos(angle)*radius,t*1.65f,Mathf.Sin(angle)*radius));
            }
        }
        for(int i=0;i<motes.Length;i++)
        {
            var mote=GameObject.CreatePrimitive(PrimitiveType.Sphere);
            mote.name="Healing pearl";
            mote.transform.SetParent(root.transform,false);
            var collider=mote.GetComponent<Collider>();
            if(collider!=null) Destroy(collider);
            mote.GetComponent<Renderer>().sharedMaterial=material;
            motes[i]=mote.transform;
        }
        ApplyHealingSpiralPose(motes,.45f);
        if(animate) StartCoroutine(AnimateHealingSpiral(root,motes,ribbons,material));
        return root;
    }

    private static void ApplyHealingSpiralPose(Transform[] motes,float t)
    {
        for(int i=0;i<motes.Length;i++)
        {
            if(motes[i]==null) continue;
            float phase=Mathf.Clamp01(t*1.35f-(i/2)*.07f);
            float angle=phase*Mathf.PI*2.5f+(i%2)*Mathf.PI;
            float radius=.65f*(1f-phase*.38f);
            motes[i].localPosition=new Vector3(Mathf.Cos(angle)*radius,phase*1.65f,Mathf.Sin(angle)*radius);
            float size=.15f*Mathf.Sin(phase*Mathf.PI);
            motes[i].localScale=Vector3.one*Mathf.Max(.001f,size);
        }
    }

    private IEnumerator AnimateHealingSpiral(GameObject root,Transform[] motes,LineRenderer[] ribbons,Material material)
    {
        float elapsed=0f;
        const float duration=1.2f;
        while(root!=null && elapsed<duration)
        {
            elapsed+=Time.deltaTime;
            float t=Mathf.Clamp01(elapsed/duration);
            ApplyHealingSpiralPose(motes,t);
            foreach(var ribbon in ribbons)
            {
                ribbon.transform.localRotation=Quaternion.Euler(0f,t*210f,0f);
                float reveal=Mathf.Sin(Mathf.Clamp01(t)*Mathf.PI);
                ribbon.widthMultiplier=.045f*reveal;
            }
            yield return null;
        }
        if(root!=null) Destroy(root);
        if(material!=null) Destroy(material);
    }

    private void PlayTeamSupportEffect(int casterId,Color tint,bool shield)
    {
        foreach(int id in crew)
        {
            if(heroHp.ContainsKey(id) && heroHp[id]>0)
            {
                VisualActor actor=actors.FirstOrDefault(x=>x.id==id && !x.enemy);
                if(actor!=null && actor.root!=null)
                {
                    Vector3 point=actor.root.position+Vector3.up*(actor.billboard?1.05f:.95f);
                    SpawnGroundRipple(point,tint,shield?1.65f:1.28f);
                    SpawnOrbitHalo(point,tint,shield?1.48f:1.38f);
                    SpawnOrbitHalo(point+Vector3.up*.24f,Color.Lerp(tint,Color.white,.24f),shield?1.08f:1.02f);
                    SpawnImpactBurst(point+Vector3.up*.28f,tint,shield?20:26,shield?1.15f:1.10f);
                }
            }
        }
        VisualActor caster=actors.FirstOrDefault(x=>x.id==casterId && !x.enemy);
        if(caster!=null && caster.root!=null) SpawnGroundRipple(caster.root.position+Vector3.up*.12f,Color.white,shield?1.8f:1.2f);
    }

    private void PlayNemiChartEffect(int heroId)
    {
        VisualActor caster=actors.FirstOrDefault(x=>x.id==heroId && !x.enemy);
        if(caster==null || caster.root==null) return;
        var chart=new GameObject("Canto de Ressaca - charting current");
        chart.transform.SetParent(caster.root,false);
        chart.transform.localPosition=Vector3.up*1.18f;
        Color tide=new Color(.43f,.91f,.86f);
        var outer=CreateTorus("Meridian ring - outer",chart.transform,Vector3.zero,.72f,.026f,56,tide,.88f,true);
        var inner=CreateTorus("Meridian ring - inner",chart.transform,Vector3.zero,.49f,.018f,48,new Color(.88f,.83f,.60f),.84f,true);
        outer.transform.localRotation=Quaternion.Euler(0,0,8f);
        inner.transform.localRotation=Quaternion.Euler(0,0,-28f);
        AddWorldGlow(outer.GetComponent<Renderer>(),new Color(.18f,.76f,.71f));
        AddWorldGlow(inner.GetComponent<Renderer>(),new Color(.68f,.50f,.24f));
        var pearls=new Transform[4];
        for(int i=0;i<pearls.Length;i++)
        {
            var pearl=Primitive(PrimitiveType.Sphere,"Current pearl - "+(i+1),chart.transform,Vector3.zero,new Vector3(.105f,.105f,.105f),new Color(.72f,1f,.91f),.94f);
            AddWorldGlow(pearl.GetComponent<Renderer>(),new Color(.25f,.86f,.72f));
            pearls[i]=pearl.transform;
        }
        StartCoroutine(AnimateNemiChart(chart.transform,outer.transform,inner.transform,pearls));
    }

    private IEnumerator AnimateNemiChart(Transform chart,Transform outer,Transform inner,Transform[] pearls)
    {
        const float duration=1.45f;
        float elapsed=0f;
        while(elapsed<duration && chart!=null)
        {
            elapsed+=Time.deltaTime;
            float t=Mathf.Clamp01(elapsed/duration);
            float reveal=Mathf.SmoothStep(0f,.38f,t);
            chart.localScale=Vector3.one*(.35f+.82f*reveal)*(1f-.18f*t);
            if(outer!=null) outer.Rotate(0f,0f,118f*Time.deltaTime,Space.Self);
            if(inner!=null) inner.Rotate(0f,0f,-166f*Time.deltaTime,Space.Self);
            for(int i=0;i<pearls.Length;i++)
            {
                if(pearls[i]==null) continue;
                float angle=Time.time*2.7f+i*Mathf.PI*.5f;
                float radius=.72f+Mathf.Sin(Time.time*3f+i)*.055f;
                pearls[i].localPosition=new Vector3(Mathf.Cos(angle)*radius,Mathf.Sin(angle)*radius,.035f);
            }
            yield return null;
        }
        if(chart!=null)
        {
            foreach(Renderer renderer in chart.GetComponentsInChildren<Renderer>(true))
                if(renderer.sharedMaterial!=null) Destroy(renderer.sharedMaterial);
            Destroy(chart.gameObject);
        }
    }

    private void SyncWardVisual(int heroId)
    {
        bool hasWard=wardPoints.ContainsKey(heroId) && wardPoints[heroId]>0;
        bool alive=heroHp.ContainsKey(heroId) && heroHp[heroId]>0;
        if(!hasWard || !alive){wardSources.Remove(heroId);ClearWardVisual(heroId);return;}
        if(page!=Page.Expedition){ClearWardVisual(heroId);return;}
        GameObject existing;
        if(wardVisuals.TryGetValue(heroId,out existing) && existing!=null) return;
        VisualActor actor=actors.FirstOrDefault(x=>x.id==heroId && !x.enemy);
        if(actor==null || actor.root==null) return;
        var root=new GameObject("Persistent shell ward - "+Roster[heroId].name);
        root.transform.SetParent(actor.root,false);root.transform.localPosition=Vector3.zero;root.transform.localRotation=Quaternion.identity;
        Color wardColor=new Color(.48f,.83f,.98f);
        var outer=CreateTorus("Ward orbit - outer",root.transform,new Vector3(0,1.28f,.12f),.76f,.038f,48,wardColor,.88f,true);
        var inner=CreateTorus("Ward orbit - inner",root.transform,new Vector3(0,1.28f,.15f),.62f,.027f,48,new Color(.77f,.94f,1f),.82f,true);
        inner.transform.localRotation=Quaternion.Euler(0,0,38f);
        // Small pearls mark the protective field's circumference.
        for(int i=0;i<6;i++)
        {
            float angle=i*Mathf.PI/3f;
            var pearl=Primitive(PrimitiveType.Sphere,"Ward pearl",outer.transform,
                new Vector3(Mathf.Cos(angle)*.76f,Mathf.Sin(angle)*.76f,0f),
                new Vector3(.065f,.065f,.065f),Color.Lerp(wardColor,Color.white,.45f),.88f);
            var collider=pearl.GetComponent<Collider>();
            if(collider!=null) Destroy(collider);
            AddWorldGlow(pearl.GetComponent<Renderer>(),wardColor);
        }
        wardVisuals[heroId]=root;
        if(Application.isPlaying) StartCoroutine(AnimateWardVisual(heroId,root.transform,outer.transform,inner.transform));
    }

    private void ClearWardVisual(int heroId)
    {
        GameObject visual;
        if(!wardVisuals.TryGetValue(heroId,out visual)) return;
        wardVisuals.Remove(heroId);
        if(visual==null) return;
        foreach(Renderer renderer in visual.GetComponentsInChildren<Renderer>(true))
            if(renderer.sharedMaterial!=null) Destroy(renderer.sharedMaterial);
        Destroy(visual);
    }

    private IEnumerator AnimateWardVisual(int heroId,Transform root,Transform outer,Transform inner)
    {
        float elapsed=0f;
        while(root!=null && wardPoints.ContainsKey(heroId) && wardPoints[heroId]>0 && heroHp.ContainsKey(heroId) && heroHp[heroId]>0 && page==Page.Expedition)
        {
            elapsed+=Time.deltaTime;
            float pulse=1f+Mathf.Sin(elapsed*2.8f)*.035f;
            root.localScale=Vector3.one*pulse;
            if(outer!=null) outer.localRotation=Quaternion.Euler(0,0,elapsed*27f);
            if(inner!=null) inner.localRotation=Quaternion.Euler(0,0,38f-elapsed*43f);
            yield return null;
        }
        if(root!=null) ClearWardVisual(heroId);
    }

    private void SpawnImpactBurst(Vector3 position,Color tint,int count,float size)
    {
        count=NacarRenderBudget.BurstCount(count,Application.isMobilePlatform,batteryRendering);
        if(count==0) return;
        var effect=new GameObject("Nacre motes"); effect.transform.position=position;
        var particles=effect.AddComponent<ParticleSystem>();
        var main=particles.main; main.duration=.62f; main.loop=false; main.playOnAwake=false;
        main.startLifetime=new ParticleSystem.MinMaxCurve(.72f,1.45f);
        main.startSpeed=new ParticleSystem.MinMaxCurve(.9f*size,2.7f*size);
        main.startSize=new ParticleSystem.MinMaxCurve(.065f*size,.15f*size);
        main.startColor=Color.white; main.gravityModifier=-.16f; main.maxParticles=count;
        main.simulationSpace=ParticleSystemSimulationSpace.World;
        var emission=particles.emission; emission.rateOverTime=0f;
        emission.SetBursts(new[]{new ParticleSystem.Burst(0f,(short)count)});
        var shape=particles.shape; shape.shapeType=ParticleSystemShapeType.Sphere; shape.radius=.15f;
        shape.randomDirectionAmount=.85f;
        var colorOverLife=particles.colorOverLifetime; colorOverLife.enabled=true;
        Gradient particleGradient=new Gradient();
        particleGradient.SetKeys(new[]{new GradientColorKey(Color.white,0f),new GradientColorKey(tint,.38f),new GradientColorKey(tint,1f)},new[]{new GradientAlphaKey(.98f,0f),new GradientAlphaKey(.82f,.38f),new GradientAlphaKey(0f,1f)});
        colorOverLife.color=particleGradient;
        var sizeOverLife=particles.sizeOverLifetime; sizeOverLife.enabled=true;
        sizeOverLife.size=new ParticleSystem.MinMaxCurve(1f,new AnimationCurve(new Keyframe(0f,.55f),new Keyframe(.22f,1f),new Keyframe(1f,0f)));
        var renderer=particles.GetComponent<ParticleSystemRenderer>(); renderer.renderMode=ParticleSystemRenderMode.Billboard;
        Material particleMaterial=CreateVfxMaterial(); renderer.material=particleMaterial;
        particles.Play(); Destroy(effect,3f); Destroy(particleMaterial,3f);
    }

    private void SpawnGroundRipple(Vector3 position,Color tint,float scale)
    {
        var rippleObject=new GameObject("Current ripple"); rippleObject.transform.position=new Vector3(position.x,.115f,position.z);
        var ripple=rippleObject.AddComponent<LineRenderer>(); ripple.useWorldSpace=false; ripple.loop=true; ripple.positionCount=49;
        ripple.alignment=LineAlignment.View; ripple.widthMultiplier=.065f; ripple.numCapVertices=2;
        for(int i=0;i<ripple.positionCount;i++){float angle=i/(float)(ripple.positionCount-1)*Mathf.PI*2f;ripple.SetPosition(i,new Vector3(Mathf.Cos(angle)*.5f,0f,Mathf.Sin(angle)*.5f));}
        Material material=CreateVfxMaterial(); ripple.material=material;
        float elapsed=0f; StartCoroutine(AnimateGroundRipple(rippleObject,ripple,material,tint,scale,elapsed));
    }

    private void SpawnOrbitHalo(Vector3 position,Color tint,float scale)
    {
        var root=new GameObject("Orbiting current halo");
        root.transform.position=position;
        if(gameCamera!=null) root.transform.rotation=Quaternion.LookRotation(-gameCamera.transform.forward,Vector3.up);
        var halo=root.AddComponent<LineRenderer>();
        halo.useWorldSpace=false; halo.loop=true; halo.positionCount=57; halo.alignment=LineAlignment.TransformZ;
        halo.widthMultiplier=.082f; halo.numCapVertices=4;
        var innerObject=new GameObject("Inner orbit");innerObject.transform.SetParent(root.transform,false);innerObject.transform.localPosition=Vector3.forward*.012f;
        var inner=innerObject.AddComponent<LineRenderer>();
        inner.useWorldSpace=false;inner.loop=true;inner.positionCount=49;inner.alignment=LineAlignment.TransformZ;
        inner.widthMultiplier=.045f;inner.numCapVertices=3;
        for(int i=0;i<halo.positionCount;i++)
        {
            float angle=i/(float)(halo.positionCount-1)*Mathf.PI*2f;
            halo.SetPosition(i,new Vector3(Mathf.Cos(angle)*.48f,Mathf.Sin(angle)*.48f,0f));
        }
        for(int i=0;i<inner.positionCount;i++)
        {
            float angle=i/(float)(inner.positionCount-1)*Mathf.PI*2f;
            inner.SetPosition(i,new Vector3(Mathf.Cos(angle)*.31f,Mathf.Sin(angle)*.31f,0f));
        }
        Material material=CreateVfxMaterial(); halo.material=material;
        Material innerMaterial=CreateVfxMaterial();inner.material=innerMaterial;
        StartCoroutine(AnimateOrbitHalo(root,halo,inner,material,innerMaterial,tint,scale));
    }

    private IEnumerator AnimateOrbitHalo(GameObject root,LineRenderer halo,LineRenderer inner,Material material,Material innerMaterial,Color tint,float scale)
    {
        const float duration=2.25f; float elapsed=0f;
        while(elapsed<duration && root!=null)
        {
            elapsed+=Time.deltaTime; float t=Mathf.Clamp01(elapsed/duration);
            float pulse=.92f+Mathf.Sin(t*Mathf.PI*4f)*.08f;
            root.transform.localScale=Vector3.one*Mathf.Lerp(.88f,scale,t)*pulse;
            root.transform.Rotate(Vector3.forward,92f*Time.deltaTime,Space.Self);
            if(inner!=null) inner.transform.localRotation=Quaternion.Euler(0,0,-elapsed*118f);
            Color color=Color.Lerp(Color.white,tint,.30f); color.a=Mathf.Lerp(.98f,.22f,t);
            halo.startColor=color; halo.endColor=color;
            halo.widthMultiplier=.088f*(1f-t*.38f);
            if(inner!=null){Color innerColor=Color.Lerp(tint,Color.white,.45f);innerColor.a=Mathf.Lerp(.86f,.12f,t);inner.startColor=innerColor;inner.endColor=innerColor;inner.widthMultiplier=.05f*(1f-t*.42f);}
            yield return null;
        }
        if(root!=null) Destroy(root); if(material!=null) Destroy(material);if(innerMaterial!=null)Destroy(innerMaterial);
    }

    private IEnumerator AnimateGroundRipple(GameObject root,LineRenderer ripple,Material material,Color tint,float scale,float elapsed)
    {
        const float duration=1.8f;
        while(elapsed<duration && root!=null)
        {
            elapsed+=Time.deltaTime; float t=Mathf.Clamp01(elapsed/duration);
            float radius=Mathf.Lerp(.18f,scale*1.15f,t);
            root.transform.localScale=new Vector3(radius,1f,radius);
            Color color=tint; color.a=.96f*(1f-t);
            ripple.startColor=color; ripple.endColor=color;
            ripple.widthMultiplier=.072f*(1f-t*.55f);
            yield return null;
        }
        if(root!=null) Destroy(root); if(material!=null) Destroy(material);
    }

    private Material CreateVfxMaterial()
    {
        Shader shader=Shader.Find("Particles/Standard Unlit");
        if(shader==null) shader=Shader.Find("Sprites/Default");
        if(shader==null) shader=Shader.Find("Legacy Shaders/Particles/Additive");
        return new Material(shader);
    }

    private void ClearBattleFocus()
    {
        if(cameraFocusRoutine!=null) { StopCoroutine(cameraFocusRoutine); cameraFocusRoutine=null; }
        if(gameCamera!=null)
        {
            var grade=gameCamera.GetComponent<NacarBattleGrade>();
            if(grade!=null) grade.SetFocus(10f,0f);
        }
    }

    private void TriggerBattleFocus(Vector3 point)
    {
        if(gameCamera==null || page!=Page.Expedition || reducedCameraMotion || batteryRendering || !battleColorEnabled) return;
        var grade=gameCamera.GetComponent<NacarBattleGrade>();
        if(grade==null || !grade.enabled || !SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Depth)) return;
        ClearBattleFocus();
        float distance=Vector3.Dot(point-gameCamera.transform.position,gameCamera.transform.forward);
        if(distance<=.1f) return;
        cameraFocusRoutine=StartCoroutine(AnimateBattleFocus(grade,distance));
    }

    private IEnumerator AnimateBattleFocus(NacarBattleGrade grade,float distance)
    {
        float elapsed=0f;
        const float duration=.65f;
        while(elapsed<duration && grade!=null && grade.enabled && !reducedCameraMotion && !batteryRendering)
        {
            elapsed+=Time.deltaTime;
            float t=Mathf.Clamp01(elapsed/duration);
            grade.SetFocus(distance,Mathf.Sin(t*Mathf.PI)*.72f);
            yield return null;
        }
        if(grade!=null) grade.SetFocus(distance,0f);
        cameraFocusRoutine=null;
    }

    private void TriggerCameraShake(float strength)
    {
        if(gameCamera==null || page!=Page.Expedition || reducedCameraMotion) return;
        if(cameraShakeRoutine!=null)
        {
            StopCoroutine(cameraShakeRoutine);
            cameraImpactOffset=Vector3.zero;
        }
        cameraShakeRoutine=StartCoroutine(AnimateCameraShake(strength));
    }

    private IEnumerator AnimateCameraShake(float strength)
    {
        float elapsed=0f;
        while(elapsed<NacarCameraImpact.Duration && gameCamera!=null && !reducedCameraMotion)
        {
            elapsed+=Time.deltaTime;
            cameraImpactOffset=NacarCameraImpact.Offset(strength,elapsed);
            yield return null;
        }
        cameraImpactOffset=Vector3.zero;
        cameraShakeRoutine=null;
    }

    private void SpawnCombatNumber(Vector3 position,int amount,Color tint,bool healing=false,bool critical=false)
    {
        if(canvas==null || gameCamera==null) return;
        Vector3 screen=gameCamera.WorldToScreenPoint(position+Vector3.up*.32f);
        if(screen.z<=0f) return;
        Vector2 localPoint;
        RectTransform canvasRect=canvas.transform as RectTransform;
        if(!RectTransformUtility.ScreenPointToLocalPointInRectangle(canvasRect,new Vector2(screen.x,screen.y),null,out localPoint)) return;
        var text=MakeText(canvas.transform,healing?"Floating healing number":"Floating damage number",critical?46:38,tint,TextAnchor.MiddleCenter,FontStyle.Bold);
        if(healing) localPoint.x+=20f;
        text.text=healing?"+"+amount:critical?"CRÍT. " +amount:"−"+amount;
        text.rectTransform.sizeDelta=new Vector2(180,72);
        text.rectTransform.anchoredPosition=localPoint;
        var outline=text.gameObject.AddComponent<Outline>();
        outline.effectColor=new Color(.015f,.045f,.055f,.96f);
        outline.effectDistance=new Vector2(2.5f,-2.5f);
        var group=text.gameObject.AddComponent<CanvasGroup>();
        StartCoroutine(AnimateCombatNumber(text.rectTransform,text,group,localPoint));
    }

    private IEnumerator AnimateCombatNumber(RectTransform label,Text text,CanvasGroup group,Vector2 start)
    {
        const float duration=.82f;
        float elapsed=0f;
        while(elapsed<duration && label!=null && text!=null && group!=null)
        {
            elapsed+=Time.deltaTime;
            float t=Mathf.Clamp01(elapsed/duration);
            label.anchoredPosition=start+Vector2.up*(76f*t);
            float pop=Mathf.Sin(Mathf.Clamp01(t/.18f)*Mathf.PI);
            label.localScale=Vector3.one*(.78f+.30f*pop);
            group.alpha=1f-Mathf.SmoothStep(.35f,1f,t);
            yield return null;
        }
        if(label!=null) Destroy(label.gameObject);
    }

    private int DealHeroDamage(int target,int damage)
    {
        if(target<0 || target>=enemyHp.Length || enemyHp[target]<=0) return 0;
        int attacker=CurrentHero();
        damage=PreviewHitDamage(attacker,target,damage);
        bool critical=NacarCombatRules.IsCritical(UnityEngine.Random.value);
        if(critical) damage=CriticalFor(attacker,damage);
        if(markedEnemy==target) markedEnemy=-1;
        int applied=Mathf.Min(enemyHp[target],damage);
        performance.Damage(attacker,applied);
        enemyHp[target]=Mathf.Max(0,enemyHp[target]-damage);
        VisualActor hitActor=actors.FirstOrDefault(x=>x.id==target && x.enemy);
        if(hitActor!=null && hitActor.root!=null)
        {
            StartCoroutine(ResolveEnemyImpact(hitActor,target,attacker,applied,damage>=35,critical,enemyHp[target]<=0,battleSession));
        }
        if(enemyHp[target]<=0)
        {
            enemiesAlive=Mathf.Max(0,enemiesAlive-1);
            enemyDragTurns[target]=0; enemyFractureTurns[target]=0;
            if(markedEnemy==target) markedEnemy=-1;
            int next=NacarCombatRules.SecondStrikeTarget(target,enemyHp);
            selectedTarget=next>=0?next:target;
        }
        return applied;
    }

    private IEnumerator ResolveEnemyImpact(VisualActor actor,int target,int attacker,int damage,bool heavy,bool critical,bool fatal,int session)
    {
        yield return new WaitForSeconds(NacarStrikeMotion.ImpactDelay);
        if(!IsBattleSession(session) || actor==null || actor.root==null || !actors.Contains(actor)) yield break;
        SpawnCombatNumber(actor.root.position+Vector3.up*(actor.billboard?1.65f:1.9f),damage,
            critical?new Color(1f,.43f,.19f):new Color(1f,.83f,.48f),false,critical);
        if(fatal) BeginFall(actor,attacker);
        else if(target>=0 && target<enemyHp.Length && enemyHp[target]>0)
            StartCoroutine(ReactToHit(actor,heavy,attacker));
    }

    private int PreviewHitDamage(int attacker,int target,int damage)
    {
        if(attacker<0 || attacker>=Roster.Length || target<0 || target>=enemyHp.Length) return 0;
        int hit=NacarCombatRules.HitDamage(damage,Roster[attacker].affinity,EnemyAffinity(target),
            enemyFractureTurns[target]>0,markedEnemy==target);
        return NacarPassiveRules.Outgoing(Roster[attacker].passive,hit,heroHp[attacker],HeroMaxHp(attacker),
            enemyHp[target],GetWaveEnemyHealth(campaignWave)[target],enemyFractureTurns[target]>0);
    }

    private int CriticalFor(int attacker,int damage)
    {
        return Roster[attacker].passive=="critical"?NacarPassiveRules.CriticalDamage("critical",damage):NacarCombatRules.CriticalDamage(damage);
    }

    private string PreviewHitRange(int attacker,int target,int damage)
    {
        int normal=PreviewHitDamage(attacker,target,damage);
        return normal+"–"+CriticalFor(attacker,normal);
    }

    private string TacticalReadout(int heroId,int target)
    {
        Hero hero=Roster[heroId];
        if(hero.role==Role.Tecela) return "\nCURA  "+(20+(skillRanks[heroId]-1)*3)+" / EQUIPE";
        if(hero.role==Role.Guardiao) return "\nBARREIRA  "+NacarPassiveRules.Ward(hero.passive,18+(skillRanks[heroId]-1)*3);
        float multiplier=hero.role==Role.Vanguarda?1.35f:1.15f;
        string effect=hero.role==Role.Vanguarda?" · RUP. 2":" · −22 RITMO";
        return "\n"+PreviewHitRange(heroId,target,Mathf.RoundToInt(HeroAttack(heroId)*multiplier))+effect;
    }

    private string SkillDamageReadout(int heroId,int target)
    {
        if(target<0 || target>=enemyHp.Length || enemyHp[target]<=0) return "";
        Hero hero=Roster[heroId];
        int rank=skillRanks[heroId];
        if(hero.role==Role.Guardiao) return "\nBARREIRA  "+NacarPassiveRules.Ward(hero.passive,24+(rank-1)*6+hero.barrierBonus)+
            (hero.skillProfile=="salt-ward"?" · −1 REC.":"");
        if(hero.skillProfile=="revive-heal" && !revivalUsed && crew.Any(id=>heroHp[id]<=0))
            return "\nREANIMAR  "+(20+(rank-1)*2.5f).ToString("0.#")+"% · DISPONÍVEL";
        if(hero.skillProfile=="heal-single" || (hero.role==Role.Tecela && hero.skillProfile!="heal-team" && hero.skillProfile!="relay-heal"))
            return "\nCURA  "+(38+(rank-1)*5);
        if(hero.skillProfile=="heal-team") return "\nCURA  "+(26+(rank-1)*5)+" / EQUIPE";
        if(hero.skillProfile=="relay-heal") return "\nCURA  "+(18+(rank-1)*4)+" / EQUIPE · +24 RITMO";
        int raw=Mathf.RoundToInt(Mathf.Max(8,HeroAttack(heroId)+(skillRanks[heroId]-1)*2)*SkillDamageMultiplier(hero));
        int first=PreviewHitDamage(heroId,target,raw);
        if(hero.skillProfile=="double-strike")
        {
            int[] remaining=(int[])enemyHp.Clone();
            remaining[target]=Mathf.Max(0,remaining[target]-first);
            int next=NacarCombatRules.SecondStrikeTarget(target,remaining);
            if(next<0) return "\n"+first+" DANO";
            bool marked=markedEnemy==next && next!=target;
            int second=NacarCombatRules.HitDamage(raw,hero.affinity,EnemyAffinity(next),
                enemyFractureTurns[next]>0,marked);
            int remainingHealth=next==target?remaining[next]:enemyHp[next];
            second=NacarPassiveRules.Outgoing(hero.passive,second,heroHp[heroId],HeroMaxHp(heroId),
                remainingHealth,GetWaveEnemyHealth(campaignWave)[next],enemyFractureTurns[next]>0);
            return "\n"+first+"–"+CriticalFor(heroId,first)+" + "+second+"–"+CriticalFor(heroId,second);
        }
        if(hero.skillProfile=="sweep") return "\n"+first+"–"+CriticalFor(heroId,first)+" / ALVO";
        string effect=hero.skillProfile=="fracture-strike"?" · RUP. 2":hero.skillProfile=="mark-strike"?" · MARCA":
            hero.skillProfile=="drag-strike"?" · −28 RITMO":hero.skillProfile=="resonance-strike"?" · +18 RITMO EQUIPE":
            hero.skillProfile=="tempo-strike"?" · +"+(20+(rank-1)*3)+" RITMO":
            hero.skillProfile=="ward-strike"?" · BARREIRA "+NacarPassiveRules.Ward(hero.passive,16+(rank-1)*4):
            hero.skillProfile=="recoil-strike"?" · DRENO "+Mathf.RoundToInt(28+(rank-1)*2.5f)+"%":"";
        return "\n"+first+"–"+CriticalFor(heroId,first)+" DANO"+effect;
    }

    private Vector3 ActorStrikeDirection(VisualActor actor,int targetId=-1)
    {
        VisualActor target=actors.FirstOrDefault(item=>item.enemy!=actor.enemy && item.id==targetId && item.root!=null && item.root.gameObject.activeInHierarchy);
        if(target==null)
            target=actors.Where(item=>item.enemy!=actor.enemy && item.root!=null && item.root.gameObject.activeInHierarchy)
                .OrderBy(item=>(item.home-actor.home).sqrMagnitude).FirstOrDefault();
        return NacarStrikeMotion.GroundDirection(actor.home,target==null?actor.home:target.home,actor.enemy);
    }

    private void BeginFall(VisualActor actor,int attacker)
    {
        if(actor==null || actor.root==null || actor.fallStarted>=0f) return;
        actor.fallDirection=-ActorStrikeDirection(actor,attacker);
        actor.fallStarted=Time.time;
        actor.motionSequence++;
        actor.attackWeight=0f;
        actor.motionOffset=Vector3.zero;
        actor.impactWeight=0f;
    }

    private IEnumerator LungeActor(int id,bool enemy,int targetId=-1,NacarAttackPose.Style style=NacarAttackPose.Style.Strike)
    {
        VisualActor actor=actors.FirstOrDefault(x=>x.id==id && x.enemy==enemy);
        if(actor==null || actor.root==null) yield break;
        int sequence=++actor.motionSequence;
        actor.impactWeight=0f;
        Vector3 direction=ActorStrikeDirection(actor,targetId);
        actor.attackDirection=direction;
        actor.attackStyle=style;
        Vector3 start=actor.motionOffset;
        float elapsed=0f;
        while(elapsed<NacarAttackPose.Duration && actor.root!=null && sequence==actor.motionSequence)
        {
            elapsed+=Time.deltaTime;
            actor.attackWeight=NacarAttackPose.Weight(elapsed/NacarAttackPose.Duration);
            actor.motionOffset=NacarAttackPose.Motion(elapsed,start,direction);
            yield return null;
        }
        if(sequence==actor.motionSequence) { actor.motionOffset=Vector3.zero; actor.attackWeight=0f; }
    }

    private IEnumerator ReactToHit(VisualActor actor,bool heavy,int attacker=-1)
    {
        if(actor==null || actor.root==null) yield break;
        int sequence=++actor.motionSequence;
        actor.attackWeight=0f;
        actor.heavyImpact=heavy;
        actor.impactWeight=0f;
        Vector3 start=actor.motionOffset;
        actor.impactDirection=ActorStrikeDirection(actor,attacker);
        Vector3 recoil=-actor.impactDirection*(heavy?.25f:.14f);
        float elapsed=0f;
        const float duration=.24f;
        while(elapsed<duration && actor.root!=null && sequence==actor.motionSequence)
        {
            elapsed+=Time.deltaTime;
            float t=Mathf.Clamp01(elapsed/duration);
            actor.impactWeight=NacarImpactPose.Weight(t);
            actor.motionOffset=t<.25f?Vector3.Lerp(start,recoil,t*4f):Vector3.Lerp(recoil,Vector3.zero,Mathf.SmoothStep(0,1,(t-.25f)/.75f));
            yield return null;
        }
        if(sequence==actor.motionSequence) { actor.motionOffset=Vector3.zero; actor.impactWeight=0f; }
    }

    private void SetEnemyVisible(int id,bool visible)
    {
        VisualActor actor=actors.FirstOrDefault(x=>x.id==id && x.enemy);
        if(actor!=null && actor.root!=null) actor.root.gameObject.SetActive(visible);
    }

    private void AdvanceTurn()
    {
        NacarCombatRules.RecordHistory(combatHistory,"Onda "+campaignWave+" · Rodada "+round+"  |  "+notice);
        if(activeTurnActor<0 && activeTurnActor!=int.MinValue)
        {
            int enemy=-activeTurnActor-1;
            if(enemy>=0 && enemy<enemyDragTurns.Length)
            {
                enemyDragTurns[enemy]=NacarCombatRules.TickCooldown(enemyDragTurns[enemy]);
                enemyFractureTurns[enemy]=NacarCombatRules.TickCooldown(enemyFractureTurns[enemy]);
            }
        }
        if(activeTurnActor!=int.MinValue) actorsThisRound.Add(activeTurnActor);
        if(enemiesAlive<=0){StartCoroutine(CompleteCurrentWave());return;}
        if(crew.All(id=>!heroHp.ContainsKey(id) || heroHp[id]<=0))
        {
            PlaySfx("combat-defeat-v01");
            defeatRound=round; defeatWave=campaignWave;
            EndBattleSession();
            defeatPending=true;
            notice="";
            foreach(int id in crew) heroHp[id]=HeroMaxHp(id)/2;
            // Commit the cleared checkpoint with the retreat. Otherwise the
            // progress snapshot can still contain the last living turn and
            // restore it if the app closes on the defeat screen.
            SaveGame();
            RenderPage();
            return;
        }
        var living=crew.Where(id=>heroHp.ContainsKey(id) && heroHp[id]>0)
            .Concat(Enumerable.Range(0,enemyHp.Length).Where(i=>enemyHp[i]>0).Select(i=>-i-1)).ToArray();
        if(living.Length>0 && living.All(actorsThisRound.Contains))
        {
            round++;
            actorsThisRound.Clear();
        }
        PrepareRoundTurnOrder();
        enemyPhase=activeTurnActor<0;
        SaveBattleCheckpoint();
        if(enemyPhase)
        {
            notice="A maré inimiga toma a iniciativa.";
            RenderPage();
            StartCoroutine(EnemyTurn(-activeTurnActor-1));
        }
        else
        {
            notice="Ritmo da Corrente: "+Roster[activeTurnActor].name+" alcança o próximo turno.";
            RenderPage();
            QueueAutoBattleAction();
        }
    }

    private int[] GetWaveEnemyHealth(int wave)
    {
        int[][] baseHealth={new[]{120,135,0},new[]{148,162,112},new[]{192,218,126}};
        int index=Mathf.Clamp(wave-1,0,baseHealth.Length-1);
        var profile=WaveProfile(wave);
        return baseHealth[index].Select((h,slot)=>slot==2 && !NacarRouteRules.Reinforcement((CombatRoute-1)%StagesPerRegion,wave)?0:
            NacarCombatRules.ScaleHealth(h,CombatStage,CurrentRouteCondition.health,
            (slot==2?NacarRouteRules.ReinforcementHealth(BattleRegionIndex(),(CombatRoute-1)%StagesPerRegion,wave):
            profile==null?1f:slot==0?profile.firstHealth:profile.secondHealth)*(huntActive?NacarExpeditionRules.Health(huntTier):NacarCampaignDifficulty.Health(campaignDifficulty)))).ToArray();
    }

    private IEnumerator CompleteCurrentWave()
    {
        int session=battleSession;
        enemyPhase=true;
        yield return new WaitForSeconds(NacarStrikeMotion.ImpactDelay+NacarFallMotion.Duration);
        if(!IsBattleSession(session)) yield break;
        while(page==Page.Settings) yield return null;
        if(!IsBattleSession(session)) yield break;
        enemyPhase=false;
        if(campaignWave>=3){WinBattle();yield break;}
        PlaySfx("combat-wave-arrival-v01");

        // RAID advances the battle camera as the next enemy round is revealed.
        // Keep the team moving through one continuous environment instead of
        // respawning every wave on the same patch of floor.
        if(cameraShakeRoutine!=null)
        {
            StopCoroutine(cameraShakeRoutine);
            cameraShakeRoutine=null;
            cameraImpactOffset=Vector3.zero;
        }
        CampaignRegionRecord region=CurrentBattleRegion();
        Vector3 displacement=CampaignOffset(campaignWave+1)-CampaignOffset(campaignWave);
        float travel=displacement.magnitude;
        float bend=region!=null && region.arenaAdvancesBetweenWaves && region.travelBends!=null && region.travelBends.Length==2
            ?region.travelBends[Mathf.Clamp(campaignWave-1,0,1)]:0f;
        Vector3 cameraStart=gameCamera==null?Vector3.zero:gameCamera.transform.position;
        Quaternion cameraRotation=gameCamera==null?Quaternion.identity:gameCamera.transform.rotation;
        Vector3 cameraRight=gameCamera==null?Vector3.right:gameCamera.transform.right;
        var actorStarts=actors.Where(actor=>actor.root!=null)
            .Select(actor=>new KeyValuePair<VisualActor,Vector3>(actor,actor.home)).ToList();
        int footstepLeader=actorStarts.FindIndex(pair=>!pair.Key.enemy && pair.Key.root.gameObject.activeSelf);
        int lastStep=-1;
        notice=travel>0f?"A tripulação avança pela corrente para a próxima área.":"A próxima onda se aproxima.";
        enemyPhase=true;
        RenderPage();
        float travelDuration=NacarTravelCamera.Duration(displacement.magnitude);
        float elapsed=0f;
        while(elapsed<travelDuration)
        {
            if(!IsBattleSession(session)) yield break;
            if(page==Page.Settings) { yield return null; continue; }
            elapsed+=Time.deltaTime;
            if(gameCamera!=null)
            {
                gameCamera.transform.position=reducedCameraMotion
                    ?NacarTravelCamera.ReducedPosition(cameraStart,displacement,bend,elapsed/travelDuration)
                    :NacarTravelCamera.Position(cameraStart,cameraRight,displacement,bend,elapsed/travelDuration);
                gameCamera.transform.rotation=reducedCameraMotion?cameraRotation:
                    NacarTravelCamera.Rotation(cameraRotation,displacement,bend,elapsed/travelDuration);
            }
            for(int i=0;i<actorStarts.Count;i++)
            {
                var actorStart=actorStarts[i];
                if(actorStart.Key.root==null) continue;
                if(actorStart.Key.enemy)
                {
                    // Defeated opponents leave the route before the next encounter appears.
                    if(travel>0f) actorStart.Key.root.gameObject.SetActive(false);
                    continue;
                }
                float delay=travel>0f?i*.075f:0f;
                float progress=Mathf.Clamp01((elapsed/travelDuration-delay)/(1f-delay));
                actorStart.Key.home=actorStart.Value+NacarTravelCamera.RouteOffset(displacement,bend,progress);
                actorStart.Key.travelStride=travel>0f?progress:0f;
                actorStart.Key.travelDistance=NacarTravelCamera.TravelDistance(displacement,bend,progress);
                actorStart.Key.travelHeading=NacarTravelCamera.TravelHeading(displacement,bend,progress);
                int step=Mathf.FloorToInt(actorStart.Key.travelDistance/.56f);
                if(i==footstepLeader && travel>0f && step>0 && step!=lastStep && progress<.97f)
                {
                    lastStep=step;
                    PlaySfx(TravelFootstepKey(region==null?null:region.footstepSurface));
                }
            }
            yield return null;
        }

        foreach(var actorStart in actorStarts)
        {
            if(actorStart.Key.enemy) continue;
            actorStart.Key.home=actorStart.Value+displacement;
            actorStart.Key.travelStride=0f;
            actorStart.Key.travelDistance=0f;
            actorStart.Key.travelHeading=Vector3.zero;
        }
        if(gameCamera!=null)
        {
            gameCamera.transform.position=cameraStart+displacement;
            gameCamera.transform.rotation=cameraRotation;
        }
        campaignWave++;
        for(int i=0;i<enemySkillCooldown.Length;i++) enemySkillCooldown[i]=1;
        bossAttackCharged=false;
        bossChargeActorsNeeded.Clear();
        ClearBossChargeVisual();
        enemyHp=GetWaveEnemyHealth(campaignWave);
        Array.Clear(enemyDragTurns,0,enemyDragTurns.Length); Array.Clear(enemyFractureTurns,0,enemyFractureTurns.Length);
        enemiesAlive=enemyHp.Count(h=>h>0);
        selectedTarget=0; markedEnemy=-1; round++;
        for(int slot=0;slot<NacarRouteRules.EnemySlots;slot++) combatTurnMeters.Remove(-slot-1);
        ApplyEnemyArrivalTempo();
        actorsThisRound.Clear();
        foreach(int id in crew)
            if(heroHp[id]>0) heroHp[id]=Math.Min(HeroMaxHp(id),heroHp[id]+Mathf.CeilToInt(HeroMaxHp(id)*
                NacarHuntContracts.Recovery(huntActive?huntContract:0)));
        PrepareRoundTurnOrder();
        ReplaceWaveEnemies();
        enemyPhase=true;
        if(enemyHp.Length>2 && enemyHp[2]>0)
        {
            yield return PresentReinforcement(session);
            if(!IsBattleSession(session)) yield break;
        }
        if(Enumerable.Range(0,enemyHp.Length).Any(i=>enemyHp[i]>0 && EnemyArchetype(i,campaignWave)==2))
        {
            enemyPhase=true;
            yield return PresentBoss(session);
            if(!IsBattleSession(session)) yield break;
        }
        var nextWave=WaveProfile(campaignWave);
        notice="Onda "+(campaignWave-1)+" superada. A tripulação se recompõe antes de "+
            (nextWave==null?"onda "+campaignWave:nextWave.name)+".";
        enemyPhase=activeTurnActor<0;
        SaveBattleCheckpoint();
        if(enemyPhase) StartCoroutine(EnemyTurn(-activeTurnActor-1));
        RenderPage();
        QueueAutoBattleAction();
    }

    private IEnumerator PresentReinforcement(int session)
    {
        VisualActor actor=actors.FirstOrDefault(a=>a.enemy && a.id==2 && a.root!=null);
        if(actor==null) yield break;
        Vector3 destination=actor.home;
        Vector3 entry=Vector3.forward*2.8f+Vector3.right*1.3f;
        if(reducedCameraMotion) yield break;
        float elapsed=0f;
        while(elapsed<.85f && IsBattleSession(session) && actor.root!=null)
        {
            if(page==Page.Settings) { yield return null; continue; }
            elapsed+=Time.deltaTime;
            float t=Mathf.Clamp01(elapsed/.85f);
            float ease=Mathf.SmoothStep(0f,1f,t);
            actor.home=destination+entry*(1f-ease);
            actor.travelStride=t;
            actor.travelDistance=entry.magnitude*ease;
            actor.travelHeading=-entry.normalized;
            yield return null;
        }
        actor.home=destination;
        actor.travelStride=0f; actor.travelDistance=0f; actor.travelHeading=Vector3.zero;
        if(actor.root!=null) actor.root.rotation=actor.baseRotation;
    }

    private IEnumerator PresentBoss(int session)
    {
        if(gameCamera==null || reducedCameraMotion) yield break;
        var boss=actors.FirstOrDefault(a=>a.enemy && a.id>=0 && a.id<enemyHp.Length &&
            enemyHp[a.id]>0 && EnemyArchetype(a.id,campaignWave)==2 && a.root!=null);
        if(boss==null) yield break;
        var renderers=boss.root.GetComponentsInChildren<Renderer>();
        Bounds bounds=new Bounds(boss.root.position+Vector3.up,Vector3.one*2f);
        if(renderers.Length>0) { bounds=renderers[0].bounds; foreach(var r in renderers) bounds.Encapsulate(r.bounds); }
        Vector3 widePosition=gameCamera.transform.position;
        Quaternion wideRotation=gameCamera.transform.rotation;
        float wideFov=gameCamera.fieldOfView;
        bool wasOrtho=gameCamera.orthographic;
        Vector3 closePosition=NacarBossPresentation.ClosePosition(bounds);
        Quaternion closeRotation=Quaternion.LookRotation(bounds.center-closePosition,Vector3.up);
        gameCamera.orthographic=false;
        PlaySfx("combat-wave-arrival-v01");
        float elapsed=0f;
        while(elapsed<NacarBossPresentation.Duration && IsBattleSession(session))
        {
            if(page==Page.Settings) { yield return null; continue; }
            if(reducedCameraMotion) break;
            elapsed+=Time.deltaTime;
            float t=Mathf.Clamp01(elapsed/NacarBossPresentation.Duration);
            float blend=t<.38f?NacarBossPresentation.Smooth(t/.38f):
                1f-NacarBossPresentation.Smooth((t-.58f)/.42f);
            gameCamera.transform.position=Vector3.Lerp(widePosition,closePosition,blend);
            gameCamera.transform.rotation=Quaternion.Slerp(wideRotation,closeRotation,blend);
            gameCamera.fieldOfView=Mathf.Lerp(wideFov,32f,blend);
            bossLetterbox=NacarBossPresentation.Letterbox(t);
            yield return null;
        }
        bossLetterbox=0f;
        if(gameCamera!=null)
        {
            gameCamera.transform.position=widePosition;
            gameCamera.transform.rotation=wideRotation;
            gameCamera.fieldOfView=wideFov;
            gameCamera.orthographic=wasOrtho;
        }
    }

    private IEnumerator EnemyTurn(int enemyIndex)
    {
        int session=battleSession;
        yield return new WaitForSeconds(.45f);
        if(!IsBattleSession(session)) yield break;
        if(enemyIndex<0 || enemyIndex>=enemyHp.Length || enemyHp[enemyIndex]<=0)
        {
            enemyPhase=false; AdvanceTurn(); yield break;
        }
        int[] alive=crew.Where(id=>heroHp.ContainsKey(id) && heroHp[id]>0).ToArray();
        if(alive.Length==0){enemyPhase=false;AdvanceTurn();yield break;}
        CampaignRegionRecord region=CurrentBattleRegion();
        var intent=EnemyIntent(enemyIndex);
        if(intent==NacarEnemyIntent.Action.Charge || intent==NacarEnemyIntent.Action.Hold || intent==NacarEnemyIntent.Action.Release)
        {
            if(intent==NacarEnemyIntent.Action.Charge)
            {
                bossAttackCharged=true;
                bossChargeActorsNeeded.Clear();
                foreach(int heroId in alive) bossChargeActorsNeeded.Add(heroId);
                ShowBossChargeVisual(enemyIndex,region);
                notice=EnemyName(enemyIndex)+" prepara "+region.bossAttackName+". "+region.bossTelegraphText+" Efeito · "+NacarBossEffects.Description(region.key)+".";
                PlaySfx("skill-current-burst-v01");
                RenderPage();
                yield return new WaitForSeconds(.65f);
                if(!IsBattleSession(session)) yield break;
                enemyPhase=false;
                AdvanceTurn();
                yield break;
            }

            foreach(int heroId in bossChargeActorsNeeded.Where(id=>!heroHp.ContainsKey(id) || heroHp[id]<=0).ToArray())
                bossChargeActorsNeeded.Remove(heroId);
            if(intent==NacarEnemyIntent.Action.Hold && bossChargeActorsNeeded.Count>0)
            {
                notice=EnemyName(enemyIndex)+" sustenta a carga; a tripulação ainda pode agir antes da descarga.";
                RenderPage();
                yield return new WaitForSeconds(.35f);
                if(!IsBattleSession(session)) yield break;
                enemyPhase=false;
                AdvanceTurn();
                yield break;
            }

            bossAttackCharged=false;
            bossChargeActorsNeeded.Clear();
            ClearBossChargeVisual();
            int totalDamage=0;
            int focus=NacarBossEffects.FocusTarget(region.key,alive,id=>wardPoints[id],id=>heroHp[id]/(float)Mathf.Max(1,HeroMaxHp(id)));
            foreach(int heroId in alive)
            {
                int bossBase=Mathf.RoundToInt(RouteEnemyDamage(region.bossDamage+Mathf.Max(0,CombatStage-1)/2)*
                    NacarHuntContracts.BossDamage(huntActive?huntContract:0));
                int bossDamageToHero=AdjustAffinityDamage(bossBase,region.enemyBossAffinity,Roster[heroId].affinity);
                bossDamageToHero=NacarBossEffects.FocusDamage(bossDamageToHero,heroId==focus);
                bossDamageToHero=GuardIncoming(heroId,bossDamageToHero);
                int barrierAbsorbed=Math.Min(wardPoints[heroId],bossDamageToHero);
                wardPoints[heroId]-=barrierAbsorbed; performance.Absorb(heroId,barrierAbsorbed);
                bossDamageToHero-=barrierAbsorbed;
                if(bossDamageToHero>0) QueueIncomingImpact(heroId,bossDamageToHero);
                heroHp[heroId]=Mathf.Max(0,heroHp[heroId]-bossDamageToHero);
                if(heroHp[heroId]>0)
                {
                    if(combatTurnMeters.TryGetValue(heroId,out float meter))
                        combatTurnMeters[heroId]=NacarBossEffects.InitiativeAfter(region.key,meter);
                    wardPoints[heroId]=NacarBossEffects.WardAfter(region.key,wardPoints[heroId]);
                    performance.TrimWard(heroId,wardPoints[heroId]);
                    skillCooldown[heroId]=NacarBossEffects.CooldownAfter(region.key,skillCooldown[heroId]);
                }
                totalDamage+=bossDamageToHero;
                SyncWardVisual(heroId);
                VisualActor hitActor=actors.FirstOrDefault(x=>x.id==heroId && !x.enemy);
                if(hitActor!=null && hitActor.root!=null)
                {
                    Vector3 impact=hitActor.root.position+Vector3.up*(hitActor.billboard?1.18f:1.35f);
                    SpawnGroundRipple(impact,BossChargeColor(region),1.08f);
                    SpawnImpactBurst(impact,BossChargeColor(region),14,1.02f);
                }
            }
            int bossMax=GetWaveEnemyHealth(campaignWave)[enemyIndex];
            enemyHp[enemyIndex]+=NacarBossEffects.Healing(region.key,bossMax,enemyHp[enemyIndex]);
            StartCoroutine(LungeActor(enemyIndex,true));
            PlaySfx("combat-shell-impact-v01");
            notice=EnemyName(enemyIndex)+" libera "+region.bossAttackName+"! "+totalDamage+" de dano após barreiras · "+NacarBossEffects.Description(region.key)+".";
            RenderPage();
            yield return new WaitForSeconds(.65f);
            if(!IsBattleSession(session)) yield break;
            enemyPhase=false;
            AdvanceTurn();
            yield break;
        }
        if(intent==NacarEnemyIntent.Action.Scout)
        {
            yield return EnemyScoutTechnique(alive,enemyIndex);
            if(!IsBattleSession(session)) yield break;
            enemyPhase=false;
            AdvanceTurn();
            yield break;
        }
        if(intent==NacarEnemyIntent.Action.Delay || intent==NacarEnemyIntent.Action.Pierce || intent==NacarEnemyIntent.Action.Sweep)
        {
            yield return EnemyRegionTechnique(alive,region,enemyIndex);
            if(!IsBattleSession(session)) yield break;
            enemyPhase=false;
            AdvanceTurn();
            yield break;
        }
        int archetype=EnemyArchetype(enemyIndex,campaignWave);
        int target=IntentTarget(intent,enemyIndex,alive);
        int damage=AdjustAffinityDamage(RouteEnemyDamage(UnityEngine.Random.Range(10,17)+(campaignWave-1)*2+
            Mathf.Max(0,CombatStage-1)+(archetype==0?2:0)),EnemyAffinity(enemyIndex),Roster[target].affinity);
        int sourceId;
        string protector=wardSources.TryGetValue(target,out sourceId) && sourceId>=0 && sourceId<Roster.Length?Roster[sourceId].name:"tripulação";
        damage=GuardIncoming(target,damage);
        int absorbed=Math.Min(wardPoints[target],damage);
        wardPoints[target]-=absorbed; performance.Absorb(target,absorbed);
        damage-=absorbed;
        if(damage>0) QueueIncomingImpact(target,damage);
        heroHp[target]=Mathf.Max(0,heroHp[target]-damage);
        SyncWardVisual(target);
        notice=absorbed>0?Roster[target].name+" é protegido pela barreira de "+protector+" ("+absorbed+" absorvido).":Roster[target].name+" sofre "+damage+" de dano.";
        PlayEnemyAttackAnimation(enemyIndex);
        StartCoroutine(LungeActor(enemyIndex,true,target));
        RenderPage();
        yield return new WaitForSeconds(.65f);
        if(!IsBattleSession(session)) yield break;
        enemyPhase=false;
        AdvanceTurn();
    }

    private IEnumerator EnemyScoutTechnique(int[] alive,int enemyIndex)
    {
        int session=battleSession;
        enemySkillCooldown[enemyIndex]=3;
        string affinity=EnemyAffinity(enemyIndex);
        int target=IntentTarget(NacarEnemyIntent.Action.Scout,enemyIndex,alive);
        if(target<0) yield break;
        int damage=AdjustAffinityDamage(RouteEnemyDamage(12+campaignWave*2+Mathf.Max(0,CombatStage-1)/3),affinity,Roster[target].affinity);
        damage=GuardIncoming(target,damage);
        int absorbed=Math.Min(wardPoints[target],damage);
        wardPoints[target]-=absorbed; performance.Absorb(target,absorbed);
        int lifeDamage=damage-absorbed;
        if(lifeDamage>0) QueueIncomingImpact(target,lifeDamage);
        heroHp[target]=Mathf.Max(0,heroHp[target]-lifeDamage);
        int key=target;
        combatTurnMeters[key]=NacarCombatRules.DelayInitiative(combatTurnMeters.ContainsKey(key)?combatTurnMeters[key]:0f,18f);
        SyncWardVisual(target);
        PlayEnemyAttackAnimation(enemyIndex);
        StartCoroutine(LungeActor(enemyIndex,true,target));
        PlaySfx("combat-initiative-v01");
        VisualActor actor=actors.FirstOrDefault(a=>a.id==target && !a.enemy);
        if(actor!=null && actor.root!=null)
        {
            Vector3 point=actor.root.position+Vector3.up*(actor.billboard?1.12f:1.25f);
            SpawnGroundRipple(point,new Color(.39f,.72f,1f),.85f);
            SpawnOrbitHalo(point,new Color(.39f,.72f,1f),.7f);
        }
        notice=EnemyName(enemyIndex)+" usa Investida Rápida em "+Roster[target].name+
            " · "+lifeDamage+" de dano e −18 no Ritmo"+(absorbed>0?" · "+absorbed+" absorvido.":".");
        RenderPage();
        yield return new WaitForSeconds(.65f);
        if(!IsBattleSession(session)) yield break;
    }

    private IEnumerator EnemyRegionTechnique(int[] alive,CampaignRegionRecord region,int enemyIndex)
    {
        int session=battleSession;
        enemySkillCooldown[enemyIndex]=3;
        Color tint=BossChargeColor(region);
        PlayEnemyAttackAnimation(enemyIndex);
        PlaySfx("skill-current-burst-v01");

        if(region.enemy0SkillType=="delay")
        {
            int target=IntentTarget(NacarEnemyIntent.Action.Delay,enemyIndex,alive);
            StartCoroutine(LungeActor(enemyIndex,true,target));
            int skillDamage=AdjustAffinityDamage(RouteEnemyDamage(region.enemy0SkillDamage+Mathf.Max(0,CombatStage-1)/3),region.enemy0Affinity,Roster[target].affinity);
            skillDamage=GuardIncoming(target,skillDamage);
            int wardAbsorbed=Math.Min(wardPoints[target],skillDamage);
            wardPoints[target]-=wardAbsorbed; performance.Absorb(target,wardAbsorbed);
            int lifeDamage=skillDamage-wardAbsorbed;
            if(lifeDamage>0) QueueIncomingImpact(target,lifeDamage);
            heroHp[target]=Mathf.Max(0,heroHp[target]-lifeDamage);
            combatTurnMeters[target]=Mathf.Max(0f,(combatTurnMeters.ContainsKey(target)?combatTurnMeters[target]:0f)-38f);
            SyncWardVisual(target);
            VisualActor hitActor=actors.FirstOrDefault(actor=>actor.id==target && !actor.enemy);
            if(hitActor!=null && hitActor.root!=null)
            {
                Vector3 point=hitActor.root.position+Vector3.up*(hitActor.billboard?1.12f:1.25f);
                SpawnGroundRipple(point,tint,1.05f);
                SpawnOrbitHalo(point,tint,.9f);
                SpawnImpactBurst(point,tint,12,.86f);
            }
            notice=region.enemy0Name+" usa "+region.enemy0SkillName+" em "+Roster[target].name+": "+lifeDamage+" de dano e −38 no Ritmo.";
        }
        else if(region.enemy0SkillType=="pierce")
        {
            int target=IntentTarget(NacarEnemyIntent.Action.Pierce,enemyIndex,alive);
            StartCoroutine(LungeActor(enemyIndex,true,target));
            int skillDamage=AdjustAffinityDamage(RouteEnemyDamage(region.enemy0SkillDamage+Mathf.Max(0,CombatStage-1)/3),region.enemy0Affinity,Roster[target].affinity);
            skillDamage=GuardIncoming(target,skillDamage);
            int wardAbsorbed=Math.Min(wardPoints[target],Mathf.CeilToInt(skillDamage*.35f));
            wardPoints[target]-=wardAbsorbed; performance.Absorb(target,wardAbsorbed);
            int lifeDamage=skillDamage-wardAbsorbed;
            if(lifeDamage>0) QueueIncomingImpact(target,lifeDamage);
            heroHp[target]=Mathf.Max(0,heroHp[target]-lifeDamage);
            SyncWardVisual(target);
            VisualActor hitActor=actors.FirstOrDefault(actor=>actor.id==target && !actor.enemy);
            if(hitActor!=null && hitActor.root!=null)
            {
                Vector3 point=hitActor.root.position+Vector3.up*(hitActor.billboard?1.12f:1.25f);
                SpawnGroundRipple(point,tint,1.12f);
                SpawnImpactBurst(point,tint,14,.9f);
            }
            notice=region.enemy0Name+" usa "+region.enemy0SkillName+": "+lifeDamage+" de dano; a técnica atravessa parte da barreira.";
        }
        else
        {
            StartCoroutine(LungeActor(enemyIndex,true));
            int totalDamage=0;
            foreach(int heroId in alive)
            {
                int skillDamage=AdjustAffinityDamage(RouteEnemyDamage(region.enemy0SkillDamage+Mathf.Max(0,CombatStage-1)/3),region.enemy0Affinity,Roster[heroId].affinity);
                skillDamage=GuardIncoming(heroId,skillDamage);
                int wardAbsorbed=Math.Min(wardPoints[heroId],skillDamage);
                wardPoints[heroId]-=wardAbsorbed; performance.Absorb(heroId,wardAbsorbed);
                int lifeDamage=skillDamage-wardAbsorbed;
                if(lifeDamage>0) QueueIncomingImpact(heroId,lifeDamage);
                heroHp[heroId]=Mathf.Max(0,heroHp[heroId]-lifeDamage);
                totalDamage+=lifeDamage;
                SyncWardVisual(heroId);
                VisualActor hitActor=actors.FirstOrDefault(actor=>actor.id==heroId && !actor.enemy);
                if(hitActor!=null && hitActor.root!=null)
                {
                    Vector3 point=hitActor.root.position+Vector3.up*(hitActor.billboard?1.12f:1.25f);
                    SpawnGroundRipple(point,tint,.88f);
                    SpawnImpactBurst(point,tint,9,.74f);
                }
            }
            notice=region.enemy0Name+" libera "+region.enemy0SkillName+" contra toda a equipe · "+totalDamage+" de dano após barreiras.";
        }

        RenderPage();
        yield return new WaitForSeconds(.65f);
        if(!IsBattleSession(session)) yield break;
    }

    private void WinBattle(bool instant=false,int batchCount=1)
    {
        // A completed encounter may only grant its rewards once.
        if(!battleStarted || victoryPending) return;
        if(!instant && journeyGuideStep==NacarJourneyGuide.Battle)
        {
            journeyGuideStep=NacarJourneyGuide.AfterVictory(journeyGuideStep);
            // Give the player an item to equip during the first guided expedition.
            if(relics.Count==0)
            {
                relics.Add(new Relic {id=0,name="Selo da Primeira Maré",rarity="Vela",slot="Selo",attack=4,
                    health=12,equippedHero=-1,detail=RelicDetail(4,12)});
            }
        }
        if(instant) performance.Reset();
        victoryBatchCount=instant?Mathf.Clamp(batchCount,1,NacarCampaignRewards.MaxInstantBatch):1;
        ClearBattleCheckpoint();
        RefreshMusicForPage();
        PlayMusicCue("music-victory-sail-v01");
        if(!huntActive)
        {
            if(campaignDifficulty==0) highestUnlockedStage=NacarCampaignRewards.UnlockNext(highestUnlockedStage,stage,CampaignStageCount);
            else difficultyProgress[campaignDifficulty]=NacarCampaignRewards.UnlockNext(difficultyProgress[campaignDifficulty],stage,CampaignStageCount);
        }
        victoryStage=CombatStage;
        victoryRounds=instant?0:round;
        int survivors=crew.Count(id=>heroHp.ContainsKey(id) && heroHp[id]>0);
        victoryStars=instant?3:NacarCampaignRewards.Stars(survivors,crew.Count);
        victoryFragments=0; victoryFragmentTarget=-1;
        if(fragmentTarget>=0 && fragmentTarget<Roster.Length && !owned.Contains(fragmentTarget))
        {
            int id=fragmentTarget, required=NacarFragmentHunt.Required(Roster[id].rarity);
            fragmentCounts.TryGetValue(id,out int before);
            int after=NacarFragmentHunt.Earn(before,required,victoryBatchCount,huntActive);
            fragmentCounts[id]=after;
            victoryFragments=after-before; victoryFragmentTarget=id;
        }
        string starKey=NacarCampaignDifficulty.StarsKey(victoryStage,campaignDifficulty);
        int previousBestStars=PlayerPrefs.GetInt(starKey,0);
        victoryStarPearls=huntActive?0:NacarCampaignRewards.NewStarPearls(victoryStars,previousBestStars);
        if(!armoryPreviewMode && !huntActive && victoryStars>previousBestStars) PlayerPrefs.SetInt(starKey,victoryStars);
        pearls+=victoryStarPearls;
        victoryPending=true;
        victoryDailyContractReward=!JourneyContractCompleteToday();
        victoryRelicId=-1;
        float reward= huntActive?1f:NacarCampaignDifficulty.Reward(campaignDifficulty);
        shells+=(huntActive?NacarHuntContracts.Shells(huntTier,huntContract):Mathf.RoundToInt(90*reward))*victoryBatchCount+(victoryDailyContractReward?60:0);
        victoryExperience.Clear();
        foreach(int id in crew)
        {
            int level=levels[id],experience=xp[id];
            victoryExperience[id]=NacarCampaignRewards.AwardExperience(ref level,ref experience,LevelCap(id),Mathf.RoundToInt(NacarCampaignRewards.Experience*reward)*victoryBatchCount);
            levels[id]=level; xp[id]=experience;
            heroHp[id]=HeroMaxHp(id);
        }
        echoCores+=(huntActive?NacarHuntContracts.Cores(huntTier,huntContract):1)*victoryBatchCount; tideMist+=victoryBatchCount; skillSeals+=victoryBatchCount+(victoryDailyContractReward?1:0);
        if(huntActive)
            if(!armoryPreviewMode) PlayerPrefs.SetInt("nacar_hunt_best_"+huntRegion,Mathf.Max(HuntBest(huntRegion),huntTier));
        if(!huntActive && campaignDifficulty==0 && NacarCampaignRewards.RelicMilestone(victoryStage,relicMilestoneStage))
        {
            Relic routeRelic=CreateRandomRelic();
            relics.Add(routeRelic);
            victoryRelicId=routeRelic.id;
            relicMilestoneStage=victoryStage;
        }
        if(victoryDailyContractReward) journeyContractClaimedDay=CurrentLocalDayStamp();
        SaveGame();
        notice="";
        page=Page.Expedition;
        SetWorldMode(!instant,instant);
        RenderPage();
    }

    private void RenderDefeat()
    {
        var veil=MakePanel(uiSafeRoot,"Expedition retreat",new Color(.012f,.022f,.027f,.90f));
        defeatRoot=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakeFramedPanel(veil.transform,"Retreat report");
        Position(card.rectTransform,new Vector2(.17f,.14f),new Vector2(.83f,.86f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var eyebrow=MakeText(card.transform,"Retreat region",14,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        eyebrow.text=BattleRegionShortName().ToUpper()+"  ·  "+(huntActive?"CAÇADA "+huntTier:"FASE "+stage.ToString("00"));
        Position(eyebrow.rectTransform,new Vector2(.06f,.84f),new Vector2(.94f,.95f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Retreat title",32,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text="TRIPULAÇÃO EM RETIRADA";
        Position(title.rectTransform,new Vector2(.05f,.68f),new Vector2(.95f,.84f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var report=MakeText(card.transform,"Retreat report details",18,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        RefreshEnergy();
        report.text="Onda alcançada  "+defeatWave+" / 3   ·   Rodada "+defeatRound+
            "\nA expedição terminou sem recompensas de vitória."+
            "\nNova tentativa: "+ExpeditionEnergyCost+" de energia  ·  Saldo "+energy+" / "+MaxEnergy;
        Position(report.rectTransform,new Vector2(.07f,.35f),new Vector2(.93f,.66f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var retry=MakeButton(card.transform,"TENTAR NOVAMENTE",new Color(.66f,.42f,.25f),Color.white,15,RetryDefeatedBattle);
        retry.interactable=energy>=ExpeditionEnergyCost;
        Position(retry.GetComponent<RectTransform>(),new Vector2(.06f,.17f),new Vector2(.48f,.32f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var change=MakeButton(card.transform,"TROCAR TRIPULAÇÃO",new Color(.13f,.29f,.30f),ink,15,()=>ChangePage(Page.Crew));
        Position(change.GetComponent<RectTransform>(),new Vector2(.52f,.17f),new Vector2(.94f,.32f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var back=MakeButton(card.transform,"VOLTAR AO BASTIÃO",new Color(.08f,.17f,.19f),gold,14,()=>ChangePage(Page.Bastion));
        Position(back.GetComponent<RectTransform>(),new Vector2(.28f,.035f),new Vector2(.72f,.15f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void RetryDefeatedBattle()
    {
        if(!defeatPending) return;
        RefreshEnergy();
        if(energy<ExpeditionEnergyCost) { RenderPage(); return; }
        defeatPending=false;
        ChangePage(Page.Expedition);
    }

    private void RenderVictory()
    {
        if(victoryRoot!=null) Destroy(victoryRoot);
        var veil=MakePanel(uiSafeRoot,"Expedition victory veil",new Color(.006f,.018f,.022f,.88f));
        victoryRoot=veil.gameObject;
        Stretch(veil.rectTransform,0,0,0,0);
        var card=MakePanel(veil.transform,"Expedition reward card",new Color(.035f,.105f,.12f,.99f));
        Position(card.rectTransform,new Vector2(.12f,.075f),new Vector2(.88f,.925f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var eyebrow=MakeText(card.transform,"Victory eyebrow",12,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        eyebrow.text=huntActive?"CAÇADAS DAS CORRENTES   /   GRAU "+huntTier:"FASE "+victoryStage.ToString("00")+"   /   "+NacarCampaignDifficulty.Names[campaignDifficulty].ToUpper();
        Position(eyebrow.rectTransform,new Vector2(.04f,.91f),new Vector2(.96f,.97f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var title=MakeText(card.transform,"Victory title",32,ink,TextAnchor.MiddleCenter,FontStyle.Bold);
        title.text=victoryBatchCount>1?"CONCLUSÕES FINALIZADAS  ·  "+victoryBatchCount:"EXPEDIÇÃO CONCLUÍDA";
        Position(title.rectTransform,new Vector2(.04f,.82f),new Vector2(.96f,.91f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var stars=MakeText(card.transform,"Victory stars",34,gold,TextAnchor.MiddleCenter,FontStyle.Bold);
        stars.supportRichText=true;
        stars.text=string.Join("  ",Enumerable.Range(0,3).Select(i=>i<victoryStars?"<color=#F3CB70>★</color>":"<color=#526667>★</color>").ToArray());
        Position(stars.rectTransform,new Vector2(.30f,.70f),new Vector2(.70f,.81f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var rating=MakeText(card.transform,"Victory rating",13,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        rating.text=victoryStars+" DE 3 ESTRELAS   ·   "+(victoryRounds==0?"CONCLUSÃO INSTANTÂNEA × "+victoryBatchCount:victoryRounds+" RODADAS   ·   "+campaignWave+" ONDAS SUPERADAS");
        Position(rating.rectTransform,new Vector2(.08f,.65f),new Vector2(.92f,.70f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var rewardsTitle=MakeText(card.transform,"Victory rewards heading",13,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
        rewardsTitle.text=victoryRelicId>=0?(victoryDailyContractReward?"RECOMPENSAS  ·  CONTRATO + RELÍQUIA":"RECOMPENSAS  ·  RELÍQUIA DE ROTA"):victoryDailyContractReward?"RECOMPENSAS  ·  CONTRATO DO DIA CONCLUÍDO":"RECOMPENSAS RECEBIDAS";
        Position(rewardsTitle.rectTransform,new Vector2(.06f,.55f),new Vector2(.94f,.62f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);

        int nextRelicMilestone=((relicMilestoneStage/3)+1)*3;
        int stagesToRelic=Mathf.Max(1,nextRelicMilestone-victoryStage);
        string milestoneValue=victoryRelicId>=0?"NOVA":stagesToRelic.ToString();
        string milestoneLabel=victoryRelicId>=0?relics[victoryRelicId].name+"\n"+relics[victoryRelicId].rarity.ToUpper()+"  ·  "+relics[victoryRelicId].slot.ToUpper():"FASES ATÉ A PRÓXIMA RELÍQUIA";
        if(!huntActive && campaignDifficulty>0) { milestoneValue=NacarCampaignDifficulty.Names[campaignDifficulty].ToUpper(); milestoneLabel="DIFICULDADE DA CAMPANHA"; }
        int baseShellReward=huntActive?NacarHuntContracts.Shells(huntTier,huntContract):Mathf.RoundToInt(90*NacarCampaignDifficulty.Reward(campaignDifficulty));
        int coreReward=huntActive?NacarHuntContracts.Cores(huntTier,huntContract):1;
        string xpReward=victoryExperience.Values.Count==0?"—":victoryExperience.Values.Distinct().Count()==1?
            "+"+victoryExperience.Values.First():"VARIÁVEL";
        string[] values={"+"+(baseShellReward*victoryBatchCount+(victoryDailyContractReward?60:0)),xpReward,"+"+(coreReward*victoryBatchCount)+" / +"+victoryBatchCount+" / +"+(victoryBatchCount+(victoryDailyContractReward?1:0)),victoryStarPearls>0?"+"+victoryStarPearls:"—",huntActive?"GRAU "+huntTier:milestoneValue};
        string[] labels={victoryDailyContractReward?"CONCHAS · +60 CONTRATO":"CONCHAS","XP POR NAVEGANTE","NÚCLEOS · BRUMA · SELOS",victoryStarPearls>0?"PÉROLAS · ESTRELAS NOVAS":"SEM ESTRELA NOVA",huntActive?"CAÇADA CONCLUÍDA":milestoneLabel};
        Color[] accents={gold,new Color(.57f,.83f,.76f),new Color(.72f,.62f,.89f),victoryStarPearls>0?gold:muted,victoryRelicId>=0?RarityColor(relics[victoryRelicId].rarity):new Color(.49f,.78f,.87f)};
        for(int i=0;i<5;i++)
        {
            float x=.045f+i*.184f;
            var reward=MakePanel(card.transform,"Reward item - "+i,new Color(.055f,.16f,.17f,.98f));
            Position(reward.rectTransform,new Vector2(x,.36f),new Vector2(x+.17f,.54f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var value=MakeText(reward.transform,"Reward value",i==2?15:18,accents[i],TextAnchor.MiddleCenter,FontStyle.Bold); value.text=values[i];
            Position(value.rectTransform,new Vector2(.03f,.45f),new Vector2(.97f,.91f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            var label=MakeText(reward.transform,"Reward label",11,muted,TextAnchor.MiddleCenter,FontStyle.Bold); label.text=labels[i];
            Position(label.rectTransform,new Vector2(.03f,.08f),new Vector2(.97f,.43f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        }
        if(victoryRounds>0)
        {
            var heading=MakeText(card.transform,"Performance heading",11,gold,TextAnchor.MiddleLeft,FontStyle.Bold);
            heading.text="DESEMPENHO  /  DANO · CURA · PROTEÇÃO";
            Position(heading.rectTransform,new Vector2(.06f,.305f),new Vector2(.94f,.35f),new Vector2(0,.5f),Vector2.zero,Vector2.zero);
            for(int i=0;i<crew.Count;i++)
            {
                int id=crew[i]; var score=performance.For(id);
                var row=MakeText(card.transform,"Navigator performance",12,ink,TextAnchor.MiddleCenter,FontStyle.Normal);
                row.text=Roster[id].name+"  ·  "+score.damage+" / "+score.healing+" / "+score.protection;
                row.resizeTextForBestFit=true; row.resizeTextMinSize=9; row.resizeTextMaxSize=12;
                Position(row.rectTransform,new Vector2(.05f+i*.30f,.255f),new Vector2(.05f+(i+1)*.30f,.305f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
            }
        }
        var xpDetail=MakeText(card.transform,"Experience per navigator",12,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        xpDetail.text=string.Join("   ·   ",crew.Where(victoryExperience.ContainsKey).Select(id=>Roster[id].name+" +"+victoryExperience[id]+" XP").ToArray());
        if(victoryFragmentTarget>=0 && victoryFragmentTarget<Roster.Length)
            xpDetail.text+="   ·   "+Roster[victoryFragmentTarget].name+" +"+victoryFragments+" FRAG.";
        xpDetail.resizeTextForBestFit=true; xpDetail.resizeTextMinSize=9; xpDetail.resizeTextMaxSize=12;
        Position(xpDetail.rectTransform,new Vector2(.05f,.22f),new Vector2(.95f,.255f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        RefreshEnergy();
        var energyStatus=MakeText(card.transform,"Victory energy status",12,muted,TextAnchor.MiddleCenter,FontStyle.Normal);
        energyStatus.text="ENERGIA  "+energy+" / "+MaxEnergy+"     ·     CADA NOVA EXPEDIÇÃO CUSTA "+ExpeditionEnergyCost+"     ·     +1 A CADA 10 MIN";
        Position(energyStatus.rectTransform,new Vector2(.05f,.18f),new Vector2(.95f,.22f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);

        string nextLabel=huntActive?(huntTier>=NacarExpeditionRules.MaxTier?"VOLTAR ÀS CAÇADAS":energy>=ExpeditionEnergyCost?"PRÓXIMO GRAU  ·  "+ExpeditionEnergyCost+" ⚡":"PRÓXIMO GRAU  ·  AGUARDE ENERGIA"):stage>=CampaignStageCount?"VOLTAR AO ATLAS":energy>=ExpeditionEnergyCost?"PRÓXIMA FASE   ·   "+ExpeditionEnergyCost+" ⚡":"PRÓXIMA FASE   ·   AGUARDE ENERGIA";
        var next=MakeButton(card.transform,nextLabel,new Color(.66f,.42f,.25f),Color.white,14,()=>ContinueVictory(true));
        Position(next.GetComponent<RectTransform>(),new Vector2(.04f,.09f),new Vector2(.49f,.17f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        string repeatLabel=energy>=ExpeditionEnergyCost?"REPETIR FASE   ·   "+ExpeditionEnergyCost+" ⚡":"REPETIR FASE   ·   AGUARDE ENERGIA";
        var repeat=MakeButton(card.transform,repeatLabel,new Color(.12f,.31f,.32f),Color.white,14,()=>ContinueVictory(false));
        Position(repeat.GetComponent<RectTransform>(),new Vector2(.51f,.09f),new Vector2(.96f,.17f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var changeCrew=MakeButton(card.transform,"TROCAR TRIPULAÇÃO",new Color(.10f,.21f,.24f),ink,13,VictoryChangeCrew);
        Position(changeCrew.GetComponent<RectTransform>(),new Vector2(.04f,.005f),new Vector2(.49f,.085f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
        var bastion=MakeButton(card.transform,"VOLTAR AO BASTIÃO",new Color(.07f,.15f,.17f),muted,13,VictoryReturnToBastion);
        Position(bastion.GetComponent<RectTransform>(),new Vector2(.51f,.005f),new Vector2(.96f,.085f),new Vector2(.5f,.5f),Vector2.zero,Vector2.zero);
    }

    private void ContinueVictory(bool advanceStage)
    {
        if(huntActive)
        {
            if(advanceStage && huntTier>=NacarExpeditionRules.MaxTier)
            {
                huntPreviewRegion=huntRegion; huntPreviewTier=huntTier; huntPreviewContract=huntContract;
                if(victoryRoot!=null){Destroy(victoryRoot);victoryRoot=null;}
                victoryPending=false; battleStarted=false; ChangePage(Page.Hunt); return;
            }
            RefreshEnergy();
            if(energy<ExpeditionEnergyCost) { notice="Energia insuficiente para outra caçada."; RenderPage(); return; }
            if(advanceStage) huntTier++;
            if(victoryRoot!=null){Destroy(victoryRoot);victoryRoot=null;}
            victoryPending=false; battleStarted=false;
            ChangePage(Page.Expedition);
            return;
        }
        if(advanceStage && stage>=CampaignStageCount)
        {
            victoryPending=false;
            if(victoryRoot!=null){Destroy(victoryRoot);victoryRoot=null;}
            battleStarted=false;
            ChangePage(Page.Campaign);
            return;
        }
        RefreshEnergy();
        if(energy<ExpeditionEnergyCost)
        {
            notice="Energia insuficiente. Aguarde a recuperação natural para iniciar outra expedição.";
            RenderPage();
            return;
        }
        if(advanceStage) stage=Mathf.Min(stage+1,DifficultyProgress(campaignDifficulty));
        SaveGame();
        victoryPending=false;
        if(victoryRoot!=null){Destroy(victoryRoot);victoryRoot=null;}
        battleStarted=false;
        ChangePage(Page.Expedition);
    }

    private void VictoryChangeCrew()
    {
        victoryPending=false;
        if(victoryRoot!=null){Destroy(victoryRoot);victoryRoot=null;}
        battleStarted=false;
        ChangePage(Page.Crew);
    }

    private void VictoryReturnToBastion()
    {
        victoryPending=false;
        if(victoryRoot!=null){Destroy(victoryRoot);victoryRoot=null;}
        battleStarted=false;
        ChangePage(Page.Bastion);
    }

    private void TrainHero(int id,int count)
    {
        if(count<1 || count>NacarTrainingRules.Available(levels[id],xp[id],LevelCap(id),shells))
        { notice="Treino indisponível para o saldo ou Rumo atual."; RenderPage(); return; }
        int level=levels[id], experience=xp[id];
        int gained=NacarTrainingRules.Apply(ref level,ref experience,LevelCap(id),shells,count);
        shells-=count*NacarTrainingRules.Cost;
        levels[id]=level; xp[id]=experience;
        RecordDailyImprovement();
        SaveGame(); notice=Roster[id].name+" recebeu "+gained+" XP em treino de rota."; RenderPage();
    }

    private void PromoteHero(int id)
    {
        int cost=ranks[id]*2, shellCost=ranks[id]*60;
        if(ranks[id]>=6){notice="Este navegante já alcançou o Rumo máximo.";RenderPage();return;}
        if(levels[id]<LevelCap(id)){notice="Leve o navegante ao nível "+LevelCap(id)+" para promover.";RenderPage();return;}
        if(echoCores<cost || shells<shellCost){notice="Recursos insuficientes: promoção requer "+cost+" Núcleos e "+shellCost+" Conchas.";RenderPage();return;}
        echoCores-=cost; shells-=shellCost; ranks[id]++; levels[id]=1; xp[id]=0; heroHp[id]=HeroMaxHp(id);
        RecordDailyImprovement();
        SaveGame(); notice=Roster[id].name+" avançou para o Rumo "+ranks[id]+"."; RenderPage();
    }

    private void AscendHero(int id)
    {
        int next=ascensions[id]+1, cost=next*70;
        if(ascensions[id]>=Math.Min(6,ranks[id])){notice="A ascensão atual exige um Rumo maior ou já está no limite.";RenderPage();return;}
        if(levels[id]<5){notice="Alcance o nível 5 para ascender.";RenderPage();return;}
        if(tideMist<next || shells<cost){notice="Ascensão requer "+next+" Brumas e "+cost+" Conchas.";RenderPage();return;}
        tideMist-=next; shells-=cost; ascensions[id]++; heroHp[id]=HeroMaxHp(id);
        RecordDailyImprovement();
        SaveGame(); notice=Roster[id].name+" ascendeu; vida e ataque aumentaram."; RenderPage();
    }

    private void ImproveSkill(int id)
    {
        int cost=skillRanks[id]*2, shellCost=skillRanks[id]*90;
        if(skillRanks[id]>=5){notice="A técnica já alcançou o grau máximo.";RenderPage();return;}
        if(skillSeals<cost || shells<shellCost){notice="Técnica requer "+cost+" Selos e "+shellCost+" Conchas.";RenderPage();return;}
        skillSeals-=cost; shells-=shellCost; skillRanks[id]++;
        RecordDailyImprovement();
        SaveGame(); notice="Técnica de "+Roster[id].name+" aprimorada para o grau "+skillRanks[id]+"."; RenderPage();
    }

    private void ToggleCrew(int id)
    {
        if(crew.Contains(id))
        {
            if(crew.Count<=1){notice="A equipe precisa manter ao menos um navegante.";RenderPage();return;}
            crew.Remove(id);
        }
        else if(crew.Count<3) crew.Add(id);
        else {crew.RemoveAt(crew.Count-1);crew.Add(id);}
        CreateHubCrewDisplay();
        SaveGame();
        if(battleStarted) CreateBattleActors();
        notice=Roster[id].name+(crew.Contains(id)?" entrou na tripulação.":" saiu da tripulação.");
        RenderPage();
    }

    private void InitializeAudio()
    {
        if(gameCamera==null) return;
        musicMix=Mathf.Clamp01(PlayerPrefs.GetFloat("nacar_music_mix",1f));
        battleColorEnabled=PlayerPrefs.GetInt("nacar_battle_color",1)!=0;
        reducedCameraMotion=PlayerPrefs.GetInt("nacar_reduced_camera_motion",0)!=0;
        sfxMix=Mathf.Clamp01(PlayerPrefs.GetFloat("nacar_sfx_mix",1f));
        if(gameCamera.GetComponent<AudioListener>()==null && FindObjectOfType<AudioListener>()==null)
            gameCamera.gameObject.AddComponent<AudioListener>();
        musicSource=gameCamera.gameObject.AddComponent<AudioSource>();
        musicSource.playOnAwake=false; musicSource.loop=true; musicSource.spatialBlend=0f; musicSource.volume=.17f*musicMix;
        fadingMusicSource=gameCamera.gameObject.AddComponent<AudioSource>();
        fadingMusicSource.playOnAwake=false; fadingMusicSource.loop=true; fadingMusicSource.spatialBlend=0f; fadingMusicSource.volume=0f;
        ambienceSource=gameCamera.gameObject.AddComponent<AudioSource>();
        ambienceSource.playOnAwake=false; ambienceSource.loop=true; ambienceSource.spatialBlend=0f; ambienceSource.volume=0f;
        fadingAmbienceSource=gameCamera.gameObject.AddComponent<AudioSource>();
        fadingAmbienceSource.playOnAwake=false; fadingAmbienceSource.loop=true; fadingAmbienceSource.spatialBlend=0f; fadingAmbienceSource.volume=0f;
        musicCueSource=gameCamera.gameObject.AddComponent<AudioSource>();
        musicCueSource.playOnAwake=false; musicCueSource.loop=false; musicCueSource.spatialBlend=0f; musicCueSource.volume=.36f*musicMix;
        sfxSource=gameCamera.gameObject.AddComponent<AudioSource>();
        sfxSource.playOnAwake=false; sfxSource.loop=false; sfxSource.spatialBlend=0f; sfxSource.volume=.48f*sfxMix;
        skillMix=Mathf.Clamp01(PlayerPrefs.GetFloat("nacar_skill_mix",1f));
        skillSource=gameCamera.gameObject.AddComponent<AudioSource>();
        skillSource.playOnAwake=false; skillSource.loop=false; skillSource.spatialBlend=0f; skillSource.volume=.48f*skillMix;
        RefreshMusicForPage();
    }

    private string ExpeditionMusicKey()
    {
        CampaignRegionRecord region=CurrentBattleRegion();
        if(region==null) return "music-expedition-current-v01";
        switch(region.key)
        {
            case "agulhas": return "music-expedition-needles-v01";
            case "tormentas": return "music-expedition-storm-v01";
            case "espiral": return "music-expedition-spiral-v01";
            default: return "music-expedition-current-v01";
        }
    }

    private void RefreshMusicForPage()
    {
        if(musicSource==null) return;
        RefreshAmbienceForPage();
        string key=page==Page.Expedition?ExpeditionMusicKey():
            page==Page.Summon?"music-summon-aurora-v01":"music-bastion-tides-v02";
        if(key==activeMusicKey) return;
        AudioClip clip=LoadAudio(key);
        if(clip==null) return;
        activeMusicKey=key;
        if(musicFade!=null) StopCoroutine(musicFade);
        AudioSource previous=musicSource;
        musicSource=fadingMusicSource;
        fadingMusicSource=previous;
        musicSource.Stop(); musicSource.clip=clip; musicSource.volume=0f; musicSource.Play();
        if(!fadingMusicSource.isPlaying)
        {
            musicSource.volume=.17f*musicMix;
            musicFade=null;
        }
        else musicFade=StartCoroutine(CrossfadeMusic());
    }

    private string AmbienceKey()
    {
        CampaignRegionRecord region=page==Page.Expedition?CurrentBattleRegion():null;
        switch(region==null?null:region.key)
        {
            case "agulhas": return "ambience-needles-v01";
            case "tormentas": return "ambience-storm-v01";
            case "espiral": return "ambience-spiral-v01";
            default: return "ambience-bastion-v01";
        }
    }

    private void RefreshAmbienceForPage()
    {
        if(ambienceSource==null || fadingAmbienceSource==null) return;
        string key=AmbienceKey();
        if(key==activeAmbienceKey) return;
        AudioClip clip=LoadAudio(key);
        if(clip==null) return;
        activeAmbienceKey=key;
        if(ambienceFade!=null) StopCoroutine(ambienceFade);
        AudioSource previous=ambienceSource;
        ambienceSource=fadingAmbienceSource;
        fadingAmbienceSource=previous;
        ambienceSource.Stop(); ambienceSource.clip=clip; ambienceSource.volume=0f; ambienceSource.Play();
        if(!fadingAmbienceSource.isPlaying)
        {
            ambienceSource.volume=.12f*musicMix;
            ambienceFade=null;
        }
        else ambienceFade=StartCoroutine(CrossfadeAmbience());
    }

    private IEnumerator CrossfadeAmbience()
    {
        float elapsed=0f, oldVolume=fadingAmbienceSource.volume;
        while(elapsed<1.2f)
        {
            elapsed+=Time.unscaledDeltaTime;
            float blend=Mathf.SmoothStep(0f,1f,Mathf.Clamp01(elapsed/1.2f));
            ambienceSource.volume=.12f*musicMix*blend;
            fadingAmbienceSource.volume=oldVolume*(1f-blend);
            yield return null;
        }
        fadingAmbienceSource.Stop(); ambienceSource.volume=.12f*musicMix; ambienceFade=null;
    }

    private IEnumerator CrossfadeMusic()
    {
        float elapsed=0f;
        float oldVolume=fadingMusicSource.volume;
        while(elapsed<.65f)
        {
            elapsed+=Time.unscaledDeltaTime;
            float blend=Mathf.SmoothStep(0f,1f,Mathf.Clamp01(elapsed/.65f));
            musicSource.volume=.17f*musicMix*blend;
            fadingMusicSource.volume=oldVolume*(1f-blend);
            yield return null;
        }
        fadingMusicSource.Stop();
        musicSource.volume=.17f*musicMix;
        musicFade=null;
    }

    private AudioClip LoadAudio(string key)
    {
        AudioClip clip;
        if(audioClips.TryGetValue(key,out clip)) return clip;
        clip=Resources.Load<AudioClip>("Audio/"+key);
        if(clip!=null) audioClips[key]=clip;
        return clip;
    }

    private static string TravelFootstepKey(string surface)
    {
        switch(surface)
        {
            case "slate": return "travel-step-slate-v01";
            case "storm": return "travel-step-storm-v01";
            default: return "travel-step-pearlstone-v01";
        }
    }

    private void PlaySfx(string key)
    {
        if(sfxSource==null) return;
        // Simultaneous area hits share one voice to keep the mix intelligible.
        if(lastSfxTime.TryGetValue(key,out float previous) && Time.unscaledTime-previous<.075f) return;
        AudioClip clip=LoadAudio(key);
        if(clip!=null)
        {
            lastSfxTime[key]=Time.unscaledTime;
            AudioSource source=key.StartsWith("skill-",StringComparison.Ordinal) && key.EndsWith("-v03",StringComparison.Ordinal)
                ?skillSource:sfxSource;
            if(source!=null) source.PlayOneShot(clip);
        }
    }

    private void PlayMusicCue(string key)
    {
        if(musicCueSource==null) return;
        AudioClip clip=LoadAudio(key);
        if(clip!=null) musicCueSource.PlayOneShot(clip);
    }

    private Sprite controlTrim;

    private Sprite ControlTrim()
    {
        if(controlTrim==null)
        {
            var texture=Resources.Load<Texture2D>("UI/nacar-control-trim-v01");
            if(texture!=null)
                controlTrim=Sprite.Create(texture,new Rect(0,0,texture.width,texture.height),
                    new Vector2(.5f,.5f),100f,0,SpriteMeshType.FullRect,new Vector4(16,16,16,16));
        }
        return controlTrim;
    }

    private void AddBattleIcon(Button button,string icon)
    {
        if(button==null) return;
        var sprite=Resources.Load<Sprite>("UI/Battle/"+icon);
        var label=button.GetComponentInChildren<Text>();
        if(sprite==null || label==null) return;
        var image=MakePanel(button.transform,"Emblema · "+icon,Color.white);
        image.sprite=sprite;
        image.preserveAspect=true;
        image.raycastTarget=false;
        var rect=image.rectTransform;
        rect.anchorMin=new Vector2(0,.5f); rect.anchorMax=new Vector2(0,.5f);
        rect.pivot=new Vector2(0,.5f);
        rect.anchoredPosition=new Vector2(5,0); rect.sizeDelta=new Vector2(30,30);
        label.rectTransform.offsetMin=new Vector2(34,4);
    }

    private Button MakeButton(Transform parent,string text,Color bg,Color fg,int size,Action action)
    {
        var go=new GameObject("Button - "+text.Replace("\n"," "),typeof(RectTransform),typeof(Image),typeof(Button));
        go.transform.SetParent(parent,false);
        var img=go.GetComponent<Image>(); img.color=Color.white;
        var button=go.GetComponent<Button>(); button.targetGraphic=img; button.onClick.AddListener(()=>{PlaySfx("ui-shell-click-v01");action();});
        // Cards with custom contents retain their own artwork.
        if(!string.IsNullOrEmpty(text))
        {
            Sprite trim=ControlTrim();
            if(trim!=null)
            {
                var frame=MakePanel(go.transform,"Brass and sea-glass trim",Color.white);
                frame.sprite=trim; frame.type=Image.Type.Sliced; frame.raycastTarget=false;
                Stretch(frame.rectTransform,0,0,0,0);
            }
        }
        var label=MakeText(go.transform,"Label",size,fg,TextAnchor.MiddleCenter,FontStyle.Bold); label.text=text;
        Stretch(label.rectTransform,12,4,12,4);
        ColorBlock cb=button.colors; cb.normalColor=bg; cb.disabledColor=new Color(.09f,.13f,.14f,.7f);
        cb.highlightedColor=Color.Lerp(bg,Color.white,.14f); cb.pressedColor=Color.Lerp(bg,Color.black,.16f); cb.selectedColor=cb.highlightedColor; button.colors=cb;
        return button;
    }

    private Image MakePanel(Transform parent,string name,Color color)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Image)); go.transform.SetParent(parent,false);
        var img=go.GetComponent<Image>(); img.color=color; return img;
    }

    private Image MakeFramedPanel(Transform parent,string name)
    {
        var panel=MakePanel(parent,name,new Color(1f,1f,1f,.98f));
        if(uiPanelFrame==null) uiPanelFrame=Resources.Load<Sprite>("UI/nacar-panel-frame-v02");
        if(uiPanelFrame!=null)
        {
            panel.sprite=uiPanelFrame;
            panel.type=Image.Type.Sliced;
            panel.fillCenter=true;
        }
        else panel.color=new Color(.025f,.10f,.12f,.94f);
        return panel;
    }

    private Text MakeText(Transform parent,string name,int size,Color color,TextAnchor align,FontStyle style)
    {
        var go=new GameObject(name,typeof(RectTransform),typeof(Text)); go.transform.SetParent(parent,false);
        var t=go.GetComponent<Text>(); t.font=DefaultFont(size,style); t.fontSize=size; t.color=color; t.alignment=align; t.fontStyle=style; t.horizontalOverflow=HorizontalWrapMode.Wrap; t.verticalOverflow=VerticalWrapMode.Overflow; t.supportRichText=false; t.raycastTarget=false;
        return t;
    }

    private void Position(RectTransform rt,Vector2 anchorMin,Vector2 anchorMax,Vector2 pivot,Vector2 offsetMin,Vector2 offsetMax)
    {
        rt.anchorMin=anchorMin; rt.anchorMax=anchorMax; rt.pivot=pivot; rt.offsetMin=offsetMin; rt.offsetMax=offsetMax;
    }

    private void Stretch(RectTransform rt,float left,float bottom,float right,float top)
    {
        rt.anchorMin=Vector2.zero; rt.anchorMax=Vector2.one; rt.offsetMin=new Vector2(left,bottom); rt.offsetMax=new Vector2(-right,-top);
    }
}
