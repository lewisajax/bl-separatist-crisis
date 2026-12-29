using System;
using System.Collections;
using System.Collections.Generic;
using System.Reflection;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.Library;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace SCRegionalClones;

public static class AchievementToast
{
	private sealed class Earned
	{
		public string Id;

		public string Name;

		public string Description;

		public string Category;

		public string Tier;
	}

	private static readonly Queue<Earned> queue = new Queue<Earned>();

	private static Earned current;

	private static float elapsed;

	[ThreadStatic]
	private static int captureDepth;

	private static GauntletLayer layer;

	private static GauntletMovieIdentifier movie;

	private static ScreenBase screen;

	private static Widget panel;

	private static TextWidget title;

	private static TextWidget description;

	private static Widget icon;

	private static readonly BindingFlags flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;

	internal static bool Capturing => captureDepth > 0;

	internal static int PendingCount => queue.Count;

	private static object Field(object o, string key)
	{
		return o?.GetType().GetField(key, flags)?.GetValue(o);
	}

	private static string Text(object o, string key)
	{
		return Convert.ToString(Field(o, key)) ?? "";
	}

	public static void BeforeCheck(object __instance, out HashSet<string> __state)
	{
		__state = null;
		try
		{
			if (Field(__instance, "unlocked") is HashSet<string> collection)
			{
				__state = new HashSet<string>(collection, StringComparer.Ordinal);
				captureDepth++;
			}
		}
		catch
		{
		}
	}

	public static void AfterCheck(object __instance, HashSet<string> __state)
	{
		if (__state == null)
		{
			return;
		}
		try
		{
			HashSet<string> hashSet = Field(__instance, "unlocked") as HashSet<string>;
			IEnumerable enumerable = Field(__instance, "definitions") as IEnumerable;
			if (hashSet == null || enumerable == null)
			{
				return;
			}
			foreach (object item in enumerable)
			{
				string text = Text(item, "Id");
				if (hashSet.Contains(text) && !__state.Contains(text))
				{
					queue.Enqueue(new Earned
					{
						Id = text,
						Name = Text(item, "Name"),
						Description = Text(item, "Description"),
						Category = Text(item, "Category"),
						Tier = Text(item, "Tier")
					});
				}
			}
		}
		catch
		{
		}
	}

	public static Exception CheckFinalizer(Exception __exception, HashSet<string> __state)
	{
		if (__state != null)
		{
			captureDepth = Math.Max(0, captureDepth - 1);
		}
		return __exception;
	}

	private static void Open(ScreenBase target)
	{
		screen = target;
		layer = new GauntletLayer("SC Achievement Toast", 100);
		movie = layer.LoadMovie("SCAchievementToast", new CultureHudModel());
		panel = movie.Movie.RootWidget.FindChild("Toast", includeAllChildren: true);
		title = (TextWidget)panel.FindChild("Title", includeAllChildren: true);
		description = (TextWidget)panel.FindChild("Description", includeAllChildren: true);
		icon = panel.FindChild("Icon", includeAllChildren: true);
		screen.AddLayer(layer);
	}

	private static void Draw()
	{
		title.Text = current.Name;
		description.Text = current.Description;
		Sprite sprite = HudArt.Load("ach_" + current.Category + "_" + current.Tier) ?? HudArt.Load("ach_Secrets_Gold");
		icon.Sprite = sprite;
		icon.IsVisible = sprite != null;
	}

	internal static void Tick(float dt)
	{
		if (Campaign.Current == null)
		{
			return;
		}
		try
		{
			ScreenBase topScreen = ScreenManager.TopScreen;
			if (topScreen == null || topScreen.GetType().Name.IndexOf("Loading", StringComparison.OrdinalIgnoreCase) >= 0)
			{
				CloseLayer();
				return;
			}
			if (screen != null && screen != topScreen)
			{
				CloseLayer();
			}
			if (current == null && queue.Count > 0)
			{
				current = queue.Dequeue();
				elapsed = 0f;
			}
			if (current == null)
			{
				CloseLayer();
				return;
			}
			if (layer == null)
			{
				Open(topScreen);
				Draw();
			}
			elapsed += Math.Min(Math.Max(dt, 0f), 0.1f);
			float val = Math.Min(1f, Math.Min(elapsed / 0.25f, (5f - elapsed) / 0.45f));
			panel.AlphaFactor = Math.Max(0f, val);
			panel.PositionYOffset = -20f * (1f - Math.Max(0f, val));
			if (elapsed >= 5f)
			{
				current = null;
				elapsed = 0f;
				CloseLayer();
			}
		}
		catch
		{
			if (current != null)
			{
				try
				{
					InformationManager.DisplayMessage(new InformationMessage("Achievement earned: " + current.Name + " â€” " + current.Description));
				}
				catch
				{
				}
			}
			current = null;
			elapsed = 0f;
			CloseLayer();
		}
	}

	private static void CloseLayer()
	{
		try
		{
			if (layer != null)
			{
				screen?.RemoveLayer(layer);
				if (movie != null)
				{
					layer.ReleaseMovie(movie);
				}
			}
		}
		catch
		{
		}
		layer = null;
		movie = null;
		panel = null;
		screen = null;
		title = null;
		description = null;
		icon = null;
	}

	internal static void Reset()
	{
		CloseLayer();
		queue.Clear();
		current = null;
		elapsed = 0f;
	}
}
