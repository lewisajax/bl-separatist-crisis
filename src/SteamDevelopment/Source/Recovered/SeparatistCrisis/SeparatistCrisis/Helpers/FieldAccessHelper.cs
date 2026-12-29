using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Actions;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.LogEntries;
using TaleWorlds.CampaignSystem.Party;

namespace SeparatistCrisis.Helpers;

internal static class FieldAccessHelper
{
	public static readonly AccessTools.FieldRef<PlayerEncounter, PartyBase> PlayerEncounterAttackerPartyByRef = AccessTools.FieldRefAccess<PlayerEncounter, PartyBase>("_attackerParty");

	public static readonly AccessTools.FieldRef<PlayerEncounter, PartyBase> PlayerEncounterDefenderPartyByRef = AccessTools.FieldRefAccess<PlayerEncounter, PartyBase>("_defenderParty");

	public static readonly AccessTools.StructFieldRef<CampaignTime, long> CampaignTimeNumTicksByRef = AccessTools.StructFieldRefAccess<CampaignTime, long>("_numTicks");

	public static readonly AccessTools.FieldRef<CharacterKilledLogEntry, KillCharacterAction.KillCharacterActionDetail> CharacterKilledLogEntryActionDetailByRef = AccessTools.FieldRefAccess<CharacterKilledLogEntry, KillCharacterAction.KillCharacterActionDetail>("_actionDetail");
}
