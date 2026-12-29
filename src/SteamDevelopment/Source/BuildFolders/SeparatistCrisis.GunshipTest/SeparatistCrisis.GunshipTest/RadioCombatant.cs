using System;
using TaleWorlds.Core;
using TaleWorlds.Localization;

namespace SeparatistCrisis.GunshipTest;

public sealed class RadioCombatant : IBattleCombatant
{
	private readonly IBattleCombatant source;

	public TextObject Name => new TextObject("Republic reinforcements");

	public BattleSideEnum Side => source.Side;

	public BasicCultureObject BasicCulture => source.BasicCulture;

	public BasicCharacterObject General => source.General;

	public Tuple<uint, uint> PrimaryColorPair => source.PrimaryColorPair;

	public Banner Banner => source.Banner;

	public BattleEnvironment CurrentBattleEnvironment => source.CurrentBattleEnvironment;

	public RadioCombatant(IBattleCombatant source)
	{
		if (source == null)
		{
			throw new ArgumentNullException("source");
		}
		this.source = source;
	}

	public int GetTacticsSkillAmount()
	{
		return source.GetTacticsSkillAmount();
	}

	public int GetNumberOfMissionReadyTroops()
	{
		return 0;
	}

	public bool IsUnderPlayersCommand(BattleSideEnum side)
	{
		return side == Side;
	}
}
