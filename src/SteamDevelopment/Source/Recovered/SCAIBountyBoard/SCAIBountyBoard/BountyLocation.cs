using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using SandBox.Missions.MissionLogics;
using SeparatistCrisis.BountyHunting;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Encounters;
using TaleWorlds.CampaignSystem.Party;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.CampaignSystem.Settlements.Locations;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ObjectSystem;

namespace SCAIBountyBoard;

internal static class BountyLocation
{
	private static Mission owner;

	private static Location locationOwner;

	private static List<LocationCharacter> prepared;

	private static bool checkedSpawns;

	private static MethodInfo createCharacter;

	private static List<BountyTarget> Entries(BountyHunterBehavior b)
	{
		return AccessTools.Field(typeof(BountyHunterBehavior), "_activeBounties").GetValue(b) as List<BountyTarget>;
	}

	public static void Install()
	{
		//IL_0005: Unknown result type (might be due to invalid IL or missing references)
		//IL_000b: Expected Obj, but got Unknown
		//IL_0065: Unknown result type (might be due to invalid IL or missing references)
		//IL_0072: Expected Obj, but got Unknown
		//IL_009b: Unknown result type (might be due to invalid IL or missing references)
		//IL_00a7: Expected Obj, but got Unknown
		//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
		//IL_00dc: Expected Obj, but got Unknown
		//IL_011b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0121: Expected Obj, but got Unknown
		//IL_0149: Unknown result type (might be due to invalid IL or missing references)
		//IL_0155: Expected Obj, but got Unknown
		Harmony val = new Harmony("sc.bounty.location.repair");
		try
		{
			createCharacter = AccessTools.Method(typeof(BountyHunterBehavior), "CreateLocationCharacter", (Type[])null, (Type[])null);
			if (createCharacter == null)
			{
				throw new MissingMethodException("CreateLocationCharacter");
			}
			val.Patch((MethodBase)AccessTools.Method(typeof(BountyHunterBehavior), "OnMissionStarted", (Type[])null, (Type[])null), new HarmonyMethod(typeof(BountyLocation), "PrepareMission", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeof(BountyHunterBehavior), "OnSettlementEntered", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(BountyLocation), "Entered", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeof(MissionAgentHandler), "OnMissionTick", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(BountyLocation), "CheckSpawns", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch (Exception ex)
		{
			val.UnpatchAll(val.Id);
			Debug.Print("[SC Bounty] Location repair install error: " + ex);
		}
		Harmony val2 = new Harmony("sc.campaign.planet.approach");
		try
		{
			val2.Patch((MethodBase)AccessTools.Method(typeof(PartyBase), "GetEncounterTargetPoint", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(BountyLocation), "Approach", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
		}
		catch (Exception ex2)
		{
			val2.UnpatchAll(val2.Id);
			Debug.Print("[SC Planets] Landing radius install error: " + ex2);
		}
	}

	private static bool Active(BountyTarget b, Settlement s)
	{
		if (b != null && !b.IsPlayerBounty && b.Status == BountyStatus.Active && !b.IsExpired && b.TargetHero != null && b.TargetHero.IsAlive && !b.TargetHero.IsPrisoner)
		{
			return b.TargetSettlementId == s.StringId;
		}
		return false;
	}

	private static void Migrate(BountyTarget b, Settlement s)
	{
		if (!b.IsAlleyBounty || !s.IsTown)
		{
			return;
		}
		foreach (Alley alley in s.Alleys)
		{
			if (alley.Tag == b.AlleyTag && alley.Owner == b.TargetHero)
			{
				alley.SetOwner(null);
				break;
			}
		}
		if (b.ThugCharacterIds == null)
		{
			b.ThugCharacterIds = new MBList<string>();
		}
		if (b.ThugCharacterIds.Count == 0 && !string.IsNullOrEmpty(b.TroopId))
		{
			CharacterObject characterObject = MBObjectManager.Instance.GetObject<CharacterObject>(b.TroopId);
			if (characterObject != null)
			{
				for (int i = 0; i < Math.Min(12, b.GuardPartySize); i++)
				{
					b.ThugCharacterIds.Add(characterObject.StringId);
				}
			}
		}
		b.IsAlleyBounty = false;
		b.AlleyTag = null;
		b.IsTavernBounty = true;
		b.IsInSettlementBounty = false;
		b.Description = "The target is hiding in the cantina with hired guards. Go to the tavern district and confront them.";
	}

	public static void Entered(BountyHunterBehavior __instance, MobileParty party, Settlement settlement)
	{
		if (party != MobileParty.MainParty || settlement == null)
		{
			return;
		}
		try
		{
			List<BountyTarget> list = Entries(__instance);
			if (list == null)
			{
				return;
			}
			BountyTarget[] array = list.ToArray();
			foreach (BountyTarget bountyTarget in array)
			{
				if (Active(bountyTarget, settlement))
				{
					Migrate(bountyTarget, settlement);
					if ((bountyTarget.IsTracked || (bountyTarget.AssociatedQuest != null && bountyTarget.AssociatedQuest.IsOngoing)) && (bountyTarget.IsTavernBounty || bountyTarget.IsInSettlementBounty))
					{
						InformationManager.DisplayMessage(new InformationMessage("Bounty: " + bountyTarget.TargetHero.Name?.ToString() + " is on this planet. " + (bountyTarget.IsTavernBounty ? "Go to the tavern district (cantina)." : "Take a walk around the settlement center.") + " Look for the marked target."));
					}
				}
			}
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Bounty] Settlement hint error: " + ex);
		}
	}

	private static LocationCharacter Existing(Location l, CharacterObject c)
	{
		foreach (LocationCharacter character in l.GetCharacterList())
		{
			if (character.Character == c)
			{
				return character;
			}
		}
		return null;
	}

	private static LocationCharacter NewCharacter(Location l, CharacterObject c, bool target)
	{
		if (c == null)
		{
			return null;
		}
		LocationCharacter locationCharacter = (target ? Existing(l, c) : null);
		if (locationCharacter == null)
		{
			locationCharacter = (LocationCharacter)createCharacter.Invoke(null, new object[1] { c });
			if (locationCharacter == null)
			{
				return null;
			}
			l.AddCharacter(locationCharacter);
		}
		locationCharacter.SpecialTargetTag = "npc_common_limited";
		locationCharacter.ForceSpawnInSpecialTargetTag = false;
		locationCharacter.IsVisualTracked = target;
		return locationCharacter;
	}

	private static void Populate(BountyHunterBehavior behavior, Mission mission, Location l, Settlement s)
	{
		if (owner == mission && locationOwner == l && prepared != null)
		{
			return;
		}
		owner = mission;
		locationOwner = l;
		checkedSpawns = false;
		prepared = new List<LocationCharacter>();
		List<BountyTarget> list = Entries(behavior);
		if (list == null)
		{
			return;
		}
		BountyTarget[] array = list.ToArray();
		foreach (BountyTarget bountyTarget in array)
		{
			if (!Active(bountyTarget, s))
			{
				continue;
			}
			bool isAlleyBounty = bountyTarget.IsAlleyBounty;
			Migrate(bountyTarget, s);
			if (isAlleyBounty && bountyTarget.IsTavernBounty && (bountyTarget.IsTracked || (bountyTarget.AssociatedQuest != null && bountyTarget.AssociatedQuest.IsOngoing)))
			{
				InformationManager.DisplayMessage(new InformationMessage("Bounty location updated: " + bountyTarget.TargetHero.Name?.ToString() + " is hiding in the cantina (tavern district)."));
			}
			bool flag = bountyTarget.IsTavernBounty && l.StringId == "tavern";
			bool flag2 = bountyTarget.IsInSettlementBounty && (l.StringId == "center" || l.StringId == "village_center");
			if (!flag && !flag2)
			{
				continue;
			}
			LocationCharacter locationCharacter = NewCharacter(l, bountyTarget.TargetHero.CharacterObject, target: true);
			if (locationCharacter != null)
			{
				prepared.Add(locationCharacter);
			}
			if (!flag || bountyTarget.ThugCharacterIds == null)
			{
				continue;
			}
			foreach (string thugCharacterId in bountyTarget.ThugCharacterIds)
			{
				LocationCharacter locationCharacter2 = NewCharacter(l, MBObjectManager.Instance.GetObject<CharacterObject>(thugCharacterId), target: false);
				if (locationCharacter2 != null)
				{
					prepared.Add(locationCharacter2);
				}
			}
		}
	}

	public static bool PrepareMission(BountyHunterBehavior __instance, IMission mission)
	{
		try
		{
			if (CampaignMission.Current == null || CampaignMission.Current.Location == null || PlayerEncounter.LocationEncounter == null)
			{
				return false;
			}
			Location location = CampaignMission.Current.Location;
			Settlement settlement = PlayerEncounter.LocationEncounter.Settlement;
			if (settlement != null && mission is Mission mission2)
			{
				Populate(__instance, mission2, location, settlement);
			}
			return false;
		}
		catch (Exception ex)
		{
			Debug.Print("[SC Bounty] Location setup error: " + ex);
			return false;
		}
	}

	private static Agent FindAgent(Mission m, LocationCharacter lc)
	{
		foreach (Agent agent in m.Agents)
		{
			if (agent != null && agent.IsActive() && (agent.Origin == lc.AgentOrigin || (lc.Character.IsHero && agent.Character == lc.Character)))
			{
				return agent;
			}
		}
		return null;
	}

	private static bool FindFrame(Mission m, Agent player, int offset, out MatrixFrame frame)
	{
		frame = player.Frame;
		PathFaceRecord record = PathFaceRecord.NullFaceRecord;
		m.Scene.GetNavMeshFaceIndex(ref record, player.Position, checkIfDisabled: true);
		if (!record.IsValid())
		{
			return false;
		}
		for (int i = 0; i < 16; i++)
		{
			double num = (double)((i + offset * 3) % 16) * Math.PI / 8.0;
			float num2 = ((i < 8) ? 2.3f : 3.4f);
			Vec3 vec = player.Position + new Vec3((float)Math.Cos(num) * num2, (float)Math.Sin(num) * num2);
			float groundHeightAtPosition = m.Scene.GetGroundHeightAtPosition(vec);
			if (float.IsNaN(groundHeightAtPosition) || Math.Abs(groundHeightAtPosition - player.Position.z) > 1.25f)
			{
				continue;
			}
			vec.z = groundHeightAtPosition;
			PathFaceRecord record2 = PathFaceRecord.NullFaceRecord;
			m.Scene.GetNavMeshFaceIndex(ref record2, vec, checkIfDisabled: true);
			if (!record2.IsValid() || (record2.FaceIndex != record.FaceIndex && !m.Scene.DoesPathExistBetweenFaces(record.FaceIndex, record2.FaceIndex, ignoreDisabled: false)))
			{
				continue;
			}
			bool flag = true;
			foreach (Agent agent in m.Agents)
			{
				if (agent != null && agent.IsActive() && (agent.Position - vec).LengthSquared < 0.75f)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				frame.origin = vec;
				return true;
			}
		}
		return false;
	}

	public static void CheckSpawns(MissionAgentHandler __instance)
	{
		Mission mission = ((MissionBehavior)(object)__instance).Mission;
		if (mission == null || mission.MainAgent == null || !mission.MainAgent.IsActive() || mission.CurrentTime < 2f || Campaign.Current == null || CampaignMission.Current == null || CampaignMission.Current.Location == null || PlayerEncounter.LocationEncounter == null)
		{
			return;
		}
		Location location = CampaignMission.Current.Location;
		if ((location.StringId != "center" && location.StringId != "village_center" && location.StringId != "tavern") || (owner == mission && locationOwner == location && checkedSpawns))
		{
			return;
		}
		try
		{
			BountyHunterBehavior campaignBehavior = Campaign.Current.GetCampaignBehavior<BountyHunterBehavior>();
			if (campaignBehavior == null)
			{
				return;
			}
			Settlement settlement = PlayerEncounter.LocationEncounter.Settlement;
			if (settlement == null)
			{
				return;
			}
			Populate(campaignBehavior, mission, location, settlement);
			checkedSpawns = true;
			int num = 0;
			foreach (LocationCharacter item in prepared)
			{
				Agent agent = FindAgent(mission, item);
				if (agent == null)
				{
					if (!location.ContainsCharacter(item))
					{
						location.AddCharacter(item);
					}
					agent = __instance.SpawnDefaultLocationCharacter(item, false);
					if (agent == null && FindFrame(mission, mission.MainAgent, num, out var frame))
					{
						agent = __instance.SpawnWanderingAgentWithInitialFrame(item, frame, WeakGameEntity.Invalid, true, false);
					}
				}
				if (item.IsVisualTracked && agent != null)
				{
					VisualTrackerMissionBehavior missionBehavior = mission.GetMissionBehavior<VisualTrackerMissionBehavior>();
					if (missionBehavior != null)
					{
						missionBehavior.RegisterLocalOnlyObject((ITrackableBase)agent);
					}
				}
				if (item.IsVisualTracked && agent == null)
				{
					InformationManager.DisplayMessage(new InformationMessage("Bounty target could not spawn safely. Leave the scene and re-enter to try another entry point."));
				}
				num++;
			}
		}
		catch (Exception ex)
		{
			checkedSpawns = true;
			Debug.Print("[SC Bounty] Location spawn error: " + ex);
		}
	}

	public static void Approach(MobileParty mobileParty, ref CampaignVec2 targetPoint, ref float neededMaximumDistanceForEncountering)
	{
		if (mobileParty == null || !mobileParty.IsMainParty || mobileParty.ShortTermBehavior != AiBehavior.GoToSettlement || mobileParty.IsTargetingPort || mobileParty.IsCurrentlyAtSea || mobileParty.IsTransitionInProgress || mobileParty.CurrentSettlement != null)
		{
			return;
		}
		Settlement shortTermTargetSettlement = mobileParty.ShortTermTargetSettlement;
		if (shortTermTargetSettlement != null && mobileParty.TargetSettlement == shortTermTargetSettlement && !shortTermTargetSettlement.IsHideout && (shortTermTargetSettlement.IsTown || shortTermTargetSettlement.IsCastle || shortTermTargetSettlement.IsVillage))
		{
			targetPoint = shortTermTargetSettlement.Position;
			float val = neededMaximumDistanceForEncountering;
			float val2;
			if (shortTermTargetSettlement.IsTown)
			{
				val2 = 3f;
			}
			else
			{
				val2 = (shortTermTargetSettlement.IsCastle ? 2.5f : 1.75f);
			}
			neededMaximumDistanceForEncountering = Math.Max(val, val2);
		}
	}
}
