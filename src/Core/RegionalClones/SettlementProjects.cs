using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem.Settlements.Buildings;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Localization;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.RegionalClones
{
	internal static class SettlementProjects
	{
		private sealed class Project
		{
			public string Name;

			public string Description;

			public string Icon;

			public Project(string n, string d, string i)
			{
				Name = n;
				Description = d;
				Icon = i;
			}
		}

		private static readonly Dictionary<string, Project> Projects = new Dictionary<string, Project>
		{
			{
				"fortifications",
				new Project("Deflector Perimeter", "Reinforced perimeter defenses expand garrison and detention capacity.", "shield")
			},
			{
				"barracks",
				new Project("Garrison Complex", "Modular troop quarters expand garrison capacity and reduce maintenance wages.", "troops")
			},
			{
				"training_fields",
				new Project("Combat Sim Center", "Combat simulators improve garrison experience and militia veterancy.", "target")
			},
			{
				"guard_house",
				new Project("Security Command", "Security facilities expand detention and improve local patrols or militia recruitment.", "security")
			},
			{
				"siege_workshop",
				new Project("Defense Foundry", "Defense emplacement crews build and maintain siege defenses faster.", "turret")
			},
			{
				"tax_office",
				new Project("Revenue Bureau", "Automated credit processing increases tax income.", "credits")
			},
			{
				"marketplace",
				new Project("Trade Exchange", "Regulated trade terminals improve tariffs and caravan accessibility.", "exchange")
			},
			{
				"warehouse",
				new Project("Logistics Depot", "Climate-controlled storage increases food reserves and workshop output.", "supplies")
			},
			{
				"mason",
				new Project("Droid Construction Hub", "Construction droids accelerate infrastructure projects and fortification repairs.", "droid")
			},
			{
				"waterworks",
				new Project("Water Reclaimer", "Recycling infrastructure reduces daily resource consumption.", "water")
			},
			{
				"courthouse",
				new Project("Civil Admin Center", "Civil administrators strengthen public loyalty and political influence.", "civic")
			},
			{
				"roads_and_paths",
				new Project("Transit Network", "Transit relays improve linked settlement production and growth.", "transit")
			},
			{
				"castallans_office",
				new Project("Garrison Command", "Logistics officers reduce wages and improve automatic recruitment.", "security")
			},
			{
				"granary",
				new Project("Ration Silo", "Preserved ration stockpiles increase food storage capacity.", "supplies")
			},
			{
				"craftmans_quarters",
				new Project("Industrial Fabricator", "Fabrication contracts generate revenue from linked settlements.", "droid")
			},
			{
				"farmlands",
				new Project("Hydroponics Facility", "Hydroponic crops increase daily food output.", "water")
			},
			{
				"daily_housing",
				new Project("Habitat Expansion", "New modular habitats improve daily prosperity.", "habitat")
			},
			{
				"daily_train_militia",
				new Project("Civil Defense Training", "Train reserves and improve daily recruitment.", "target")
			},
			{
				"daily_festival_and_games",
				new Project("Civic Broadcasts", "Public broadcasts increase population loyalty.", "civic")
			},
			{
				"daily_irrigation",
				new Project("Agricultural Support", "Distribute supplies and water to increase linked settlement growth.", "water")
			},
			{
				"daily_slacken_garrison",
				new Project("Economy Readiness", "Streamline garrison logistics to reduce wages.", "credits")
			},
			{
				"daily_raise_troops",
				new Project("Recruitment Directive", "Recruit reserves and replenish the local garrison.", "troops")
			},
			{
				"daily_drills",
				new Project("Simulation Drills", "Daily combat exercises increase garrison experience.", "target")
			},
			{
				"shipyard",
				new Project("Orbital Service Dock", "Ship maintenance and construction facilities.", "transit")
			}
		};

		private static PropertyInfo code;

		private static PropertyInfo front;

		private static readonly Dictionary<string, Sprite> cache = new Dictionary<string, Sprite>();

		private static Project Find(string id)
		{
			if (id == null)
			{
				return null;
			}
			string key = id.Replace("building_settlement_", "").Replace("building_castle_", "").Replace("building_", "");
			Projects.TryGetValue(key, out Project value);
			return value;
		}

		internal static void Install()
		{
			//IL_0005: Unknown result type (might be due to invalid IL or missing references)
			//IL_000b: Expected Obj, but got Unknown
			//IL_0032: Unknown result type (might be due to invalid IL or missing references)
			//IL_003f: Expected Obj, but got Unknown
			//IL_0067: Unknown result type (might be due to invalid IL or missing references)
			//IL_0074: Expected Obj, but got Unknown
			//IL_00d0: Unknown result type (might be due to invalid IL or missing references)
			//IL_00dc: Expected Obj, but got Unknown
			Harmony val = new Harmony("sc.settlement.projects");
			try
			{
				val.Patch((MethodBase)AccessTools.Method(typeof(BuildingType), "Initialize", (Type[])null, (Type[])null), new HarmonyMethod(typeof(SettlementProjects), "Build", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
				val.Patch((MethodBase)AccessTools.Method(typeof(BuildingType), "InitializeDailyProject", (Type[])null, (Type[])null), new HarmonyMethod(typeof(SettlementProjects), "Daily", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null, (HarmonyMethod)null);
			}
			catch
			{
			}
			try
			{
				Type type = AccessTools.TypeByName("TaleWorlds.MountAndBlade.GauntletUI.Widgets.Menu.TownManagement.DevelopmentItemVisualButtonWidget");
				if (!(type == null))
				{
					code = AccessTools.Property(type, "SpriteCode");
					front = AccessTools.Property(type, "DevelopmentFrontVisualWidget");
					val.Patch((MethodBase)AccessTools.DeclaredMethod(type, "OnLateUpdate", (Type[])null, (Type[])null), (HarmonyMethod)null, new HarmonyMethod(typeof(SettlementProjects), "Icon", (Type[])null), (HarmonyMethod)null, (HarmonyMethod)null);
				}
			}
			catch
			{
			}
		}

		private static float Balance(BuildingEffectEnum e, float value)
		{
			switch (e.ToString())
			{
			case "BallistaOnSiegeStart":
			case "CaravanAccessibility":
			case "CatapultOnSiegeStart":
			case "PatrolPartyStrength":
				return value;
			case "GarrisonCapacity":
			case "PrisonCapacity":
			case "FoodStock":
				return (float)Math.Round(value * 1.2f);
			case "ExperiencePerDay":
			case "FoodProduction":
			case "ConstructionPerDay":
				return (float)Math.Round(value * 1.5f, 1);
			case "Militia":
			case "GarrisonAutoRecruitment":
				return value + 1f;
			case "MilitiaVeterancyChance":
				return Math.Min(0.5f, value * 1.25f);
			case "GarrisonWageReduction":
			case "FoodConsumption":
				return Math.Max(-0.4f, value * 1.2f);
			case "Influence":
			case "Loyalty":
			case "Prosperity":
				return (float)Math.Round(value * 1.25f, 2);
			default:
				return (float)Math.Round(value * 1.2f, 3);
			}
		}

		private static void Adjust(BuildingType b, ref TextObject name, ref TextObject explanation, ref Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>[] effects)
		{
			Project project = Find(b.StringId);
			if (project == null)
			{
				return;
			}
			name = new TextObject(project.Name);
			explanation = new TextObject(project.Description);
			if (effects != null)
			{
				Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>[] array = new Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>[effects.Length];
				for (int i = 0; i < effects.Length; i++)
				{
					Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float> tuple = effects[i];
					array[i] = Tuple.Create(tuple.Item1, tuple.Item2, Balance(tuple.Item1, tuple.Item3), Balance(tuple.Item1, tuple.Item4), Balance(tuple.Item1, tuple.Item5));
				}
				effects = array;
			}
		}

		public static void Build(BuildingType __instance, ref TextObject __0, ref TextObject __1, ref Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>[] __3)
		{
			Adjust(__instance, ref __0, ref __1, ref __3);
		}

		public static void Daily(BuildingType __instance, ref TextObject __0, ref TextObject __1, ref Tuple<BuildingEffectEnum, BuildingEffectIncrementType, float, float, float>[] __2)
		{
			Adjust(__instance, ref __0, ref __1, ref __2);
		}

		public static void Icon(Widget __instance)
		{
			try
			{
				Project project = Find(code?.GetValue(__instance) as string);
				if (project == null)
				{
					return;
				}
				Sprite sprite = __instance.Sprite;
				if (sprite == null)
				{
					return;
				}
				string key = project.Icon + "|" + sprite.Width + "|" + sprite.Height;
				if (!cache.TryGetValue(key, out Sprite value))
				{
					Sprite sprite2 = HudArt.Load(project.Icon, "ProjectIcons");
					if (sprite2 == null)
					{
						return;
					}
					value = new CultureSprite("sc_project_" + project.Icon, sprite2.Texture, Math.Max(1, sprite.Width), Math.Max(1, sprite.Height));
					cache[key] = value;
				}
				if (__instance.Sprite != value)
				{
					__instance.Sprite = value;
				}
				if (front?.GetValue(__instance) is Widget widget && widget.Sprite != value)
				{
					widget.Sprite = value;
				}
			}
			catch
			{
			}
		}

		internal static void Clear()
		{
			cache.Clear();
		}
	}
}
