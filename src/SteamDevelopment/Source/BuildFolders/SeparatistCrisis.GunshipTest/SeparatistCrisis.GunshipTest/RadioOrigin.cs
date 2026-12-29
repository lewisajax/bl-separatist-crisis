using TaleWorlds.Core;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public sealed class RadioOrigin : BasicBattleAgentOrigin, IAgentOriginBase
{
	private readonly IBattleCombatant combatant;

	IBattleCombatant IAgentOriginBase.BattleCombatant => combatant;

	bool IAgentOriginBase.IsUnderPlayersCommand => true;

	bool IAgentOriginBase.IsInSameArmyAsPlayer => true;

	public RadioOrigin(BasicCharacterObject c, IBattleCombatant b)
		: base(c)
	{
		combatant = b;
	}
}
