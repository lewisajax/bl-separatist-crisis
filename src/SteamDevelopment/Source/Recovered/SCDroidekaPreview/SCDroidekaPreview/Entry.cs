using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Xml;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Party.PartyComponents;
using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.View;

namespace SCDroidekaPreview;

public sealed class Entry : MBSubModuleBase
{
	private sealed class Identity
	{
		public uint Color;

		public uint Secondary;

		public int Palette;

		public int Icon;

		public int Sigil;

		public string Code;
	}

	private static string[] parts;

	private static float[] pose;

	private static bool logged;

	private static readonly ConditionalWeakTable<AgentVisuals, object> tableaux = new ConditionalWeakTable<AgentVisuals, object>();

	private static readonly string root = System.IO.Path.GetFullPath(System.IO.Path.Combine(System.IO.Path.GetDirectoryName(typeof(Entry).Assembly.Location), "..", "..", "ModuleData"));

	private static readonly Dictionary<string, Identity> identities = new Dictionary<string, Identity>();

	private static bool catalogError;

	private static void Log(string s)
	{
		Debug.Print("[SC Preview and Banners] " + s);
	}

	private static void Error(Exception e)
	{
		if (!logged)
		{
			logged = true;
			Log(e.ToString());
		}
	}

	protected override void OnSubModuleLoad()
	{
		//IL_000b: Unknown result type (might be due to invalid IL or missing references)
		//IL_0011: Expected Obj, but got Unknown
		//IL_0084: Unknown result type (might be due to invalid IL or missing references)
		//IL_0090: Expected Obj, but got Unknown
		//IL_00e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_00f1: Expected Obj, but got Unknown
		//IL_011a: Unknown result type (might be due to invalid IL or missing references)
		//IL_0126: Expected Obj, but got Unknown
		//IL_0187: Unknown result type (might be due to invalid IL or missing references)
		//IL_0194: Expected Obj, but got Unknown
		//IL_01b3: Unknown result type (might be due to invalid IL or missing references)
		//IL_01c0: Expected Obj, but got Unknown
		//IL_01e0: Unknown result type (might be due to invalid IL or missing references)
		//IL_01e5: Unknown result type (might be due to invalid IL or missing references)
		//IL_01f3: Expected Obj, but got Unknown
		base.OnSubModuleLoad();
		Harmony val = new Harmony("separatistcrisis.droideka.tableau");
		try
		{
			LoadPose();
			val.Patch((MethodBase)AccessTools.Method(typeof(AgentVisuals), "Create", new Type[5]
			{
				typeof(AgentVisualsData),
				typeof(string),
				typeof(bool),
				typeof(bool),
				typeof(bool)
			}, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "VisualPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(typeof(AgentVisuals), "Refresh", new Type[3]
			{
				typeof(bool),
				typeof(AgentVisualsData),
				typeof(bool)
			}, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "RefreshPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(AccessTools.TypeByName("TaleWorlds.MountAndBlade.View.Tableaus.Thumbnails.CharacterThumbnailCache"), "FillEntityWithPose", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "ThumbnailPostfix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
			Log("Installed create, refresh and thumbnail hooks.");
		}
		catch (Exception ex)
		{
			Log("Preview hooks: " + ex);
		}
		try
		{
			Type type = AccessTools.TypeByName("SeparatistCrisis.Behaviors.SCFactionIdentityBehavior");
			Type type2 = AccessTools.TypeByName("SeparatistCrisis.GUI.SCBannerCatalog");
			val.Patch((MethodBase)AccessTools.Method(type, "ApplyIdentity", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Entry), "KingdomPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(type, "ApplyClanIdentity", (Type[])null, (Type[])null), new HarmonyMethod(typeof(Entry), "ClanPrefix", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			val.Patch((MethodBase)AccessTools.Method(type2, "EnsureLoaded", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(Entry), "CatalogPostfix", (Type[])null)
			{
				priority = 0
			}, (HarmonyMethod)null, (HarmonyMethod)null);
			ReadIdentities();
			Log("Faction-specific banners loaded: " + identities.Count);
		}
		catch (Exception ex2)
		{
			Log("Banner hooks: " + ex2);
		}
	}

	private static void LoadPose()
	{
		bool flag = false;
		foreach (string item in File.ReadLines(System.IO.Path.Combine(root, "dka_droideka_anim.txt")))
		{
			string[] array = item.Split(new char[2] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
			if (array.Length < 2)
			{
				continue;
			}
			if (array[0] == "parts")
			{
				int num = int.Parse(array[1], CultureInfo.InvariantCulture);
				if (array.Length != num + 2)
				{
					throw new InvalidDataException("part count");
				}
				parts = new string[num];
				Array.Copy(array, 2, parts, 0, num);
			}
			else if (array[0] == "clip")
			{
				flag = array[1] == "idle";
			}
			else
			{
				if (!flag || !(array[0] == "f"))
				{
					continue;
				}
				if (parts == null || array.Length != 1 + parts.Length * 7)
				{
					throw new InvalidDataException("idle pose");
				}
				pose = new float[array.Length - 1];
				for (int i = 1; i < array.Length; i++)
				{
					pose[i - 1] = float.Parse(array[i], CultureInfo.InvariantCulture);
				}
				break;
			}
		}
		if (parts == null || pose == null)
		{
			throw new InvalidDataException("Missing idle pose");
		}
	}

	private static bool IsDroideka(Equipment eq)
	{
		if (eq != null)
		{
			return eq[EquipmentIndex.Body].Item?.StringId == "dka_frame";
		}
		return false;
	}

	public static void VisualPostfix(AgentVisualsData data, string name, AgentVisuals __result)
	{
		if (name != "CharacterTableau" || __result == null || data == null)
		{
			return;
		}
		try
		{
			tableaux.GetValue(__result, (AgentVisuals k) => new object());
			Update(__result, data);
		}
		catch (Exception e)
		{
			Error(e);
		}
	}

	public static void RefreshPostfix(AgentVisuals __instance, AgentVisualsData data)
	{
		if (__instance == null || data == null || !tableaux.TryGetValue(__instance, out var _))
		{
			return;
		}
		try
		{
			Update(__instance, data);
		}
		catch (Exception e)
		{
			Error(e);
		}
	}

	private static void Update(AgentVisuals v, AgentVisualsData data)
	{
		GameEntity entity = v.GetEntity();
		if (entity == null)
		{
			return;
		}
		bool flag = IsDroideka(data.EquipmentData);
		for (int num = entity.ChildCount - 1; num >= 0; num--)
		{
			GameEntity child = entity.GetChild(num);
			if (child != null && child.Name == "sc_droideka_tableau_preview")
			{
				if (flag)
				{
					return;
				}
				child.Remove(100);
			}
		}
		if (flag)
		{
			Attach(entity, data.SceneData, 1.05f);
		}
	}

	public static void ThumbnailPostfix(CharacterCode characterCode, Scene scene, GameEntity __result)
	{
		try
		{
			if (__result != null && !characterCode.IsEmpty && IsDroideka(characterCode.CalculateEquipment()))
			{
				Attach(__result, scene, 1.05f);
			}
		}
		catch (Exception e)
		{
			Error(e);
		}
	}

	private static void Attach(GameEntity parent, Scene scene, float scale)
	{
		if (parent == null || scene == null || parts == null || pose == null)
		{
			return;
		}
		GameEntity gameEntity = null;
		try
		{
			gameEntity = GameEntity.CreateEmpty(scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
			gameEntity.Name = "sc_droideka_tableau_preview";
			parent.AddChild(gameEntity);
			MatrixFrame frame = MatrixFrame.Identity;
			gameEntity.SetFrame(ref frame);
			for (int i = 0; i < parts.Length; i++)
			{
				MetaMesh copy = MetaMesh.GetCopy("sw_dk2_" + parts[i], showErrors: false, mayReturnNull: true);
				if (copy == null)
				{
					throw new InvalidDataException("Missing mesh " + parts[i]);
				}
				GameEntity gameEntity2 = GameEntity.CreateEmpty(scene, isModifiableFromEditor: false, createPhysics: false, callScriptCallbacks: false);
				gameEntity.AddChild(gameEntity2);
				gameEntity2.AddMultiMesh(copy);
				int num = i * 7;
				float num2 = pose[num];
				float num3 = pose[num + 1];
				float num4 = pose[num + 2];
				float num5 = pose[num + 3];
				MatrixFrame frame2 = new MatrixFrame(new Mat3(new Vec3(1f - 2f * (num3 * num3 + num4 * num4), 2f * (num2 * num3 + num4 * num5), 2f * (num2 * num4 - num3 * num5)) * scale, new Vec3(2f * (num2 * num3 - num4 * num5), 1f - 2f * (num2 * num2 + num4 * num4), 2f * (num3 * num4 + num2 * num5)) * scale, new Vec3(2f * (num2 * num4 + num3 * num5), 2f * (num3 * num4 - num2 * num5), 1f - 2f * (num2 * num2 + num3 * num3)) * scale), new Vec3(pose[num + 4], pose[num + 5], pose[num + 6]) * scale);
				gameEntity2.SetFrame(ref frame2);
			}
			Log("Attached " + parts.Length + " idle parts.");
		}
		catch
		{
			if (gameEntity != null)
			{
				gameEntity.Remove(100);
			}
			throw;
		}
	}

	private static void ReadIdentities()
	{
		XmlDocument xmlDocument = new XmlDocument();
		xmlDocument.Load(System.IO.Path.Combine(root, "sc_faction_identities.xml"));
		foreach (XmlElement item in xmlDocument.DocumentElement.SelectNodes("Faction"))
		{
			Identity value = new Identity
			{
				Color = uint.Parse(item.GetAttribute("color"), NumberStyles.HexNumber),
				Secondary = uint.Parse(item.GetAttribute("secondary"), NumberStyles.HexNumber),
				Palette = int.Parse(item.GetAttribute("palette")),
				Icon = int.Parse(item.GetAttribute("icon")),
				Sigil = int.Parse(item.GetAttribute("sigil")),
				Code = item.GetAttribute("banner")
			};
			identities.Add(item.GetAttribute("id"), value);
		}
	}

	private static bool Registered(Identity v)
	{
		if (BannerManager.Instance != null && BannerManager.GetColor(v.Palette) == v.Color)
		{
			return BannerManager.GetColor(v.Sigil) == v.Secondary;
		}
		return false;
	}

	private static void Set(object owner, string name, object value)
	{
		PropertyInfo property = owner.GetType().GetProperty(name, BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		if (property == null || property.GetSetMethod(nonPublic: true) == null)
		{
			throw new MissingMemberException(name);
		}
		property.SetValue(owner, value, null);
	}

	private static bool Lookup(Clan c, out Identity v)
	{
		v = null;
		if (c == null)
		{
			return false;
		}
		if (identities.TryGetValue("clan:" + c.StringId, out v))
		{
			return true;
		}
		if (c.Kingdom != null)
		{
			return identities.TryGetValue(c.Kingdom.StringId, out v);
		}
		return false;
	}

	private static void ApplyClan(Clan c, Identity v)
	{
		Set(c, "Color", v.Color);
		Set(c, "Color2", v.Secondary);
		c.UpdateBannerColor(v.Color, v.Secondary);
		Set(c, "Banner", new Banner(v.Code));
		foreach (WarPartyComponent warPartyComponent in c.WarPartyComponents)
		{
			warPartyComponent.Party.SetVisualAsDirty();
		}
	}

	public static bool KingdomPrefix(Kingdom kingdom, Clan playerClan)
	{
		try
		{
			if (kingdom == null || (playerClan != null && kingdom.RulingClan == playerClan) || !identities.TryGetValue(kingdom.StringId, out var value) || !Registered(value))
			{
				return true;
			}
			Set(kingdom, "Color", value.Color);
			Set(kingdom, "Color2", value.Secondary);
			Set(kingdom, "PrimaryBannerColor", value.Color);
			Set(kingdom, "SecondaryBannerColor", value.Secondary);
			Set(kingdom, "Banner", new Banner(value.Code));
			foreach (Clan clan in kingdom.Clans)
			{
				if (clan != playerClan)
				{
					if (!Lookup(clan, out var v) || !Registered(v))
					{
						v = value;
					}
					ApplyClan(clan, v);
				}
			}
			return false;
		}
		catch (Exception ex)
		{
			Log("Kingdom banner: " + ex);
			return true;
		}
	}

	public static bool ClanPrefix(Clan clan, Clan playerClan, CultureObject hostCulture)
	{
		try
		{
			if (clan == null || clan == playerClan || !Lookup(clan, out var v) || !Registered(v))
			{
				return true;
			}
			ApplyClan(clan, v);
			return false;
		}
		catch (Exception ex)
		{
			Log("Clan banner: " + ex);
			return true;
		}
	}

	public static void CatalogPostfix(BannerManager manager)
	{
		try
		{
			if (manager == null)
			{
				return;
			}
			if (BannerManager.GetColor(9010) != 4279778160u)
			{
				XmlDocument xmlDocument = new XmlDocument();
				xmlDocument.Load(System.IO.Path.Combine(root, "sc_faction_banner_colors.xml"));
				AccessTools.Method(typeof(BannerManager), "LoadBannerIconsFromXml", (Type[])null, (Type[])null).Invoke(manager, new object[1] { xmlDocument });
			}
			int num = 0;
			foreach (BannerIconGroup bannerIconGroup in manager.BannerIconGroups)
			{
				if (!bannerIconGroup.IsPattern)
				{
					IDictionary dictionary = (IDictionary)AccessTools.Field(typeof(BannerIconGroup), "_availableIcons").GetValue(bannerIconGroup);
					if (bannerIconGroup.Id != 90 && bannerIconGroup.Id != 91 && bannerIconGroup.Id != 93 && bannerIconGroup.Id != 94 && bannerIconGroup.Id != 95)
					{
						dictionary.Clear();
					}
					num += dictionary.Count;
				}
			}
			if (num > 0)
			{
				AccessTools.Field(typeof(BannerManager), "_availableIconCount").SetValue(manager, num);
			}
		}
		catch (Exception ex)
		{
			if (!catalogError)
			{
				catalogError = true;
				Log("Banner picker: " + ex);
			}
		}
	}
}
