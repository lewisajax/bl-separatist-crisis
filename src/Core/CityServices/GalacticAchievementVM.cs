using System;
using System.Linq;
using TaleWorlds.Library;

namespace SeparatistCrisis.CityServices
{
	public sealed class GalacticAchievementVM : ViewModel
	{
		private readonly GalacticAchievements behavior;

		private readonly Action close;

		[DataSourceProperty]
		public string TitleText => "GALACTIC ACHIEVEMENTS";

		[DataSourceProperty]
		public string Summary
		{
			get
			{
				if (behavior != null)
				{
					return Enumerable.Count(behavior.Definitions, behavior.Unlocked) + " / " + Enumerable.Count(behavior.Definitions, (GalacticAchievement a) => a.Metric != "secret_clicks" || behavior.Unlocked(a)) + " unlocked";
				}
				return "Unavailable";
			}
		}

		[DataSourceProperty]
		public MBBindingList<GalacticAchievementRowVM> Rows { get; } = new MBBindingList<GalacticAchievementRowVM>();

		[DataSourceProperty]
		public bool SecretClickEnabled
		{
			get
			{
				if (behavior != null)
				{
					return behavior.SecretClickAvailable;
				}
				return false;
			}
		}

		[DataSourceProperty]
		public float SecretClickTop => Math.Min(600f, (float)Rows.Count * 128f);

		[DataSourceProperty]
		public float SecretClickHeight => 630f - SecretClickTop;

		public GalacticAchievementVM(GalacticAchievements b, Action c)
		{
			behavior = b;
			close = c;
			b?.Snapshot();
			Refresh();
		}

		public void ExecuteSecretClick()
		{
			if (SecretClickEnabled)
			{
				behavior.SecretClick();
				Refresh();
			}
		}

		public void Refresh()
		{
			Rows.Clear();
			if (behavior == null)
			{
				return;
			}
			foreach (GalacticAchievement item in behavior.Definitions.Where(behavior.Unlocked))
			{
				Rows.Add(new GalacticAchievementRowVM(behavior, item, Refresh));
			}
			OnPropertyChanged("Summary");
			OnPropertyChanged("SecretClickEnabled");
			OnPropertyChanged("SecretClickTop");
			OnPropertyChanged("SecretClickHeight");
		}

		public void ExecuteClose()
		{
			close();
		}
	}
}
