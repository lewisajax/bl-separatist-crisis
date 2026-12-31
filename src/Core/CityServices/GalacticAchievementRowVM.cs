using System;
using TaleWorlds.Library;

namespace SeparatistCrisis.CityServices
{
	public sealed class GalacticAchievementRowVM : ViewModel
	{
		private readonly GalacticAchievements b;

		private readonly GalacticAchievement a;

		private readonly Action refresh;

		private bool Concealed
		{
			get
			{
				if (a.Hidden)
				{
					return !b.Unlocked(a);
				}
				return false;
			}
		}

		[DataSourceProperty]
		public string Name
		{
			get
			{
				if (!Concealed)
				{
					return a.Name;
				}
				return "Hidden achievement";
			}
		}

		[DataSourceProperty]
		public string Description
		{
			get
			{
				if (!Concealed)
				{
					return a.Description;
				}
				return "Discover this milestone through gameplay.";
			}
		}

		[DataSourceProperty]
		public string Category
		{
			get
			{
				if (!Concealed)
				{
					return a.Category.ToUpperInvariant() + "  /  " + a.Tier.ToUpperInvariant();
				}
				return "SECRET";
			}
		}

		[DataSourceProperty]
		public string Progress
		{
			get
			{
				if (!Concealed)
				{
					return Math.Min(a.Target, b.Value(a.Metric)) + " / " + a.Target;
				}
				return "?";
			}
		}

		[DataSourceProperty]
		public float ProgressWidth
		{
			get
			{
				if (!Concealed)
				{
					return 300f * Math.Min(1f, (float)b.Value(a.Metric) / (float)a.Target);
				}
				return 0f;
			}
		}

		[DataSourceProperty]
		public string Reward
		{
			get
			{
				if (!Concealed)
				{
					if (a.Credits != 0 || a.Renown != 0 || !HasBonus)
					{
						return (b.Claimed(a) ? "Claimed: " : "Reward: ") + a.BasicRewardText;
					}
					return "";
				}
				return "Unknown reward";
			}
		}

		[DataSourceProperty]
		public bool HasBonus
		{
			get
			{
				if (!Concealed)
				{
					return !string.IsNullOrEmpty(a.BonusText);
				}
				return false;
			}
		}

		[DataSourceProperty]
		public string Bonus
		{
			get
			{
				if (!HasBonus)
				{
					return "";
				}
				return (b.Claimed(a) ? "Permanent: " : "Bonus: ") + a.BonusText;
			}
		}

		[DataSourceProperty]
		public string Status
		{
			get
			{
				if (!b.Claimed(a))
				{
					if (!b.Unlocked(a))
					{
						return "LOCKED";
					}
					return "UNLOCKED";
				}
				return "CLAIMED";
			}
		}

		[DataSourceProperty]
		public bool CanClaim
		{
			get
			{
				if (b.Unlocked(a))
				{
					return !b.Claimed(a);
				}
				return false;
			}
		}

		public GalacticAchievementRowVM(GalacticAchievements behavior, GalacticAchievement def, Action r)
		{
			b = behavior;
			a = def;
			refresh = r;
		}

		public void ExecuteClaim()
		{
			if (b.Claim(a))
			{
				OnPropertyChanged("Status");
				OnPropertyChanged("CanClaim");
				OnPropertyChanged("Reward");
				OnPropertyChanged("Bonus");
			}
		}
	}
}
