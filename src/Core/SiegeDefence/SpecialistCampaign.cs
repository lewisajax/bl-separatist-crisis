using System;
using System.Linq;
using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.SiegeDefence
{
	internal sealed class SpecialistCampaign : CampaignBehaviorBase
	{
		private bool migrated; private bool specializationV1;

		public override void RegisterEvents()
		{
			CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, Session);
		}

		public override void SyncData(IDataStore store)
		{
			store.SyncData("sc_native_specialist_migrated", ref migrated); store.SyncData("sc_specialization_v1", ref specializationV1);
		}

		private void Session(CampaignGameStarter s)
		{
			try
			{
				if (SpecialistSkills.Heavy == null)
				{
					return;
				}
				SpecialistSkills.Rebuild(); if (!specializationV1) { foreach (Hero hero in Hero.AllAliveHeroes.ToList()) Specialization.InitializeHero(hero, migrated); specializationV1 = true; Hooks.Log("Specialization migration complete; native Smithing independent."); }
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
}
