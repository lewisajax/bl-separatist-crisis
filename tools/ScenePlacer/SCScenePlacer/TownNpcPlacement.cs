using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml;
using HarmonyLib;
using SandBox;
using SandBox.Missions.MissionLogics;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.AgentOrigins;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;
using IOPath=System.IO.Path;

namespace SCScenePlacer;

internal static class TownNpcRuntime
{
    internal static string CoreRoot => IOPath.GetFullPath(IOPath.Combine(IOPath.GetDirectoryName(typeof(SubModule).Assembly.Location),"..","..","..","SeparatistCrisis.Core"));
    internal static Location Location => CampaignMission.Current?.Location;
    internal static bool IsLocation(Mission m) => m != null && Game.Current?.PlayerTroop is CharacterObject player && player.HeroObject != null && Campaign.Current?.MainParty != null &&
        Location != null && m.GetMissionBehavior<MissionAgentHandler>() != null && Settlement.CurrentSettlement != null &&
        new[]{"center","village_center","tavern","lordshall","prison","arena","port","sc_jedi_archives"}.Contains(Location.StringId);
    internal static bool Ready(Mission m) => IsLocation(m) && !m.MissionEnded && m.MainAgent != null && m.MainAgent.IsActive() &&
        !Campaign.Current.IsMainHeroDisguised && m.Mode != MissionMode.Deployment && m.Mode != MissionMode.Battle &&
        m.Mode.ToString() != "Stealth";
    internal static string Safe(string v) => string.Concat((v??"").Select(c=>char.IsLetterOrDigit(c)||c=='_'||c=='-'?c:'_'));
    internal static string OverlayPath(string scene) => IOPath.Combine(CoreRoot,"ScenePlacements",Safe(Settlement.CurrentSettlement.StringId)+"__"+Safe(Location.StringId)+"__"+Safe(scene)+".xml");
    internal static string ScenePath(string scene) => IOPath.Combine(CoreRoot,"SceneObj",scene,"scene.xscene");
    internal static string Tag(XmlElement n,string prefix) => n.SelectNodes("tags/tag").Cast<XmlElement>().Select(t=>t.GetAttribute("name")).FirstOrDefault(t=>t.StartsWith(prefix,StringComparison.Ordinal))?.Substring(prefix.Length);
    internal static bool IsCustom(XmlElement n) => Tag(n,"sc_npc_character_") != null;
    internal static bool Applies(XmlElement n) => Tag(n,"sc_npc_settlement_")==Settlement.CurrentSettlement?.StringId && Tag(n,"sc_npc_location_")==Location?.StringId;
    internal static string CharId(XmlElement n)=>Tag(n,"sc_npc_character_");
    internal static bool IsExtra(XmlElement n)=>Tag(n,"sc_npc_kind_")=="extra";
    internal static bool Nav(Mission m,Vec3 p)
    {
        if(float.IsNaN(p.x)||float.IsNaN(p.y)||float.IsNaN(p.z)||float.IsInfinity(p.x)||float.IsInfinity(p.y)||float.IsInfinity(p.z))return false;
        PathFaceRecord f=PathFaceRecord.NullFaceRecord;
        m.Scene.GetNavMeshFaceIndex(ref f,p,checkIfDisabled:true);
        return f.IsValid();
    }
    private static Vec3 Parse(string s) { var a=s.Split(','); if(a.Length!=3)throw new FormatException(); return new Vec3(float.Parse(a[0],System.Globalization.CultureInfo.InvariantCulture),float.Parse(a[1],System.Globalization.CultureInfo.InvariantCulture),float.Parse(a[2],System.Globalization.CultureInfo.InvariantCulture)); }
    internal static MatrixFrame Frame(XmlElement n)
    {
        var t=(XmlElement)n.SelectSingleNode("transform"); var f=MatrixFrame.Identity;
        f.origin=Parse(t.GetAttribute("position"));
        if(t.HasAttribute("rotation_euler"))f.rotation.RotateAboutUp(Parse(t.GetAttribute("rotation_euler")).z);
        return f;
    }
    internal static List<XmlElement> Read(Mission m)
    {
        var result=new List<XmlElement>(); if(!IsLocation(m))return result;
        string scene=m.Scene.GetName(); if(Safe(scene)!=scene)return result;
        foreach(string p in new[]{ScenePath(scene),OverlayPath(scene)})
        {
            if(!File.Exists(p))continue;
            var x=new XmlDocument{XmlResolver=null}; x.Load(p);
            if(x.DocumentElement.GetAttribute("name")!=scene)continue;
            result.AddRange(x.SelectNodes("/scene/entities/game_entity").Cast<XmlElement>().Where(n=>IsCustom(n)&&Applies(n)));
        }
        return result;
    }
    private static Mission cached; private static List<XmlElement> cache; private static HashSet<string> used=new HashSet<string>();
    internal static void Install()
    {
        var h=new Harmony("sc.sceneplacer.native.location.npc");
        var method=AccessTools.Method(typeof(MissionAgentHandler),"SpawnWanderingAgentWithInitialFrame");
        if(method!=null)h.Patch(method,prefix:new HarmonyMethod(typeof(TownNpcRuntime),nameof(AdjustNativeFrame)));
    }
    // Existing characters retain their true origin, hero identity, agent components and dialogue.
    private static void AdjustNativeFrame(LocationCharacter locationCharacter,ref MatrixFrame spawnPointFrame,ref WeakGameEntity spawnEntity)
    {
        try
        {
            var m=Mission.Current;
            if(!IsLocation(m)||Campaign.Current.IsMainHeroDisguised||m.Mode==MissionMode.Battle||m.Mode==MissionMode.Deployment||m.Mode.ToString()=="Stealth"||locationCharacter?.Character==null)return;
            if(cached!=m){cached=m;cache=Read(m);used.Clear();}
            var n=cache.FirstOrDefault(x=>!IsExtra(x)&&CharId(x)==locationCharacter.Character.StringId&&!used.Contains(x.GetAttribute("name")));
            if(n==null)return;
            var f=Frame(n);if(!Nav(m,f.origin))return;
            spawnPointFrame=f;spawnEntity=WeakGameEntity.Invalid;used.Add(n.GetAttribute("name"));
        }
        catch(Exception){ /* Never prevent the native spawn when a placement is invalid. */ }
    }
        internal static Agent SpawnExisting(Mission m,string id,MatrixFrame frame)
    {
        if(!Ready(m)||!Nav(m,frame.origin))return null;
        var loc=Location;
        var lc=loc.GetCharacterList().FirstOrDefault(x=>x.Character?.StringId==id && !m.Agents.Any(a=>a.IsActive()&&a.Origin==x.AgentOrigin));
        if(lc==null)return null;
        if(!MBActionSet.GetActionSet(lc.ActionSetCode).IsValid)return null;
        return m.GetMissionBehavior<MissionAgentHandler>().SpawnWanderingAgentWithInitialFrame(lc,frame,WeakGameEntity.Invalid,true,false);
    }
    internal static Agent SpawnExtra(Mission m,CharacterObject c,MatrixFrame frame,bool combatEquipment,string idle=null)
    {
        if(!Ready(m)||c==null||c.IsHero||!Nav(m,frame.origin)|| (m.MainAgent.Position-frame.origin).LengthSquared<.81f)return null;
        var monster=TaleWorlds.Core.FaceGen.GetMonsterWithSuffix(c.Race,"_settlement");
        if(monster==null)return null;
        var data=new AgentData(new SimpleAgentOrigin(c)).Monster(monster).Age(30).NoHorses(true);
        var action=ActionSetCode.GenerateActionSetNameWithSuffix(monster,c.IsFemale,"_villager");
        if(!MBActionSet.GetActionSet(action).IsValid)return null;
        LocationCharacter.AddBehaviorsDelegate behavior=ScenePlacer.ValidIdle(idle)?SandBoxManager.Instance.AgentBehaviorManager.AddFixedCharacterBehaviors:SandBoxManager.Instance.AgentBehaviorManager.AddWandererBehaviors;
        var character=new LocationCharacter(data,behavior,"npc_common",true,LocationCharacter.CharacterRelations.Neutral,action,!combatEquipment);
        var loc=Location; var handler=m.GetMissionBehavior<MissionAgentHandler>();
        loc.AddCharacter(character);
        try { var agent=handler.SpawnWanderingAgentWithInitialFrame(character,frame,WeakGameEntity.Invalid,true,false); ScenePlacer.PlayIdle(agent,idle); return agent; }
        catch {loc.RemoveLocationCharacter(character);throw;}
    }
}

public sealed partial class ScenePlacer
{
    private bool townRosterLoaded, runtimeLoaded;
    private float townDelay;
    private readonly List<Target> catalog=new List<Target>();
    private readonly Queue<Target> pendingTownPreviews=new Queue<Target>();
    private readonly Queue<XmlElement> runtimeExtras=new Queue<XmlElement>();
    private readonly HashSet<string> spawnedExtraNames=new HashSet<string>();
    private bool overlayOnly;
    public bool IsTownEditor => TownNpcRuntime.IsLocation(Mission);
    public IEnumerable<Target> Catalog => catalog;
    private static bool IsGeneric(string prefab) => (prefab??"")=="sp_npc"||prefab=="sp_npc_wait"||prefab=="sp_npc_idle"||(prefab??"").StartsWith("sp_npc_",StringComparison.Ordinal);
    private static string RoleLabel(string p) {
        switch(p) {
        case "sp_merchant":return "Goods merchant";
        case "sp_armorer":return "Armor merchant";
        case "sp_weaponsmith":return "Weapons merchant";
        case "sp_horse_merchant":return "Vehicle / mount merchant";
        case "sp_blacksmith":return "Blacksmith";
        case "sp_npc_barber":return "Barber";
        case "sp_guard":case "sp_guard_patrol_simple":return "Town guard";
        case "sp_prison_guard":return "Prison guard";
        case "sp_tavernkeeper":return "Tavernkeeper";
        case "sp_ransom_broker":return "Ransom broker";
        case "sp_tournament_master":case "spawnpoint_tournamentmaster":return "Training coordinator";
        case "sp_notable_lookout_point":case "sp_notable_hangout_set":case "sp_notables_parent":return "Notable / quest giver";
        default:return IsGeneric(p)?"Citizen / villager":p.Replace('_',' ');
        }
    }
    private void BuildCatalog()
    {
        catalog.Clear();
        var c=Settlement.CurrentSettlement?.Culture;if(c==null)return;
        void Add(string label,CharacterObject ch,string prefab="",bool extra=false)
        {
            if(ch==null)return;
            string loc=TownNpcRuntime.Location.StringId;
            if(new[]{"sp_merchant","sp_armorer","sp_weaponsmith","sp_horse_merchant","sp_blacksmith","sp_npc_barber"}.Contains(prefab)&&loc!="center"&&loc!="village_center"&&loc!="port")return;
            if(prefab=="sp_tournament_master"&&loc!="arena")return;
            if(prefab=="sp_prison_guard"&&loc!="prison")return;
            if((prefab=="sp_tavernkeeper"||prefab=="sp_ransom_broker"||label=="Tavern game host"||label=="Musician"||label=="Tavern worker")&&loc!="tavern")return;
            if(overlayOnly&&prefab=="sp_guard")extra=true;
            catalog.Add(new Target{CatalogEntry=true,Label=label+" | "+ch.Name,Tags=ch.StringId+" "+prefab,CharacterId=ch.StringId,RolePrefab=prefab,ExtraNpc=extra});
        }
        Add("Goods merchant",c.Merchant,"sp_merchant");
        Add("Armor merchant",c.Armorer,"sp_armorer");
        Add("Weapons merchant",c.Weaponsmith,"sp_weaponsmith");
        Add("Vehicle / mount merchant",c.HorseMerchant,"sp_horse_merchant");
        Add("Blacksmith",c.Blacksmith,"sp_blacksmith");
        Add("Barber",c.Barber,"sp_npc_barber");
        Add("Training coordinator",c.TournamentMaster,"sp_tournament_master");
        Add("Tavernkeeper",c.Tavernkeeper,"sp_tavernkeeper");
        Add("Ransom broker",c.RansomBroker,"sp_ransom_broker");
        Add("Tavern game host",c.TavernGamehost);
        Add("Musician",c.Musician);
        Add("Tavern worker",c.TavernWench);
        Add("Shop worker",c.ShopWorker);
        Add("Prison guard",c.PrisonGuard,"sp_prison_guard");
        Add("Town guard",c.Guard,"sp_guard");
        Add("Civilian (man)",c.Townsman,"",true);
        Add("Civilian (woman)",c.Townswoman,"",true);
        Add("Villager (man)",c.Villager,"",true);
        Add("Villager (woman)",c.VillageWoman,"",true);
        Add("Beggar",c.Beggar,"",true);
        Add("Beggar (woman)",c.FemaleBeggar,"",true);
        foreach(var id in new[]{"sc_jedi_initiate","sc_jedi_apprentice","sc_jedi_padawan","sc_jedi_knight","sc_jedi_guardian","sc_jedi_consular","sc_jedi_sentinel","sc_jedi_master"})
            Add("Jedi",MBObjectManager.Instance.GetObject<CharacterObject>(id),"",true);
        foreach(var id in new[]{"sc_wandering_force_adept","sc_jedi_archives_master","sc_jedi_council_taren","sc_jedi_council_sela"})
        {
            var ch=MBObjectManager.Instance.GetObject<CharacterObject>(id);
            if(ch!=null&&TownNpcRuntime.Location.GetCharacterList().Any(x=>x.Character==ch))Add("Jedi (existing)",ch);
        }
        var loc=TownNpcRuntime.Location;
        var heroes=loc.GetCharacterList().Select(x=>x.Character).Where(x=>x!=null&&x.IsHero&&x!=CharacterObject.PlayerCharacter)
            .Concat(Settlement.CurrentSettlement.Notables.Select(h=>h.CharacterObject)).GroupBy(x=>x.StringId).Select(g=>g.First());
        foreach(var h in heroes)Add("Named NPC / notable",h);
        townRosterLoaded=true;
    }
    private void LoadTownTargets()
    {
        targets.Clear();
        List<GameEntity> liveEntities=new List<GameEntity>(); Mission.Scene.GetEntities(ref liveEntities);
        foreach(XmlElement n in doc.SelectNodes("/scene/entities/game_entity"))
        {
            var tr=n.SelectSingleNode("transform") as XmlElement;
            if(tr==null||!tr.HasAttribute("position"))continue;
            string p=n.GetAttribute("prefab"),name=n.GetAttribute("name");
            if(name.StartsWith("sc_editor_prop_",StringComparison.Ordinal))
            {
                var f0=TownNpcRuntime.Frame(n);
                var mesh=n.SelectSingleNode("components/meta_mesh_component") as XmlElement;
                if(mesh==null)continue;
                var live=liveEntities.FirstOrDefault(e=>e!=null&&e.Name==name&&Near(e.GlobalPosition,f0.origin,.3f));
                targets.Add(new Target{Node=n,Transform=tr,Entity=live,Original=f0,Current=f0,OriginalEuler=tr.HasAttribute("rotation_euler")?Parse(tr.GetAttribute("rotation_euler")):Vec3.Zero,Label=mesh.GetAttribute("name"),MeshName=mesh.GetAttribute("name"),Tags="Placed mesh"});
                continue;
            }
            bool custom=TownNpcRuntime.IsCustom(n);
            if(custom&&!TownNpcRuntime.Applies(n))continue;
            if(!custom&&!(IsGeneric(p)||p.StartsWith("sp_guard")||p.StartsWith("sp_notable")||new[]{"sp_merchant","sp_armorer","sp_weaponsmith","sp_horse_merchant","sp_blacksmith","sp_prison_guard","sp_tavernkeeper","sp_ransom_broker","sp_tournament_master"}.Contains(p)))
            {
                if(n.SelectSingleNode("children")!=null||n.SelectSingleNode("scripts")!=null||!(n.SelectSingleNode("components/meta_mesh_component") is XmlElement mesh))continue;
                if(string.IsNullOrEmpty(name))continue;
                Vec3 pos=Parse(tr.GetAttribute("position"));
                var matches=liveEntities.Where(e=>e!=null&&e.Parent==null&&e.Name==name&&Near(e.GlobalPosition,pos,.3f)).Take(2).ToArray();
                if(matches.Length!=1)continue;
                var world=matches[0].GetGlobalFrame();
                targets.Add(new Target{Node=n,Transform=tr,Entity=matches[0],Original=world,Current=world,OriginalEuler=tr.HasAttribute("rotation_euler")?Parse(tr.GetAttribute("rotation_euler")):Vec3.Zero,Label=name,MeshName=mesh.GetAttribute("name"),Tags="Static scene mesh"});
                continue;
            }
            var f=TownNpcRuntime.Frame(n);
            var eu=tr.HasAttribute("rotation_euler")?Parse(tr.GetAttribute("rotation_euler")):Vec3.Zero;
            string cid=custom?TownNpcRuntime.CharId(n):null;
            string label=custom?(MBObjectManager.Instance.GetObject<CharacterObject>(cid)?.Name?.ToString()??cid):RoleLabel(p);
            targets.Add(new Target{Node=n,Transform=tr,Original=f,Current=f,OriginalEuler=eu,Label=label+" #"+(targets.Count+1),Tags=p+" "+name+" "+(cid??""),Spawn=true,TownMarker=true,RolePrefab=p,CharacterId=cid,ExtraNpc=custom&&TownNpcRuntime.IsExtra(n),IdleAction=TownNpcRuntime.Tag(n,"sc_npc_idle_"),OriginalIdleAction=TownNpcRuntime.Tag(n,"sc_npc_idle_")});
        }
        selected=targets.FirstOrDefault(t=>t.TownMarker)??targets.FirstOrDefault();BuildCatalog();
    }
    private void RefreshTownNpcs()
    {
        if(!townRosterLoaded)BuildCatalog();
        // Only real active agents; their origins are used for names, not teleported from the GUI.
        targets.RemoveAll(t=>!t.Persistent);
        foreach(var t in targets)t.Npc=null;
        foreach(var a in Mission.Agents.Where(a=>a!=null&&a.IsActive()&&a.IsHuman&&!a.IsMainAgent&&a.MountAgent==null&&a.Character!=null))
        {
            var lc=TownNpcRuntime.Location.GetLocationCharacter(a.Origin);
            if(lc==null)continue;
            var id=a.Character.StringId;var tag=lc.SpecialTargetTag??"";
            var match=targets.Where(t=>t.TownMarker&&t.Npc==null&&(t.CharacterId==id||t.CharacterId==null&&!IsGeneric(t.RolePrefab)&&t.RolePrefab==tag))
                .OrderBy(t=>(t.Current.origin-a.Position).LengthSquared).FirstOrDefault();
            if(match!=null&&Near(match.Current.origin,a.Position,12f)){match.Npc=a;match.Label=a.Character.Name.ToString();continue;}
            var f=MatrixFrame.Identity;f.origin=a.Position;
            float yaw=(float)Math.Atan2(-a.LookDirection.x,a.LookDirection.y); f.rotation.RotateAboutUp(yaw);
            targets.Add(new Target{Npc=a,Label=a.Character.Name+" (live)",Tags=id,Original=f,Current=f,OriginalEuler=new Vec3(0,0,yaw),TownMarker=true,CharacterId=id});
        }
        if(selected!=null&&!selected.CatalogEntry&&!targets.Contains(selected))selected=targets.FirstOrDefault();
    }
    private void AddTownNpc(MatrixFrame? placement=null,float heading=0f)
    {
        Guard(()=>{
            if(doc==null||!TownNpcRuntime.Ready(Mission))throw new InvalidOperationException("Enter a normal settlement scene on foot (not a siege or sneak mission).");
            Target choice=selected?.CatalogEntry==true?selected:null;
            if(choice==null && selected?.Npc!=null&&!selected.Persistent)
                choice=new Target{CharacterId=selected.CharacterId,Label=selected.Npc.Character.Name.ToString(),ExtraNpc=false};
            if(choice==null && !string.IsNullOrWhiteSpace(panel?.Search))
            {
                var matches=catalog.Where(t=>(t.Label+" "+t.Tags).IndexOf(panel.Search,StringComparison.OrdinalIgnoreCase)>=0).ToList();
                if(matches.Count==1)choice=matches[0];
            }
            if(choice==null){Say("Open Roster, choose an NPC, then Add spawn.");return;}
            bool native=!overlayOnly&&!choice.ExtraNpc&&!string.IsNullOrEmpty(choice.RolePrefab)&&
                new[]{"sp_merchant","sp_armorer","sp_weaponsmith","sp_horse_merchant","sp_blacksmith","sp_guard","sp_npc_barber","sp_tournament_master","sp_tavernkeeper","sp_ransom_broker","sp_prison_guard"}.Contains(choice.RolePrefab);
            string loc=TownNpcRuntime.Location.StringId;
            // Native service NPCs belong to the correct location; outside it they are not created.
            if(native&&choice.RolePrefab=="sp_tournament_master"&&loc!="arena")native=false;
            if(native&&choice.RolePrefab=="sp_tavernkeeper"&&loc!="tavern")native=false;
            if(native&&choice.RolePrefab=="sp_prison_guard"&&loc!="prison")native=false;
            var existing=native&&choice.RolePrefab!="sp_guard"?targets.FirstOrDefault(t=>t.Persistent&&t.RolePrefab==choice.RolePrefab):
                !choice.ExtraNpc&&!native?targets.FirstOrDefault(t=>t.Persistent&&t.CharacterId==choice.CharacterId):null;
            if(existing!=null){selected=existing;panel?.ExecuteNpcs();if(placement.HasValue){var q=existing.Current;q.origin=placement.Value.origin;float d=heading-existing.OriginalEuler.z-existing.Yaw-existing.ParentYaw;q.rotation.RotateAboutUp(d);Apply(q,d);}else {panel?.UpdateAfterApply();ArmCursor();}return;}
            var f=placement??MatrixFrame.Identity;
            if(!placement.HasValue)f.origin=Mission.MainAgent.Position;
            if(!TownNpcRuntime.Nav(Mission,f.origin))throw new InvalidOperationException("Stand on enabled navmesh, then add NPC.");
            var node=doc.CreateElement("game_entity");string name="sc_editor_npc_"+Guid.NewGuid().ToString("N").Substring(0,12);
            node.SetAttribute("name",name);node.SetAttribute("prefab",native?choice.RolePrefab:"empty_entity");
            if(!native)
            {
                XmlElement tags=doc.CreateElement("tags");
                foreach(var tag in new[]{"sc_npc_character_"+choice.CharacterId,"sc_npc_kind_"+(choice.ExtraNpc?"extra":"existing"),"sc_npc_settlement_"+Settlement.CurrentSettlement.StringId,"sc_npc_location_"+loc}){
                    var e=doc.CreateElement("tag");e.SetAttribute("name",tag);tags.AppendChild(e);
                }
                node.AppendChild(tags);
            }
            var tr=doc.CreateElement("transform");tr.SetAttribute("position",Format(f.origin));tr.SetAttribute("rotation_euler",Format(new Vec3(0,0,heading)));node.AppendChild(tr);
            doc.SelectSingleNode("/scene/entities").AppendChild(node);
            selected=new Target{Node=node,Transform=tr,Original=f,Current=f,OriginalEuler=new Vec3(0,0,heading),Label=choice.Label,Tags=node.GetAttribute("prefab")+" "+choice.CharacterId,Spawn=true,Dirty=true,NewMarker=true,TownMarker=true,CharacterId=native?null:choice.CharacterId,RolePrefab=node.GetAttribute("prefab"),ExtraNpc=choice.ExtraNpc};
            targets.Add(selected);panel?.ExecuteNpcs();panel?.UpdateAfterApply();if(!placement.HasValue)ArmCursor();
            if(placement.HasValue && selected.ExtraNpc){QueueTownPreview();Say("NPC placed. Preview queued; Save Scene to keep it.");}else Say("NPC placement staged. Save Scene and re-enter to apply.");
        });
    }
    private CharacterObject MarkerTemplate(Target t)
    {
        if(!string.IsNullOrEmpty(t.CharacterId))return MBObjectManager.Instance.GetObject<CharacterObject>(t.CharacterId);
        var c=Settlement.CurrentSettlement?.Culture;if(c==null)return null;
        switch(t.RolePrefab)
        {
            case "sp_merchant":return c.Merchant;
            case "sp_armorer":return c.Armorer;
            case "sp_weaponsmith":return c.Weaponsmith;
            case "sp_horse_merchant":return c.HorseMerchant;
            case "sp_blacksmith":return c.Blacksmith;
            case "sp_npc_barber":return c.Barber;
            case "sp_guard":case "sp_guard_patrol_simple":return c.Guard;
            case "sp_prison_guard":return c.PrisonGuard;
            case "sp_tavernkeeper":return c.Tavernkeeper;
            case "sp_ransom_broker":return c.RansomBroker;
            case "sp_tournament_master":return c.TournamentMaster;
            default:return IsGeneric(t.RolePrefab??"")?c.Townsman:null;
        }
    }
    private static bool IsArmedNpc(CharacterObject c)=>c!=null&&(c.StringId.StartsWith("sc_jedi_")||c.StringId.IndexOf("guard",StringComparison.OrdinalIgnoreCase)>=0||c.IsSoldier);
    private void QueueTownPreview()
    {
        if(selected==null||selected.CatalogEntry){Say("Choose a placed NPC marker first.");return;}
        if(selected.Persistent&&selected.Npc==null&&MarkerTemplate(selected)!=null&&!MarkerTemplate(selected).IsHero)
        {
            if(!pendingTownPreviews.Contains(selected))pendingTownPreviews.Enqueue(selected);
            Say("Preview queued on the next settlement mission tick.");
        }
        else {FocusMarker();Say("Placement focus. Save and re-enter to see the native NPC at this position.");}
    }
    private void TickTown(float dt)
    {
        if(!TownNpcRuntime.Ready(Mission))return;
        townDelay+=dt;if(townDelay<1f)return;
        if(!runtimeLoaded)
        {
            runtimeLoaded=true;
            Guard(()=>{foreach(var n in TownNpcRuntime.Read(Mission).Take(80))runtimeExtras.Enqueue(n);});
        }
        // One native settlement character per tick, no UI-thread SpawnAgent or FadeOut.
        if(runtimeExtras.Count>0)
        {
            var n=runtimeExtras.Dequeue();var name=n.GetAttribute("name");
            if(spawnedExtraNames.Contains(name))return;
            Guard(()=>{var c=MBObjectManager.Instance.GetObject<CharacterObject>(TownNpcRuntime.CharId(n));var a=TownNpcRuntime.IsExtra(n)?TownNpcRuntime.SpawnExtra(Mission,c,TownNpcRuntime.Frame(n),IsArmedNpc(c),TownNpcRuntime.Tag(n,"sc_npc_idle_")):TownNpcRuntime.SpawnExisting(Mission,TownNpcRuntime.CharId(n),TownNpcRuntime.Frame(n));
                if(a!=null)spawnedExtraNames.Add(name);});
        }
        else if(layer!=null&&pendingTownPreviews.Count>0)
        {
            var t=pendingTownPreviews.Dequeue();if(!targets.Contains(t)||t.Npc!=null)return;
            var name=t.Node.GetAttribute("name");if(string.IsNullOrEmpty(name))name="native_preview_"+t.GetHashCode();if(spawnedExtraNames.Contains(name)||spawnedExtraNames.Count>=80)return;
            Guard(()=>{var c=MarkerTemplate(t);if(c==null||c.IsHero)return;if(!t.ExtraNpc&&!IsGeneric(t.RolePrefab??"")&&Mission.Agents.Any(a=>a.IsActive()&&a.Character==c)){Say("This service NPC is already in the scene; save marker and re-enter to reposition.");return;} t.Npc=!t.ExtraNpc?TownNpcRuntime.SpawnExisting(Mission,c.StringId,t.Current):null; if(t.Npc==null)t.Npc=TownNpcRuntime.SpawnExtra(Mission,c,t.Current,IsArmedNpc(c),t.IdleAction);
                if(t.Npc!=null){spawnedExtraNames.Add(name);panel?.UpdateAfterApply();Say("NPC preview spawned through native settlement handler; save marker and re-enter to verify.");}else Say("Cannot preview here. Move the marker away from player onto enabled navmesh, or save and re-enter.");});
        }
    }
}
