using System;
using System.Linq;
using TaleWorlds.CampaignSystem;

namespace SCSiegeDefence;

internal sealed class SpecialistCampaign : CampaignBehaviorBase
{
	private bool migrated;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Session);
	}

	public override void SyncData(IDataStore store)
	{
		store.SyncData("sc_native_specialist_migrated", ref migrated);
	}

	private void Session(CampaignGameStarter s)
	{
		try
		{
			if (SpecialistSkills.Heavy == null)
			{
				return;
			}
			SpecialistSkills.Rebuild();
			if (migrated)
			{
				return;
			}
			foreach (Hero item in Hero.AllAliveHeroes.ToList())
			{
				SpecialistSkills.SeedHero(item);
			}
			migrated = true;
		}
		catch (Exception ex)
		{
			Hooks.Log("Specialist session: " + ex);
		}
	}
}
