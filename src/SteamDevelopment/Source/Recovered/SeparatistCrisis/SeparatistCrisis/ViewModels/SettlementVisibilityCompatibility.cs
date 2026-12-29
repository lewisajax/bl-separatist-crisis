using System;
using System.Reflection;
using TaleWorlds.CampaignSystem.Settlements;

namespace SeparatistCrisis.ViewModels;

internal static class SettlementVisibilityCompatibility
{
	internal static bool IsSpottedOrVisible(Settlement settlement)
	{
		if (settlement == null)
		{
			return false;
		}
		object obj = (settlement.IsHideout ? settlement.Hideout : settlement.SettlementComponent);
		if (obj != null)
		{
			PropertyInfo property = obj.GetType().GetProperty("IsSpotted", BindingFlags.Instance | BindingFlags.Public);
			if (property != null && property.PropertyType == typeof(bool) && property.GetIndexParameters().Length == 0)
			{
				try
				{
					return (bool)property.GetValue(obj, null);
				}
				catch (TargetInvocationException)
				{
				}
				catch (MemberAccessException)
				{
				}
			}
		}
		return settlement.IsVisible;
	}
}
