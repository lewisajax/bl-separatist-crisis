using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Bannerlord.UIExtenderEx;
using HarmonyLib;
using SeparatistCrisis.Behaviors;
using SeparatistCrisis.BountyHunting;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.Character;
using SeparatistCrisis.Components;
using SeparatistCrisis.Extensions;
using SeparatistCrisis.GUI;
using SeparatistCrisis.InputSystem;
using SeparatistCrisis.Map;
using SeparatistCrisis.MenuBackground;
using SeparatistCrisis.MissionManagers;
using SeparatistCrisis.Models;
using SeparatistCrisis.ObjectTypes;
using SeparatistCrisis.PartyVisuals;
using SeparatistCrisis.PatchTools;
using SeparatistCrisis.Patches;
using SeparatistCrisis.SetOverride;
using SeparatistCrisis.ShipMenu;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.ComponentInterfaces;
using TaleWorlds.CampaignSystem.GameComponents;
using TaleWorlds.Core;
using TaleWorlds.Engine.Options;
using TaleWorlds.InputSystem;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.CustomBattle;
using TaleWorlds.MountAndBlade.View.Tableaus;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis;

public sealed class SubModule : MBSubModuleBase
{
	public static readonly string Version = "v" + typeof(SubModule).Assembly.GetName().Version.ToString(3);

	public static readonly string Name = typeof(SubModule).Namespace;

	public static readonly string DisplayName = new TextObject("{=MYz8nKqq}" + Name + ".Core").ToString();

	public static readonly string MainHarmonyDomain = "bannerlord." + Name.ToLower(CultureInfo.CurrentCulture);

	public static readonly string CampaignHarmonyDomain = MainHarmonyDomain + ".campaign";

	public static readonly string WidgetHarmonyDomain = MainHarmonyDomain + ".widgets";

	internal static readonly Color StdTextColor = Color.FromUint(15822118u);

	public static readonly string SaberHarmonyDomain = MainHarmonyDomain + ".behaviors";

	private bool _hasLoaded;

	public const int SAVE_ID = 6033269;

	internal static SubModule Instance { get; set; } = null;

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		AppDomain.CurrentDomain.UnhandledException += OnError;
		Instance = this;
		SCSharedUITheme.Install();
		SCSkillPresentation.Install();
		SCEquipmentCleanup.Install();
		SCBannerCatalog.Install();
		PatchManager.ApplyMainPatches(MainHarmonyDomain);
		SCMenuMusic.Install();
		SCBannerPreviewSafety.Install();
		SCPreviewDiagnostics.Install();
		try
		{
			SCBarcPreview.Install();
		}
		catch (Exception ex)
		{
			Debug.Print("[SC BARC preview] install failed " + ex);
		}
		Harmony harmony = new Harmony(SaberHarmonyDomain);
		harmony.UnpatchAll(harmony.Id);
		harmony.PatchAll();
		SCEscortCaravanCompatibility.Install();
		SCDroidCasualtyEngineering.Install();
		SCCultureRegistration.Install();
		MenuBackgroundIntegration.TryInstall();
		UIExtender uIExtender = UIExtender.Create(Name);
		uIExtender.Register(typeof(SubModule).Assembly);
		uIExtender.Enable();
		SCMainMenuXmlAuthority.Apply(uIExtender);
		InitializeHotKeyManager();
		Input.OnControllerTypeChanged = (Action<Input.ControllerTypes>)Delegate.Combine(Input.OnControllerTypeChanged, new Action<Input.ControllerTypes>(OnControllerTypeChanged));
		NativeOptions.OnNativeOptionChanged = (NativeOptions.OnNativeOptionChangedDelegate)Delegate.Combine(NativeOptions.OnNativeOptionChanged, new NativeOptions.OnNativeOptionChangedDelegate(OnNativeOptionChanged));
	}

	protected override void OnSubModuleUnloaded()
	{
		AppDomain.CurrentDomain.UnhandledException -= OnError;
		Input.OnControllerTypeChanged = (Action<Input.ControllerTypes>)Delegate.Remove(Input.OnControllerTypeChanged, new Action<Input.ControllerTypes>(OnControllerTypeChanged));
		NativeOptions.OnNativeOptionChanged = (NativeOptions.OnNativeOptionChangedDelegate)Delegate.Remove(NativeOptions.OnNativeOptionChanged, new NativeOptions.OnNativeOptionChangedDelegate(OnNativeOptionChanged));
		SCMenuMusic.Uninstall();
		SCBannerPreviewSafety.Uninstall();
		SCPreviewDiagnostics.Uninstall();
		base.OnSubModuleUnloaded();
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		base.OnMissionBehaviorInitialize(mission);
		mission.AddMissionBehavior(new LightsaberBehavior());
		if (mission.SceneName != null && mission.SceneName.IndexOf("hideout", StringComparison.OrdinalIgnoreCase) >= 0)
		{
			SCGalaxyEnvironment.Reset();
		}
	}

	protected override void OnBeforeGameStart(MBGameManager mbGameManager, List<string> disabledModules)
	{
		base.OnBeforeGameStart(mbGameManager, disabledModules);
	}

	public override void OnGameLoaded(Game game, object initializerObject)
	{
		base.OnGameLoaded(game, initializerObject);
	}

	protected override void OnBeforeInitialModuleScreenSetAsRoot()
	{
		base.OnBeforeInitialModuleScreenSetAsRoot();
		List<InitialStateOption> source = Module.CurrentModule.GetInitialStateOptions().ToList();
		if (source.Any((InitialStateOption option) => option.Id == "StoryModeNewGame"))
		{
			Module.CurrentModule.ClearStateOptions();
			foreach (InitialStateOption item in source.Where((InitialStateOption option) => option.Id != "StoryModeNewGame"))
			{
				Module.CurrentModule.AddInitialStateOption(item);
			}
		}
		if (!_hasLoaded)
		{
			_hasLoaded = true;
			InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=hPERH3u4}Loaded {NAME}").SetTextVariable("NAME", DisplayName).ToString(), StdTextColor));
			ThumbnailCacheManager.Current.RegisterThumbnailCache(new ShipThumbnailCache(75));
		}
	}

	protected override void OnGameStart(Game game, IGameStarter gameStarterObject)
	{
		base.OnGameStart(game, gameStarterObject);
		if (game != null && game.GameType is Campaign)
		{
			PatchManager.ApplyCampaignPatches(CampaignHarmonyDomain);
			SCNarrativeInjector.Install();
			SCCampaignSpawnCompatibility.Install();
			SCGalaxyEnvironment.Install();
			SCSettlementGuardBehavior.Install();
			CampaignGameStarter campaignGameStarter = (CampaignGameStarter)gameStarterObject;
			OnRegisterTypes();
		}
	}

	private void OnRegisterTypes()
	{
		MBObjectManager.Instance.RegisterType<SettlementGroup>("SettlementGroup", "SettlementGroups", 100u);
		MBObjectManager.Instance.RegisterType<SettlementGroupComponent>("SettlementGroupComponent", "SettlementGroupComponents", 101u);
		MBObjectManager.Instance.RegisterType<SpaceShip>("SpaceShip", "SpaceShips", 102u);
		MBObjectManager.Instance.RegisterType<AssignedSpaceShip>("AssignedSpaceShip", "AssignedSpaceShips", 103u);
	}

	public override void RegisterSubModuleObjects(bool isSavedCampaign)
	{
		MBObjectManager.Instance.LoadXML("SettlementGroups");
		MBObjectManager.Instance.LoadXML("SpaceShips");
		MBObjectManager.Instance.LoadXML("AssignedSpaceShips");
	}

	public override void BeginGameStart(Game game)
	{
		if (game?.ObjectManager != null && (game.GameType is CustomGame || game.GameType is Campaign))
		{
			game.ObjectManager.RegisterType<Blaster>("Blaster", "Blasters", 104u);
			game.ObjectManager.RegisterType<Ability>("Ability", "Abilities", 105u);
			MBObjectManager.Instance.LoadXML("Blasters");
			MBObjectManager.Instance.LoadXML("Abilities");
		}
	}

	protected override void InitializeGameStarter(Game game, IGameStarter gameStarterObject)
	{
		if (game.GameType is Campaign)
		{
			CampaignGameStarter gameStarter = gameStarterObject as CampaignGameStarter;
			AddBehaviors(gameStarter, game);
			AddModels(gameStarter);
		}
	}

	public override void OnGameInitializationFinished(Game game)
	{
		if (game?.ObjectManager != null && (game.GameType is Campaign || game.GameType is CustomGame))
		{
			SCEquipmentCleanup.PrepareDefinitions();
		}
		if (game?.ObjectManager != null)
		{
			if (game.GameType is CustomGame || game.GameType is Campaign)
			{
				game.ObjectManager.RegisterType<AbilityHero>("AbilityHero", "AbilityHeroes", 106u);
				game.ObjectManager.RegisterType<AssignedSet>("AssignedSet", "AssignedSets", 107u);
				MBObjectManager.Instance.LoadXML("AbilityHeroes");
				MBObjectManager.Instance.LoadXML("AssignedSets");
			}
			if (game.GameType is Campaign)
			{
				Campaign campaign = (Campaign)game.GameType;
				campaign.CampaignMissionManager = new SCCampaignMissionManager(campaign.CampaignMissionManager);
			}
		}
	}

	private T? GetGameModel<T>(IGameStarter gameStarterObject) where T : GameModel
	{
		GameModel[] array = gameStarterObject.Models.ToArray();
		for (int num = array.Length - 1; num >= 0; num--)
		{
			if (array[num] is T result)
			{
				return result;
			}
		}
		return null;
	}

	private void OnControllerTypeChanged(Input.ControllerTypes newType)
	{
		ReInitializeHotKeyManager();
	}

	private void OnNativeOptionChanged(NativeOptions.NativeOptionsType changedNativeOptionsType)
	{
		if (changedNativeOptionsType == NativeOptions.NativeOptionsType.EnableTouchpadMouse)
		{
			ReInitializeHotKeyManager();
		}
	}

	private void InitializeHotKeyManager()
	{
		Dictionary<string, GameKeyContext>.ValueCollection allCategories = HotKeyManager.GetAllCategories();
		List<GameKeyContext> list = allCategories.ToList();
		list.Add(new SCGameKeyContext());
		list.Add(new SCCombatHotKeyCategory());
		HotKeyManager.RegisterInitialContexts(list);
	}

	private void ReInitializeHotKeyManager()
	{
		InitializeHotKeyManager();
	}

	private void AddBehaviors(CampaignGameStarter gameStarter, Game game)
	{
		gameStarter.AddBehavior(new SCCreationFallbackBehavior());
		gameStarter.AddBehavior(new SCMarketStockBehavior());
		gameStarter.AddBehavior(new SCEquipmentCleanup());
		gameStarter.AddBehavior(new SCSettlementGuardBehavior());
		gameStarter.AddBehavior(new SCRecruitmentBehavior());
		gameStarter.AddBehavior(new SCFactionIdentityBehavior());
		gameStarter.AddBehavior(new SCDesertVillageBehavior());
		gameStarter.AddBehavior(new SCSwampVillageBehavior());
		gameStarter.AddBehavior(new BountyHunterBehavior());
		gameStarter.AddBehavior(new SCCampaignBehavior());
		gameStarter.AddBehavior(new SpaceShipCampaignBehavior());
	}

	private void AddModels(CampaignGameStarter gameStarter)
	{
		gameStarter.Models.RemoveAllOfType(typeof(InventoryCapacityModel));
		gameStarter.AddModel(new SCInventoryCapacityModel(new DefaultInventoryCapacityModel()));
		gameStarter.Models.RemoveAllOfType(typeof(PartySpeedModel));
		gameStarter.AddModel(new SCPartySpeedModel(new DefaultPartySpeedCalculatingModel()));
		gameStarter.Models.RemoveAllOfType(typeof(PartySizeLimitModel));
		gameStarter.AddModel(new SCPartySizeLimitModel(new DefaultPartySizeLimitModel()));
		gameStarter.AddModel(new SCVolunteerModel());
		gameStarter.Models.RemoveAllOfType(typeof(MapVisibilityModel));
		gameStarter.AddModel(new SCMapVisibilityModel());
	}

	public override void OnGameEnd(Game game)
	{
		base.OnGameEnd(game);
		if (game != null && game.GameType is Campaign)
		{
			SCCampaign.Current.OnDestroy();
		}
		SCGalaxyEnvironment.Reset();
		SetAssignments.Instance.Dispose();
		DefaultShipAssignments.Instance.Dispose();
	}

	public static void OnError(object sender, UnhandledExceptionEventArgs args)
	{
		Exception ex = (Exception)args.ExceptionObject;
		Console.WriteLine("MyHandler caught : " + ex.Message);
		Console.WriteLine("Runtime terminating: {0}", args.IsTerminating);
	}

	protected override void OnApplicationTick(float dt)
	{
		base.OnApplicationTick(dt);
	}
}
