using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Behaviors;

public class LightsaberSounds
{
	internal static readonly Color StdTextColor = Color.FromUint(15822118u);

	public string saberOn = "sabersounds/ltsaberon01";

	public string saberOff = "sabersounds/ltsaberoff01";

	public string saberHum = "sabersounds/ltsaberhum01";

	public List<BoneBodyPartType> BoneRegionUp = new List<BoneBodyPartType>
	{
		BoneBodyPartType.Head,
		BoneBodyPartType.Neck
	};

	public List<BoneBodyPartType> BoneRegionCenter = new List<BoneBodyPartType>
	{
		BoneBodyPartType.Chest,
		BoneBodyPartType.Abdomen,
		BoneBodyPartType.ShoulderLeft,
		BoneBodyPartType.ShoulderRight
	};

	public List<string> saberActionIndexCacheStrings = new List<string>
	{
		"act_defend_up_1h_parry_light", "act_defend_forward_1h_parry_light", "act_defend_right_1h_parry_light", "act_defend_left_1h_parry_light", "act_defend_up_2h_parry_light", "act_defend_forward_2h_parry_light", "act_defend_right_2h_parry_light", "act_defend_left_2h_parry_light", "act_defend_up_1h_parry_light_left_stance", "act_defend_forward_1h_parry_light_left_stance",
		"act_defend_right_1h_parry_light_left_stance", "act_defend_left_1h_parry_light_left_stance", "act_defend_up_2h_parry_light_left_stance", "act_defend_forward_2h_parry_light_left_stance", "act_defend_right_2h_parry_light_left_stance", "act_defend_left_2h_parry_light_left_stance"
	};

	public List<string> saberHitList = new List<string> { "sabersounds/ltsaberhit02", "sabersounds/ltsaberhit03", "sabersounds/ltsaberhit07", "sabersounds/ltsaberhit15", "sabersounds/ltsaberbodyhit01" };

	public List<string> saberSwingList = new List<string> { "sabersounds/ltsaberswing01", "sabersounds/ltsaberswing02", "sabersounds/ltsaberswing03", "sabersounds/ltsaberswing04", "sabersounds/ltsaberswing05", "sabersounds/ltsaberswing06", "sabersounds/ltsaberswing07", "sabersounds/ltsaberswing08", "sabersounds/ltsaberswingdbl01" };

	public List<string> saberDeflectList = new List<string> { "sabersounds/ltsaberdeflect01", "sabersounds/ltsaberdeflect02", "sabersounds/ltsaberdeflect03", "sabersounds/ltsaberdeflect04", "sabersounds/ltsaberdeflect05", "sabersounds/ltsaberdeflect06", "sabersounds/ltsaberdeflect07", "sabersounds/ltsaberdeflect08", "sabersounds/ltsaberdeflect09", "sabersounds/ltsaberdeflect10" };

	public List<string> saberWeaponDescriptions = new List<string> { "Lightsaber", "LightsaberBastardSword", "LightsaberTwoHanded" };

	private string Anim_ManuallyAssignDeflectAnimation(string parryActionStr)
	{
		string text = "";
		Random random = new Random();
		int num = random.Next(0, 2);
		if (parryActionStr.Contains("defend_left"))
		{
			if (num == 0)
			{
				return "act_defend_forward_2h_parry_light_left_stance";
			}
			return "act_defend_forward_2h_active";
		}
		if (parryActionStr.Contains("defend_right"))
		{
			if (num == 0)
			{
				return "act_defend_up_2h_active_left_stance";
			}
			return "act_defend_forward_2h_parry_light";
		}
		if (parryActionStr.Contains("defend_up"))
		{
			if (num == 0)
			{
				return "act_defend_forward_2h_parry_light_left_stance";
			}
			return "act_defend_forward_2h_parry_light";
		}
		if (parryActionStr.Contains("defend_forward"))
		{
			if (num == 0)
			{
				return "act_defend_forward_2h_active_left_stance";
			}
			return "act_defend_forward_2h_active";
		}
		return Anim_ConvertParryToActiveAction(parryActionStr);
	}

	private string Anim_ConvertParryToActiveAction(string parryActionStr)
	{
		string text = "";
		string text2 = "";
		text2 = parryActionStr;
		if (parryActionStr.Contains("defend_left"))
		{
			text2 = parryActionStr.Replace("defend_left", "defend_forward");
		}
		else if (parryActionStr.Contains("defend_right"))
		{
			text2 = parryActionStr.Replace("defend_right", "defend_up");
		}
		text = text2;
		if (text2.Contains("_parry_light"))
		{
			text = text2.Replace("_parry_light", "_active");
		}
		else if (text2.Contains("_passive"))
		{
			text = text2.Replace("_passive", "_active");
		}
		return text;
	}

	private string Anim_ConvertParryToPassiveAction(string parryActionStr)
	{
		string text = "";
		string text2 = "";
		text2 += "\n[Anim_ConvertParryToPASSIVEAction] - ";
		text = parryActionStr;
		if (parryActionStr.Contains("_parry_light"))
		{
			text = parryActionStr.Replace("_parry_light", "_passive");
			text2 = text2 + " Replace parry Result = " + text;
		}
		else if (parryActionStr.Contains("_active"))
		{
			text = parryActionStr.Replace("_active", "_passive");
			text2 = text2 + " Replace active Result = " + text;
		}
		return text;
	}

	public bool Anim_CheckAgentCurrentAction(string currentActionName, string source)
	{
		bool result = false;
		if (currentActionName.Contains("act_defend"))
		{
			result = true;
		}
		return result;
	}

	public void ChangeGuardDirection(Agent deflectingAgent, string originalActionString)
	{
		if (deflectingAgent != null && deflectingAgent.IsHuman)
		{
			string text = "";
			text = ((!(originalActionString != "")) ? deflectingAgent.GetCurrentAction(1).GetName().ToString() : originalActionString);
			string text2 = "";
			text2 = Anim_ManuallyAssignDeflectAnimation(text);
			if (originalActionString.Contains("defend") && text2 != "")
			{
				deflectingAgent.SetActionChannel(1, ActionIndexCache.Create(text2), ignorePriority: true, AnimFlags.amf_priority_defend_parry);
				return;
			}
			string actName = RandomNewGuardDirection(text);
			deflectingAgent.SetActionChannel(1, ActionIndexCache.Create(actName), ignorePriority: true, AnimFlags.amf_priority_defend_parry);
		}
	}

	public string RandomNewGuardDirection(string currentUsageDirection)
	{
		string text = "";
		string grip = "";
		if (currentUsageDirection.Contains("1h"))
		{
			grip = "1h";
		}
		else if (currentUsageDirection.Contains("2h"))
		{
			grip = "2h";
		}
		else
		{
			grip = "2h";
		}
		string direction = "";
		if (currentUsageDirection.Contains("act_defend_left"))
		{
			direction = "act_defend_left";
		}
		else if (currentUsageDirection.Contains("act_defend_right"))
		{
			direction = "act_defend_right";
		}
		else if (currentUsageDirection.Contains("act_defend_forward"))
		{
			direction = "act_defend_forward";
		}
		else
		{
			direction = "act_defend_up";
		}
		List<string> list = saberActionIndexCacheStrings.Where((string x) => x != currentUsageDirection && x.Contains(grip) && !x.Contains(direction)).ToList();
		Random random = new Random();
		int index = random.Next(list.Count);
		if (Enumerable.Count(list) > 0)
		{
			return list[index];
		}
		return currentUsageDirection;
	}

	public string RandomSaberSound(List<string> soundNameList)
	{
		string text = "";
		Random random = new Random();
		int index = random.Next(soundNameList.Count);
		return soundNameList[index];
	}
}
