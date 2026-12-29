using System;
using System.Collections;
using System.Reflection;
using HarmonyLib;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace SCRegionalClones;

public sealed class CultureHudBehavior : MissionLogic
{
	private GauntletLayer layer;

	private GauntletMovieIdentifier movie;

	private ScreenBase screen;

	private Widget panel;

	private Widget ring;

	private Widget ability;

	private Widget dimBlaster;

	private Widget dimJet;

	private Widget fuelTrack;

	private Widget fuel;

	private TextWidget number;

	private string theme;

	private float next;

	private bool failed;

	private static readonly BindingFlags flags = BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

	internal bool IsReady
	{
		get
		{
			if (panel != null && panel.IsVisible)
			{
				return !failed;
			}
			return false;
		}
	}

	private static object Field(object o, string n)
	{
		return o?.GetType().GetField(n, flags)?.GetValue(o);
	}

	private static object Prop(object o, string n)
	{
		return o?.GetType().GetProperty(n, flags)?.GetValue(o);
	}

	internal static string Theme(string id)
	{
		switch (id)
		{
		case "republic":
		case "327_star":
		case "91_recon":
		case "104_battalion":
		case "212_battalion":
		case "501_legion":
		case "jedi":
		case "21_nova":
		case "9_assault":
		case "kamino":
			return "republic";
		case "geonosis":
		case "separatist":
			return "separatist";
		case "new_mandalorians":
		case "death_watch":
			return "mandalorian";
		default:
			return "neutral";
		}
	}

	private static Widget Child(Widget w, string id)
	{
		return w.FindChild(id, includeAllChildren: true);
	}

	private void Open(Agent a)
	{
		screen = ScreenManager.TopScreen;
		if (screen == null || screen.GetType().Name.IndexOf("MissionScreen", StringComparison.Ordinal) < 0)
		{
			screen = null;
			return;
		}
		string id = ((Campaign.Current == null) ? a.Character?.Culture?.StringId : Hero.MainHero?.Culture?.StringId);
		theme = Theme(id);
		Sprite sprite = HudArt.Load(theme);
		Sprite sprite2 = HudArt.Load("dim_blaster");
		Sprite sprite3 = HudArt.Load("dim_jetpack");
		if (sprite == null || sprite2 == null || sprite3 == null)
		{
			throw new InvalidOperationException("HUD art unavailable");
		}
		layer = new GauntletLayer("SC Reference HUD", 21);
		movie = layer.LoadMovie("SCCultureHUD", new CultureHudModel());
		panel = Child(movie.Movie.RootWidget, "CulturePanel");
		Child(panel, "Frame").Sprite = sprite;
		ring = Child(panel, "Ring");
		ability = Child(panel, "Ability");
		dimBlaster = Child(panel, "DimBlaster");
		dimBlaster.Sprite = sprite2;
		dimJet = Child(panel, "DimJetpack");
		dimJet.Sprite = sprite3;
		fuelTrack = Child(panel, "FuelTrack");
		fuel = Child(panel, "Fuel");
		number = (TextWidget)Child(panel, "Countdown");
		screen.AddLayer(layer);
	}

	private void Ring(int lit)
	{
		lit = Math.Max(0, Math.Min(12, lit));
		Sprite sprite = HudArt.Load(theme + "_ring_" + lit);
		if (sprite != null && ring.Sprite != sprite)
		{
			ring.Sprite = sprite;
		}
	}

	private void Ability(string key, bool active, int remaining)
	{
		Sprite sprite;
		if (key == "choke")
		{
			sprite = HudArt.Load("sc_force_choke", "ForceIcons");
		}
		else
		{
			sprite = ((key == "lightning") ? HudArt.Load("sc_force_lightning", "ForceIcons") : HudArt.Load(key));
		}
		if (sprite == null)
		{
			sprite = HudArt.Load((theme == "republic") ? "push" : "support");
		}
		ability.Sprite = sprite;
		Widget widget = ability;
		float alphaFactor;
		if (active)
		{
			alphaFactor = ((remaining > 0) ? 0.34f : 1f);
		}
		else
		{
			alphaFactor = 0.24f;
		}
		widget.AlphaFactor = alphaFactor;
		number.Text = ((remaining > 0) ? remaining.ToString() : "");
		number.IsVisible = remaining > 0;
	}

	public override void OnMissionTick(float dt)
	{
		if (failed)
		{
			return;
		}
		next -= dt;
		if (next > 0f)
		{
			return;
		}
		next = 0.08f;
		try
		{
			Agent mainAgent = Mission.MainAgent;
			if (Mission.Mode != MissionMode.Battle || mainAgent == null || !mainAgent.IsActive())
			{
				if (panel != null)
				{
					panel.IsVisible = false;
				}
				return;
			}
			if (layer == null)
			{
				Open(mainAgent);
			}
			if (panel == null)
			{
				return;
			}
			panel.IsVisible = true;
			string key = ((theme == "republic") ? "push" : "support");
			bool active = false;
			int result = 0;
			int lit = 0;
			try
			{
				Type type = AccessTools.TypeByName("SeparatistCrisis.Force.ForceRuntime");
				Type type2 = AccessTools.TypeByName("SeparatistCrisis.Force.Powers");
				object[] array = new object[3] { Mission, -1, 0 };
				MethodInfo methodInfo = type?.GetMethod("GetHud", flags);
				if (methodInfo != null && (bool)methodInfo.Invoke(null, array))
				{
					int num = (int)array[1];
					result = Math.Max(0, (int)array[2]);
					string text;
					switch (num)
					{
					case 2:
						text = "lightning";
						break;
					case 1:
						text = "choke";
						break;
					case 0:
						text = "push";
						break;
					default:
						goto end_IL_00bc;
					}
					key = text;
					active = true;
					float[] array2 = (float[])type2?.GetField("Cooldown", flags)?.GetValue(null);
					lit = ((result <= 0) ? 12 : ((array2 != null && num < array2.Length && array2[num] > 0f) ? ((int)Math.Ceiling((float)result / array2[num] * 12f)) : 0));
				}
				else
				{
					bool flag = default;
					foreach (MissionBehavior missionBehavior in Mission.MissionBehaviors)
					{
						if (!(missionBehavior.GetType().FullName != "SeparatistCrisis.GunshipTest.GunshipLogic"))
						{
							object o = Field(missionBehavior, "radioHud");
							object obj = Prop(o, "IsVisible");
							int num2;
							if (obj is bool)
							{
								flag = (bool)obj;
								num2 = 1;
							}
							else
							{
								num2 = 0;
							}
							if (((uint)num2 & (flag ? 1u : 0u)) != 0)
							{
								active = true;
								key = "support";
								int.TryParse((Convert.ToString(Prop(o, "CooldownText")) ?? "").Trim().TrimEnd('s', 'S'), out result);
								lit = ((result <= 0) ? 12 : 0);
							}
							break;
						}
					}
				}
				end_IL_00bc:;
			}
			catch
			{
			}
			Ring(lit);
			Ability(key, active, result);
			bool flag2 = false;
			try
			{
				Type type3 = AccessTools.TypeByName("SCRapidFire.FireControl");
				MethodInfo methodInfo2 = type3?.GetMethod("Kind", flags);
				bool flag3 = default;
				int num3;
				if (methodInfo2 != null && Convert.ToInt32(methodInfo2.Invoke(null, new object[1] { mainAgent })) > 0)
				{
					object obj = type3.GetField("enabled", flags)?.GetValue(null);
					if (obj is bool)
					{
						flag3 = (bool)obj;
						num3 = 1;
					}
					else
					{
						num3 = 0;
					}
				}
				else
				{
					num3 = 0;
				}
				flag2 = (byte)((uint)num3 & (flag3 ? 1u : 0u)) != 0;
			}
			catch
			{
			}
			dimBlaster.IsVisible = !flag2;
			bool flag4 = false;
			float num4 = 0f;
			try
			{
				foreach (MissionBehavior missionBehavior2 in Mission.MissionBehaviors)
				{
					if (missionBehavior2.GetType().Name != "JetpackBehavior")
					{
						continue;
					}
					if (Field(missionBehavior2, "_jets") is IDictionary dictionary && dictionary.Contains(mainAgent.Index))
					{
						float num5 = Convert.ToSingle(Field(dictionary[mainAgent.Index], "Fuel"));
						float num6 = Convert.ToSingle(Field(Field(missionBehavior2, "_t"), "FuelMax"));
						if (num6 > 0f)
						{
							flag4 = true;
							num4 = Math.Max(0f, Math.Min(1f, num5 / num6));
						}
					}
					break;
				}
			}
			catch
			{
			}
			dimJet.IsVisible = !flag4;
			fuelTrack.IsVisible = flag4;
			fuel.IsVisible = flag4 && num4 > 0f;
			fuel.SuggestedWidth = 58f * num4;
		}
		catch (Exception ex)
		{
			failed = true;
			try
			{
				Debug.Print("[SC Reference HUD] " + ex.ToString());
			}
			catch
			{
			}
			Close();
		}
	}

	private void Close()
	{
		try
		{
			if (layer != null)
			{
				if (movie != null)
				{
					layer.ReleaseMovie(movie);
				}
				screen?.RemoveLayer(layer);
			}
		}
		catch
		{
		}
		layer = null;
		movie = null;
		panel = null;
		screen = null;
	}

	public override void OnRemoveBehavior()
	{
		Close();
		base.OnRemoveBehavior();
	}

	public override void OnMissionStateFinalized()
	{
		Close();
		base.OnMissionStateFinalized();
	}
}
