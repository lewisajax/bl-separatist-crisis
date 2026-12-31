using TaleWorlds.Core;
using TaleWorlds.Engine.GauntletUI;
using TaleWorlds.InputSystem;
using TaleWorlds.MountAndBlade.View.Screens;
using TaleWorlds.ScreenSystem;

namespace SeparatistCrisis.CityServices
{
	[GameStateScreen(typeof(GalacticAchievementState))]
	public sealed class GalacticAchievementScreen : ScreenBase, IGameStateListener
	{
		private GauntletLayer layer;

		private GalacticAchievementVM vm;

		public GalacticAchievementScreen(GalacticAchievementState s)
		{
		}

		protected override void OnInitialize()
		{
			base.OnInitialize();
			vm = new GalacticAchievementVM(GalacticAchievements.Current, () =>
			{
				Game.Current.GameStateManager.PopState();
			});
			layer = new GauntletLayer("GalacticAchievements", 100);
			layer.IsFocusLayer = true;
			layer.LoadMovie("GalacticAchievements", vm);
			AddLayer(layer);
			layer.InputRestrictions.SetInputRestrictions();
		}

		protected override void OnFrameTick(float dt)
		{
			base.OnFrameTick(dt);
			if (layer != null && layer.Input.IsKeyPressed(InputKey.Escape))
			{
				Game.Current.GameStateManager.PopState();
			}
		}

		protected override void OnFinalize()
		{
			if (layer != null)
			{
				layer.InputRestrictions.ResetInputRestrictions();
				RemoveLayer(layer);
				layer = null;
			}
			vm?.OnFinalize();
			vm = null;
			base.OnFinalize();
		}

		void IGameStateListener.OnActivate()
		{
		}

		void IGameStateListener.OnDeactivate()
		{
		}

		void IGameStateListener.OnInitialize()
		{
		}

		void IGameStateListener.OnFinalize()
		{
		}
	}
}
