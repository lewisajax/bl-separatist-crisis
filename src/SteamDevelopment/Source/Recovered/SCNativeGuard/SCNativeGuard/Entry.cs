using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SCNativeGuard;

public sealed class Entry : MBSubModuleBase
{
	protected override void OnSubModuleLoad()
	{
		base.OnSubModuleLoad();
		WeaponsQuest.Install();
		NavMeshGuard.Install();
		NarrativeParentSpacingGuard.Install();
		VehicleAudioGuard.Install();
		PlanetPerimeter.Install();
	}

	protected override void OnGameStart(Game game, IGameStarter starter)
	{
		base.OnGameStart(game, starter);
		if (starter is CampaignGameStarter campaignGameStarter)
		{
			campaignGameStarter.AddModel(new Longevity());
		}
		PlanetPerimeter.Register(starter);
	}

	public override void OnMissionBehaviorInitialize(Mission m)
	{
		base.OnMissionBehaviorInitialize(m);
		GunshipQueueScheduler.Install();
		if (GameNetwork.IsMultiplayer)
		{
			return;
		}
		VehicleDeploymentLifecycle.Install();
		VehicleDeploymentSlots.Install();
		BlasterAudioOwnership.Install();
		VehicleDeploymentProfile.Install();
		int num = 0;
		string[] array = new string[3] { "sc_force_saber_blue", "sc_force_saber_green", "sc_force_saber_yellow" };
		foreach (string objectName in array)
		{
			ItemObject itemObject = MBObjectManager.Instance.GetObject<ItemObject>(objectName);
			if (itemObject == null || itemObject.Weapons == null)
			{
				continue;
			}
			foreach (WeaponComponentData weapon in itemObject.Weapons)
			{
				weapon.WeaponFlags |= WeaponFlags.CanBlockRanged;
				num++;
			}
		}
		if (num > 0)
		{
			m.AddMissionBehavior(new Defense());
		}
		m.AddMissionBehavior(new StraightBolts());
		Debug.Print("[SC Native Guard] ranged block usages=" + num);
	}
}
