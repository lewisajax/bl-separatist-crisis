using TaleWorlds.Core;
using TaleWorlds.Engine;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public sealed class LaatCrewMachine : UsableMachine
{
	public override TextObject GetActionTextForStandingPoint(UsableMissionObject point)
	{
		return new TextObject("LAAT crew station");
	}

	public override TextObject GetDescriptionText(WeakGameEntity entity, Agent agent)
	{
		return new TextObject("LAAT crew platform");
	}

	protected override float GetDetachmentWeightAux(BattleSideEnum side)
	{
		return 0f;
	}
}
