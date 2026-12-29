using System;
using System.Collections.Generic;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.ScreenSystem;
using TaleWorlds.TwoDimension;

namespace SCRegionalClones;

internal static class EventPopup
{
	private static GauntletLayer layer;

	private static GauntletMovieIdentifier movie;

	private static ScreenBase screen;

	private static Action<InquiryElement> callback;

	private static CampaignTimeControlMode previous;

	internal static bool Active => layer != null;

	internal static bool TryShow(string title, string desc, string id, List<InquiryElement> choices, Action<InquiryElement> done)
	{
		if (Active || choices.Count != 3 || ScreenManager.TopScreen == null)
		{
			return false;
		}
		try
		{
			screen = ScreenManager.TopScreen;
			layer = new GauntletLayer("SC Travel Event", 250);
			movie = layer.LoadMovie("SCTravelEventPopup", new EventPopupModel(title, desc, choices));
			Sprite sprite = HudArt.Load(id, "EventArt") ?? HudArt.Load("cargo", "EventArt");
			Widget widget = movie.Movie.RootWidget.FindChild("EventArt", includeAllChildren: true);
			if (widget != null && sprite != null)
			{
				widget.Sprite = sprite;
			}
			callback = done;
			previous = Campaign.Current.TimeControlMode;
			Campaign.Current.TimeControlMode = CampaignTimeControlMode.Stop;
			screen.AddLayer(layer);
			layer.InputRestrictions.SetInputRestrictions();
			layer.IsFocusLayer = true;
			ScreenManager.TrySetFocus(layer);
			return true;
		}
		catch
		{
			Clear();
			return false;
		}
	}

	internal static void Choose(InquiryElement choice)
	{
		Action<InquiryElement> action = callback;
		CampaignTimeControlMode timeControlMode = previous;
		Clear();
		if (Campaign.Current != null)
		{
			Campaign.Current.TimeControlMode = timeControlMode;
		}
		action?.Invoke(choice);
	}

	internal static void Clear()
	{
		try
		{
			if (layer != null)
			{
				ScreenManager.TryLoseFocus(layer);
				layer.InputRestrictions.ResetInputRestrictions();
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
		screen = null;
		callback = null;
	}
}
