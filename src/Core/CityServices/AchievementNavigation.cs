using SandBox.View.Map.Navigation;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;

namespace SeparatistCrisis.CityServices
{
	public sealed class AchievementNavigation : MapNavigationElementBase
	{
		public override string StringId => "sc_achievements";

		public override bool IsActive => _game.GameStateManager.ActiveState is GalacticAchievementState;

		public override bool IsLockingNavigation => false;

		public override bool HasAlert => false;

		public AchievementNavigation(MapNavigationHandler h)
			: base(h)
		{
		}

		protected override NavigationPermissionItem GetPermission()
		{
			return new NavigationPermissionItem(!IsActive && GalacticAchievements.Current != null, null);
		}

		protected override TextObject GetTooltip()
		{
			return new TextObject("Galactic Achievements");
		}

		protected override TextObject GetAlertTooltip()
		{
			return TextObject.GetEmpty();
		}

		public override void OpenView()
		{
			if (!IsActive && GalacticAchievements.Current != null)
			{
				GalacticAchievementState gameState = _game.GameStateManager.CreateState<GalacticAchievementState>();
				_game.GameStateManager.PushState(gameState);
			}
		}

		public override void OpenView(params object[] parameters)
		{
			OpenView();
		}

		public override void GoToLink()
		{
		}
	}
}
