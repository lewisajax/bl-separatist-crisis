using System;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.HideoutCulture
{
	public sealed class Entry : MBSubModuleBase
	{
		protected override void OnSubModuleLoad()
		{
			//IL_003a: Unknown result type (might be due to invalid IL or missing references)
			//IL_0050: Unknown result type (might be due to invalid IL or missing references)
			//IL_005d: Expected Obj, but got Unknown
			base.OnSubModuleLoad();
			Type type = AccessTools.TypeByName("TaleWorlds.CampaignSystem.CampaignBehaviors.BanditSpawnCampaignBehavior");
			MethodInfo methodInfo = ((type == null) ? null : AccessTools.Method(type, "CacheHideouts", (Type[])null, (Type[])null));
			if (!(methodInfo == null))
			{
				new Harmony("separatistcrisis.hideoutculture").Patch((MethodBase)methodInfo, new HarmonyMethod(typeof(Entry), "RepairDeclaredCulture", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
		}

		public static void RepairDeclaredCulture()
		{
			CultureObject cultureObject = MBObjectManager.Instance.GetObject<CultureObject>("mountain_bandits");
			if (cultureObject == null)
			{
				return;
			}
			foreach (Hideout item in Hideout.All)
			{
				Settlement settlement = item.Settlement;
				if (settlement != null && settlement.StringId.StartsWith("hideout_trandoshan_", StringComparison.Ordinal) && settlement.Culture != cultureObject)
				{
					settlement.Culture = cultureObject;
					Debug.Print("[SC Hideout Culture] corrected " + settlement.StringId);
				}
			}
		}
	}
}
