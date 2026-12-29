using System;
using SeparatistCrisis.Behaviors;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.Library;

namespace SeparatistCrisis.GunshipTest;

public sealed class CommandDefenseCampaign : CampaignBehaviorBase
{
	private float nextDay;

	private bool outstanding;

	private const float Cooldown = 25f;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Register);
	}

	public override void SyncData(IDataStore data)
	{
		data.SyncData("sc_command_defense_next_day", ref nextDay);
		data.SyncData("sc_command_defense_outstanding", ref outstanding);
	}

	private void Register(CampaignGameStarter starter)
	{
		outstanding = false;
		try
		{
			SCFactionShipRefresh.Refresh();
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Fleet refresh] " + ex);
		}
	}

	private void Start()
	{
		if (outstanding || CampaignTime.Now.ToDays < (double)nextDay)
		{
			return;
		}
		outstanding = true;
		try
		{
			CommandDefenseMission.Open(Succeeded, Finished);
			nextDay = (float)CampaignTime.Now.ToDays + 25f;
		}
		catch (Exception ex)
		{
			outstanding = false;
			InformationManager.DisplayMessage(new InformationMessage("Operation could not start: " + ex.Message));
			Debug.Print("[SC Operation] " + ex);
		}
	}

	private void Succeeded()
	{
		GiveGoldAction.ApplyBetweenCharacters(null, Hero.MainHero, 15000);
		InformationManager.DisplayMessage(new InformationMessage("Republic Command secured. Contract reward: 15,000 credits."));
	}

	private void Finished()
	{
		outstanding = false;
	}
}
