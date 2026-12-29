using SandBox.View.Map.Navigation;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Localization;

namespace SeparatistCrisis.BountyHunting.UI;

public class BountyNavigationElement : MapNavigationElementBase
{
	public override string StringId => "bounty";

	public override bool IsActive => _game.GameStateManager.ActiveState is BountiesOnPlayerState;

	public override bool IsLockingNavigation => false;

	public override bool HasAlert => false;

	public BountyNavigationElement(MapNavigationHandler handler)
		: base(handler)
	{
	}

	protected override NavigationPermissionItem GetPermission()
	{
		if (IsActive)
		{
			return new NavigationPermissionItem(isAuthorized: false, null);
		}
		return new NavigationPermissionItem(isAuthorized: true, null);
	}

	protected override TextObject GetTooltip()
	{
		return new TextObject("{=BountyNavTooltip}Bounties on you");
	}

	protected override TextObject GetAlertTooltip()
	{
		return TextObject.GetEmpty();
	}

	public override void OpenView()
	{
		BountiesOnPlayerState bountiesOnPlayerState = _game.GameStateManager.CreateState<BountiesOnPlayerState>();
		bountiesOnPlayerState.Behavior = Campaign.Current.GetCampaignBehavior<BountyHunterBehavior>();
		_game.GameStateManager.PushState(bountiesOnPlayerState);
	}

	public override void OpenView(params object[] parameters)
	{
		OpenView();
	}

	public override void GoToLink()
	{
	}
}
