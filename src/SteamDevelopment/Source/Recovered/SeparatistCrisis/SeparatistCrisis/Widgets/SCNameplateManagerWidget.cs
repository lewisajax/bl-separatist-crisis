using System.Collections.Generic;
using TaleWorlds.GauntletUI;
using TaleWorlds.GauntletUI.BaseTypes;
using TaleWorlds.TwoDimension;

namespace SeparatistCrisis.Widgets;

public class SCNameplateManagerWidget(UIContext context) : Widget(context)
{
	private readonly List<SCNameplateWidget> _visibleNameplates = new List<SCNameplateWidget>();

	private List<SCNameplateWidget> _allChildrenNameplates = new List<SCNameplateWidget>();

	protected override void OnRender(TwoDimensionContext twoDimensionContext, TwoDimensionDrawContext drawContext)
	{
		_visibleNameplates.Clear();
		foreach (SCNameplateWidget allChildrenNameplate in _allChildrenNameplates)
		{
			if (allChildrenNameplate != null && allChildrenNameplate.IsVisibleOnMap)
			{
				_visibleNameplates.Add(allChildrenNameplate);
			}
		}
		foreach (SCNameplateWidget visibleNameplate in _visibleNameplates)
		{
			visibleNameplate.DisableRender = false;
			visibleNameplate.Render(twoDimensionContext, drawContext);
			visibleNameplate.DisableRender = true;
		}
	}

	protected override void OnChildAdded(Widget child)
	{
		base.OnChildAdded(child);
		child.DisableRender = true;
		_allChildrenNameplates.Add(child as SCNameplateWidget);
	}

	protected override void OnBeforeChildRemoved(Widget child)
	{
		base.OnBeforeChildRemoved(child);
		_allChildrenNameplates.Remove(child as SCNameplateWidget);
	}

	protected override void OnDisconnectedFromRoot()
	{
		base.OnDisconnectedFromRoot();
		_allChildrenNameplates.Clear();
		_allChildrenNameplates = null;
	}
}
