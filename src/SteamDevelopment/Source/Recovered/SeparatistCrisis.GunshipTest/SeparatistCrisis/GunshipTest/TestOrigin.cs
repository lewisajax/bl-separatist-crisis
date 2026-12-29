using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public sealed class TestOrigin : BasicBattleAgentOrigin, IAgentOriginBase
{
	private readonly IBattleCombatant combatant;

	IBattleCombatant IAgentOriginBase.BattleCombatant => combatant;

	public TestOrigin(BasicCharacterObject c, IBattleCombatant b)
		: base(c)
	{
		combatant = b;
	}
}
