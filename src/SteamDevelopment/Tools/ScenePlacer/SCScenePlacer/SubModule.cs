using System;
using System.Collections.Generic;
using System.IO; using Path = System.IO.Path;
using System.Linq;
using System.Xml;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.GameState;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;

namespace SCScenePlacer;

public sealed class SubModule : MBSubModuleBase
{
    private bool pickerOpen;
    protected override void OnSubModuleLoad(){base.OnSubModuleLoad(); try { TownNpcRuntime.Install(); } catch(Exception ex){TaleWorlds.Library.Debug.Print("[SC Scene Placer] Native placement patch unavailable: "+ex.Message);}}
    private string pendingScene;
    private bool chordWasDown;
    internal const string EditorMissionName = "SCScenePlacerSiegeEditor";

    public override void OnMissionBehaviorInitialize(Mission mission)
    {
        base.OnMissionBehaviorInitialize(mission);
        if (!GameNetwork.IsMultiplayer && mission.GetMissionBehavior<ScenePlacer>() == null)
            mission.AddMissionBehavior(new ScenePlacer());
    }

    private static bool IsMapScreenReady => ScreenManager.TopScreen?.GetType().Name == "MapScreen" &&
        GameStateManager.Current?.ActiveState is MapState;

    private static bool OnMap => IsMapScreenReady && Game.Current?.PlayerTroop is CharacterObject player &&
        player.HeroObject != null && Campaign.Current?.MainParty != null &&
        !GameNetwork.IsMultiplayer && Mission.Current == null;

    protected override void OnApplicationTick(float dt)
    {
        base.OnApplicationTick(dt);
        // Never inspect player/campaign state while creating or loading a campaign.
        if (!IsMapScreenReady) { chordWasDown=false; return; }
        bool chord = (Input.IsKeyDown(InputKey.LeftControl) || Input.IsKeyDown(InputKey.RightControl)) &&
                     (Input.IsKeyDown(InputKey.LeftShift) || Input.IsKeyDown(InputKey.RightShift)) && Input.IsKeyDown(InputKey.F8);
        bool pressed = chord && !chordWasDown;
        chordWasDown = chord;
        if (!pressed && pendingScene == null) return;
        if (!OnMap) return;
        if (pendingScene != null)
        {
            string name = pendingScene; pendingScene = null;
            try { OpenEditor(name); }
            catch (Exception ex) { Show("Unable to open siege: " + ex.Message); }
            return;
        }
        if (pressed && !pickerOpen)
        {
            try { ShowPicker(); }
            catch (Exception ex) { pickerOpen = false; Show(ex.Message); }
        }
    }

    private static void Show(string message) => InformationManager.DisplayMessage(new InformationMessage("[Scene Placer] " + message));

    private void ShowPicker()
    {
        string root = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(typeof(SubModule).Assembly.Location), "..", "..", ".."));
        string scenes = Path.Combine(root, "SeparatistCrisis.Core", "SceneObj");
        var options = new List<InquiryElement>();
        foreach (string directory in Directory.GetDirectories(scenes).OrderBy(x=>x))
        {
            string file=Path.Combine(directory,"scene.xscene");
            if (!File.Exists(file)) continue;
            string name=Path.GetFileName(directory);
            // Only expose verified siege scenes, never the campaign map.
            if (!name.Contains("stronghold") && !name.Contains("siege")) continue;
            var xml=new XmlDocument { XmlResolver=null };
            xml.Load(file);
            if (xml.SelectSingleNode("/scene/levels/level[@name='siege']")==null) continue;
            if (xml.SelectSingleNode("//game_entity[@prefab='sp_battle_set']")==null) continue;
            string title = name.Replace("sc_battle_","").Replace("_01","").Replace('_',' ');
            title = System.Globalization.CultureInfo.InvariantCulture.TextInfo.ToTitleCase(title);
            options.Add(new InquiryElement(name,title,null,true,name));
        }
        if (options.Count == 0) { Show("No siege scenes with native battle slots found."); return; }
        pickerOpen=true;
        MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(
            "Siege Scene Placer","Choose a scene to edit without starting a real siege.",options,true,1,1,"Open scene","Cancel",
            choices=>{ pickerOpen=false; if(choices.Count==1) pendingScene=choices[0].Identifier as string; },
            choices=>{ pickerOpen=false; }), true);
    }

    private static void OpenEditor(string name)
    {
        var record = new MissionInitializerRecord(name) {
            PlayingInCampaignMode = true, NeedsRandomTerrain = false, DoNotUseLoadingScreen = false,
            SceneLevels = "level_3 siege", SceneUpgradeLevel=3,
            AtmosphereOnCampaign=BannerlordMissions.CreateAtmosphereInfoForMission("summer",12),
            DecalAtlasGroup=2
        };
        MissionState.OpenNew(EditorMissionName, record, mission=>new MissionBehavior[] {
            new BasicLeaveMissionLogic(), new SiegeEditorSandbox()
        });
    }
}

// No campaign encounter, battle objective, troop suppliers, or siege AI: one unarmed editor player.
public sealed class SiegeEditorSandbox : MissionLogic
{
    public override void AfterStart()
    {
        base.AfterStart();
        var player = Game.Current?.PlayerTroop as CharacterObject;
        var hero = player?.HeroObject; if (hero?.Clan == null) return;
        var mission=Mission;
        var team=mission.Teams.Add(BattleSideEnum.Attacker, uint.MaxValue, uint.MaxValue, hero.ClanBanner);
        mission.PlayerTeam=team;
        var start=mission.Scene.FindEntityWithTag("middle_attacker_origin") ??
            mission.Scene.FindEntityWithTag("sp_player") ??
            mission.Scene.FindEntityWithTag("left_attacker_origin");
        if (start==null)
        {
            InformationManager.DisplayMessage(new InformationMessage("[Scene Placer] No editor starting marker found. Leave and choose another scene."));
            return;
        }
        var frame=start.GetGlobalFrame();
        Vec3 position=frame.origin;
        Vec2 direction=frame.rotation.f.AsVec2.Normalized();
        var data=new AgentBuildData(player).Team(team)
            .InitialPosition(in position).InitialDirection(in direction)
            .Controller(AgentControllerType.Player).NoHorses(true).NoWeapons(true);
        var agent=mission.SpawnAgent(data);
        agent.Controller=AgentControllerType.Player;
        mission.MainAgent=agent;
        mission.Scene.TimeOfDay=12f;
    }
}