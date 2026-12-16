using Bannerlord.UIExtenderEx;
using HarmonyLib;
using Newtonsoft.Json;
using Newtonsoft.Json.Serialization;
using SandBox;
using SeparatistCrisis.Behaviors;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.Components;
using SeparatistCrisis.Extensions;
using SeparatistCrisis.InputSystem;
using SeparatistCrisis.MissionManagers;
using SeparatistCrisis.Missions;
using SeparatistCrisis.Models;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.PartyVisuals;
using SeparatistCrisis.PatchTools;
using SeparatistCrisis.SetOverride;
using SeparatistCrisis.ShipMenu;
using SeparatistCrisis.Utils;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.IO;
using System.Linq;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Diamond;
using TaleWorlds.Engine;
using TaleWorlds.Engine.InputSystem;
using TaleWorlds.Engine.Options;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.ComponentInterfaces;
using TaleWorlds.MountAndBlade.CustomBattle;
using TaleWorlds.MountAndBlade.GameKeyCategory;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails;
using TaleWorlds.ObjectSystem;
using TaleWorlds.SaveSystem.Load;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis
{
    public sealed class SubModule : MBSubModuleBase
    {
        public static readonly string Version = $"v{typeof(SubModule).Assembly.GetName().Version!.ToString(3)}";
        public static readonly string Name = typeof(SubModule).Namespace!;
        public static readonly string DisplayName = new TextObject($"{{=MYz8nKqq}}{Name}.Core").ToString();
        public static readonly string MainHarmonyDomain = "bannerlord." + Name.ToLower(System.Globalization.CultureInfo.CurrentCulture);
        public static readonly string CampaignHarmonyDomain = MainHarmonyDomain + ".campaign";
        public static readonly string WidgetHarmonyDomain = MainHarmonyDomain + ".widgets";
        internal static readonly Color StdTextColor = Color.FromUint(0x00F16D26); // Orange

        public static readonly string SaberHarmonyDomain = MainHarmonyDomain + ".behaviors"; //Temporarily added to load Harmony Domain for LightsaberBehaviors.cs

        private bool _hasLoaded;

        internal static SubModule Instance { get; set; } = default!;

        readonly static PlatformDirectoryPath ConfigPath = EngineFilePaths.ConfigsPath + "/ModSettings/SeparatistCrisis";

        readonly static PlatformFilePath OptionsPath = new PlatformFilePath(SubModule.ConfigPath, "Options.json");

        public const int SAVE_ID = 0x5c0f75;

        protected override void OnSubModuleLoad()
        {
            base.OnSubModuleLoad();

            AppDomain.CurrentDomain.UnhandledException += SubModule.OnError;

            SubModule.Instance = this;
            SeparatistCrisis.GUI.SCSharedUITheme.Install();
            SeparatistCrisis.GUI.SCBannerCatalog.Install();
            PatchManager.ApplyMainPatches(MainHarmonyDomain);
            SeparatistCrisis.Patches.SCMenuMusic.Install();
            SeparatistCrisis.Patches.SCBannerPreviewSafety.Install();
            SeparatistCrisis.Patches.SCPreviewDiagnostics.Install();

            //Temporarily added to load Harmony Domain for LightsaberBehaviors.cs 
            Harmony swHarmony = new Harmony(SaberHarmonyDomain);
            swHarmony.UnpatchAll(swHarmony.Id);
            swHarmony.PatchAll();
            //-----------------------------------------------------------------


            // Register the four SC starting cultures before character creation is initialized.
            SeparatistCrisis.Patches.SCCultureRegistration.Install();

            // Optional cinematic video patch. Failures must never prevent Core from loading.
            MenuBackground.MenuBackgroundIntegration.TryInstall();

            var extender = UIExtender.Create(Name);
            extender.Register(typeof(SubModule).Assembly);
            extender.Enable();

            // Configure XML authority for exported Gauntlet prefabs.
            SeparatistCrisis.GUI.SCMainMenuXmlAuthority.Apply(extender);

            this.InitializeHotKeyManager();

            // Using the launcher.exe will reinitialize the hotkeys a 2nd time, overwriting our first init, where as using bannerlord.exe will only initialize it once during the startup screen.
            // This might cause async issues, if so opt for patching the methods in ViewSubModule
            Input.OnControllerTypeChanged = (Action<Input.ControllerTypes>)Delegate.Combine(Input.OnControllerTypeChanged, new Action<Input.ControllerTypes>(this.OnControllerTypeChanged));
            NativeOptions.OnNativeOptionChanged = (NativeOptions.OnNativeOptionChangedDelegate)Delegate.Combine(NativeOptions.OnNativeOptionChanged, new NativeOptions.OnNativeOptionChangedDelegate(this.OnNativeOptionChanged));
        }

        protected override void OnSubModuleUnloaded()
        {
            AppDomain.CurrentDomain.UnhandledException -= SubModule.OnError;
            Input.OnControllerTypeChanged -= this.OnControllerTypeChanged;
            NativeOptions.OnNativeOptionChanged -= this.OnNativeOptionChanged;
            SeparatistCrisis.Patches.SCMenuMusic.Uninstall();
            SeparatistCrisis.Patches.SCBannerPreviewSafety.Uninstall();
            SeparatistCrisis.Patches.SCPreviewDiagnostics.Uninstall();
            base.OnSubModuleUnloaded();
        }

        public override void OnMissionBehaviorInitialize(Mission mission)
        {
            base.OnMissionBehaviorInitialize(mission);
            mission.AddMissionBehavior(new LightsaberBehavior());   //Temporarily added to load Harmony Domain for LightsaberBehaviors.cs

            //if (mission != null)
            //    mission.AddMissionBehavior(new ForceAtmosphereLogic());
        }

        // When a new campaign has started or we continue a previous campaign
        protected override void OnBeforeGameStart(MBGameManager mbGameManager, List<string> disabledModules)
        {
            base.OnBeforeGameStart(mbGameManager, disabledModules);
        }

        public override void OnInitialState()
        {
            this.CreateSettingsDir();
            this.CopyShaders();
        }

        public override void OnGameLoaded(Game game, object initializerObject)
        {
            // This would go into the GameType.OnGameLoaded but we're not gonna create our own GameType
            // Should be fine here
            //SCCampaignObjectManager.Current.PreAfterLoad();
            //SCCampaignObjectManager.Current.AfterLoad();

            base.OnGameLoaded(game, initializerObject);
        }

        protected override void OnBeforeInitialModuleScreenSetAsRoot()
        {
            base.OnBeforeInitialModuleScreenSetAsRoot();

            if (!_hasLoaded)
            {
                _hasLoaded = true;

                InformationManager.DisplayMessage(new InformationMessage(new TextObject($"{{=hPERH3u4}}Loaded {{NAME}}").SetTextVariable("NAME", DisplayName).ToString(), StdTextColor));

                //ThumbnailCacheManager.InitializeManager();                
                ThumbnailCacheManager.Current.RegisterThumbnailCache(new ShipThumbnailCache(75));
            }
        }

        protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
        {
            base.OnGameStart(game, gameStarterObject);
            if (game != null && game.GameType is Campaign)
            {
                PatchManager.ApplyCampaignPatches(CampaignHarmonyDomain);
                SeparatistCrisis.Character.SCNarrativeInjector.Install();
                SeparatistCrisis.Map.SCGalaxyEnvironment.Install();
                SCSettlementGuardBehavior.Install();
                var gameStarter = (CampaignGameStarter) gameStarterObject;
                this.OnRegisterTypes();

            }
        }

        private void OnRegisterTypes()
        {
            MBObjectManager.Instance.RegisterType<SettlementGroup>("SettlementGroup", "SettlementGroups", SettlementGroup.TYPE_ID);
            MBObjectManager.Instance.RegisterType<SettlementGroupComponent>("SettlementGroupComponent", "SettlementGroupComponents", SettlementGroupComponent.TYPE_ID);
            MBObjectManager.Instance.RegisterType<SpaceShip>("SpaceShip", "SpaceShips", SpaceShip.TYPE_ID);
            MBObjectManager.Instance.RegisterType<AssignedSpaceShip>("AssignedSpaceShip", "AssignedSpaceShips", AssignedSpaceShip.TYPE_ID);
        }

        public override void RegisterSubModuleObjects(bool isSavedCampaign)
        {
            MBObjectManager.Instance.LoadXML("SettlementGroups", false);
            MBObjectManager.Instance.LoadXML("SpaceShips", false);
            MBObjectManager.Instance.LoadXML("AssignedSpaceShips", false);
        }

        public override void BeginGameStart(Game game)
        {
            if (game?.ObjectManager != null)
            {
                if (game.GameType is CustomGame || game.GameType is Campaign)
                {
                    game.ObjectManager.RegisterType<Blaster>("Blaster", "Blasters", Blaster.TYPE_ID, true);
                    game.ObjectManager.RegisterType<Ability>("Ability", "Abilities", Ability.TYPE_ID, true);
                    MBObjectManager.Instance.LoadXML("Blasters", false);
                    MBObjectManager.Instance.LoadXML("Abilities", false);
                }
            }
        }

        protected override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
        {
            if (game.GameType is Campaign)
            {
                CampaignGameStarter campaignGameStarter = gameStarterObject as CampaignGameStarter;
                this.AddBehaviors(campaignGameStarter, game);
                this.AddModels(campaignGameStarter);
                return;
            }
        }

        public override void OnGameInitializationFinished(Game game)
        {
            if (game?.ObjectManager != null)
            {
                // CustomGame loads the NPCCharacters near the end of the pipeline. We need to go after it for BasicCharacterObjects
                if (game.GameType is CustomGame || game.GameType is Campaign)
                {
                    game.ObjectManager.RegisterType<AbilityHero>("AbilityHero", "AbilityHeroes", AbilityHero.TYPE_ID, true);
                    game.ObjectManager.RegisterType<AssignedSet>("AssignedSet", "AssignedSets", AssignedSet.TYPE_ID, true);
                    MBObjectManager.Instance.LoadXML("AbilityHeroes", false);
                    MBObjectManager.Instance.LoadXML("AssignedSets", false);
                }

                // We override SandBoxSubModule's CampaignMissionManager assignment since our mod loads after SandBox
                if (game.GameType is Campaign)
                {
                    var campaign = (Campaign)game.GameType;
                    campaign.CampaignMissionManager = new SCCampaignMissionManager(campaign.CampaignMissionManager);
                }
            }
        }

        private T? GetGameModel<T>(IGameStarter gameStarterObject) where T : GameModel
        {
            var models = gameStarterObject.Models.ToArray();

            for (int index = models.Length - 1; index >= 0; --index)
            {
                if (models[index] is T gameModel1)
                    return gameModel1;
            }
            return default;
        }

        private void OnControllerTypeChanged(Input.ControllerTypes newType)
        {
            this.ReInitializeHotKeyManager();
        }

        private void OnNativeOptionChanged(NativeOptions.NativeOptionsType changedNativeOptionsType)
        {
            if (changedNativeOptionsType == NativeOptions.NativeOptionsType.EnableTouchpadMouse)
            {
                this.ReInitializeHotKeyManager();
            }
        }

        private void InitializeHotKeyManager()
        {
            Dictionary<string, GameKeyContext>.ValueCollection prevContexts = HotKeyManager.GetAllCategories();
            List<GameKeyContext> newContexts = prevContexts.ToList();

            newContexts.Add(new SCGameKeyContext());
            newContexts.Add(new SCCombatHotKeyCategory());

            HotKeyManager.RegisterInitialContexts(newContexts);
        }

        private void ReInitializeHotKeyManager()
        {
            this.InitializeHotKeyManager();
        }

        private void AddBehaviors(CampaignGameStarter gameStarter, Game game)
        {
            gameStarter.AddBehavior(new SeparatistCrisis.Character.SCCreationFallbackBehavior());
            gameStarter.AddBehavior(new SCMarketStockBehavior());
            gameStarter.AddBehavior(new SCSettlementGuardBehavior());
            gameStarter.AddBehavior(new SCRecruitmentBehavior());
            gameStarter.AddBehavior(new SCFactionIdentityBehavior());
            gameStarter.AddBehavior(new SCDesertVillageBehavior());
            gameStarter.AddBehavior(new SCSwampVillageBehavior());
            gameStarter.AddBehavior(new BountyHunting.BountyHunterBehavior());
            gameStarter.AddBehavior(new SCCampaignBehavior());
            gameStarter.AddBehavior(new SpaceShipCampaignBehavior());
        }

        private void AddModels(CampaignGameStarter gameStarter)
        {
            // We have the benefit of not having to support any other mods' models so we can start with a clean slate
            gameStarter.Models.RemoveAllOfType(typeof(InventoryCapacityModel));
            gameStarter.AddModel(new SCInventoryCapacityModel(new DefaultInventoryCapacityModel()));

            gameStarter.Models.RemoveAllOfType(typeof(PartySpeedModel));
            gameStarter.AddModel(new SCPartySpeedModel(new DefaultPartySpeedCalculatingModel()));

            gameStarter.Models.RemoveAllOfType(typeof(PartySizeLimitModel));
            gameStarter.AddModel(new SCPartySizeLimitModel(new DefaultPartySizeLimitModel()));
            gameStarter.AddModel(new SCVolunteerModel());
        }

        public override void OnGameEnd(Game game)
        {
            base.OnGameEnd(game);

            if (game != null && game.GameType is Campaign)
            {
                //PatchManager.RemoveCampaignPatches();// Not sure we should do this...
                SCCampaign.Current.OnDestroy();
            }

            // We could send out an event so the submodule doesn't need to know about the singletons
            SeparatistCrisis.Map.SCGalaxyEnvironment.Reset();
            SetAssignments.Instance.Dispose();
            DefaultShipAssignments.Instance.Dispose();
        }

        public static void OnError(object sender, UnhandledExceptionEventArgs args)
        {
            Exception e = (Exception)args.ExceptionObject;
            Console.WriteLine("MyHandler caught : " + e.Message);
            Console.WriteLine("Runtime terminating: {0}", args.IsTerminating);
        }

        public void CopyShaders()
        {
            // Need to set up a manager for the options instead of us reading it in everytime
            SCOptions settings = JsonConvert.DeserializeObject<SCOptions>(FileHelper.GetFileContentString(SubModule.OptionsPath)) ?? new SCOptions();
            if (settings.ShadersVersion != ModuleHelper.GetModuleInfo("SeparatistCrisis.Scenes").Version.ToString())
            {
                string modulePath = ModuleHelper.GetModuleFullPath("SeparatistCrisis.Scenes");
                string baseShadersPath = System.IO.Path.GetFullPath(System.IO.Path.GetDirectoryName(typeof(BasePath).Assembly.Location) + "/../../Shaders/Sources");
                string moduleShadersPath = System.IO.Path.GetFullPath(System.IO.Path.Combine(modulePath, "ModuleData/Shaders/Sources"));
                FileHelper.CopyDirectory(moduleShadersPath, baseShadersPath, true);
                this.UpdateShaderVersion();
            }
        }

        private static readonly object LockObj = new object();

        private void CreateSettingsDir()
        {
            try
            {
                lock (LockObj)
                {
                    //string settingsPath = SubModule.ConfigPath.Path;
                    string settingsPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        "Mount and Blade II Bannerlord",
                        "Configs",
                        "ModSettings",
                        "SeparatistCrisis");

                    if (!Directory.Exists(settingsPath))
                        Directory.CreateDirectory(settingsPath);

                    File.AppendAllText(System.IO.Path.Combine(settingsPath, "Options.json"), "");
                }
            }
            catch
            {
                Debug.PrintError("Couldn't create the ModSettings dir or the Options.json file");
            }
        }

        public void UpdateShaderVersion()
        {
            try
            {
                lock (LockObj)
                {
                    string settingsPath = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments),
                        "Mount and Blade II Bannerlord",
                        "Configs",
                        "ModSettings",
                        "SeparatistCrisis");
                    if (!Directory.Exists(settingsPath))
                        this.CreateSettingsDir();

                    if (File.Exists(SubModule.OptionsPath.FileFullPath))
                    {
                        SCOptions settings = JsonConvert.DeserializeObject<SCOptions>(FileHelper.GetFileContentString(SubModule.OptionsPath)) ?? new SCOptions();
                        settings.ShadersVersion = ModuleHelper.GetModuleInfo("SeparatistCrisis.Scenes").Version.ToString();
                        FileHelper.SaveFileString(SubModule.OptionsPath, JsonConvert.SerializeObject(settings));
                    }
                }
            }
            catch
            {
                Debug.PrintError("Couldn't update the options.json file with the shader information");
            }
        }

        protected override void OnApplicationTick(float dt)
        {
            base.OnApplicationTick(dt);
            SeparatistCrisis.GUI.SCLayoutRuntimeOverrides.Tick(dt);
        }
}
}
