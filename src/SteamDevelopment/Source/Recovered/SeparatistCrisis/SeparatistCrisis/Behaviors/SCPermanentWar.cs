using TaleWorlds.CampaignSystem;

namespace SeparatistCrisis.Behaviors;

public static class SCPermanentWar
{
	public static bool IsLockedIds(string first, string second)
	{
		if (!(first == "galactic_republic") || !(second == "separatist"))
		{
			if (first == "separatist")
			{
				return second == "galactic_republic";
			}
			return false;
		}
		return true;
	}

	public static bool IsLockedPair(IFaction first, IFaction second)
	{
		if (first != null && second != null && first.IsKingdomFaction && second.IsKingdomFaction && !first.IsEliminated && !second.IsEliminated)
		{
			return IsLockedIds(first.StringId, second.StringId);
		}
		return false;
	}

	public static bool ConstantWarPrefix(IFaction faction1, IFaction faction2, ref bool __result)
	{
		if (!IsLockedPair(faction1, faction2))
		{
			return true;
		}
		__result = true;
		return false;
	}

	public static bool PeacePrefix(IFaction faction1, IFaction faction2)
	{
		return !IsLockedPair(faction1, faction2);
	}

	public static bool AlliancePrefix(Kingdom proposerKingdom, Kingdom receiverKingdom)
	{
		return !IsLockedPair(proposerKingdom, receiverKingdom);
	}

	public static void Install()
	{
	}

	public static void EnsureWar()
	{
	}
}
