using System.IO;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.ModuleManager;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Scenes;

public sealed class SubModule : MBSubModuleBase
{
	public static readonly string Version = "v" + typeof(SubModule).Assembly.GetName().Version.ToString(3);

	public static readonly string Name = typeof(SubModule).Namespace;

	public static readonly string DisplayName = new TextObject("{=MYz8nKqq}" + Name).ToString();

	internal static readonly Color StdTextColor = Color.FromUint(15822118u);

	private bool _hasLoaded;

	internal static SubModule Instance { get; set; } = null;

	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		Instance = this;
		TownEntryCasualtyGuard.Install();
	}

	protected override void OnSubModuleUnloaded()
	{
		base.OnSubModuleUnloaded();
	}

	public override void OnMissionBehaviorInitialize(Mission mission)
	{
		base.OnMissionBehaviorInitialize(mission);
	}

	protected override void OnBeforeInitialModuleScreenSetAsRoot()
	{
		base.OnBeforeInitialModuleScreenSetAsRoot();
		if (!_hasLoaded)
		{
			_hasLoaded = true;
			InformationManager.DisplayMessage(new InformationMessage(new TextObject("{=hPERH3u4}Loaded {NAME}").SetTextVariable("NAME", DisplayName).ToString(), StdTextColor));
		}
	}

	private void TransferShaders(string moduleName)
	{
		string moduleFullPath = ModuleHelper.GetModuleFullPath(moduleName);
		if (moduleFullPath == null || moduleFullPath.Length <= 0)
		{
			MBDebug.Print("Could not find the module path.");
			return;
		}
		if (System.IO.Path.GetDirectoryName(System.IO.Path.Combine(typeof(BasePath).Assembly.Location, "/../../Shaders")) == null)
		{
			MBDebug.Print("There is no Shaders folder to be found in the base game directory.");
			return;
		}
		string[] directories = Directory.GetDirectories(System.IO.Path.Combine(moduleFullPath, "/ModuleData/Shaders"));
		for (int i = 0; i < directories.Length; i++)
		{
			InformationManager.DisplayMessage(new InformationMessage(directories[i] ?? "", StdTextColor));
		}
	}
}
