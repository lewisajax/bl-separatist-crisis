using System.Collections.Generic;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.BountyHunting;

public class BountyHuntingSaveDefiner : SaveableTypeDefiner
{
	public BountyHuntingSaveDefiner()
		: base(559001)
	{
	}

	protected override void DefineClassTypes()
	{
		AddClassDefinition(typeof(BountyTarget), 1);
		AddClassDefinition(typeof(BountyQuest), 3);
	}

	protected override void DefineEnumTypes()
	{
		AddEnumDefinition(typeof(BountyStatus), 2);
	}

	protected override void DefineContainerDefinitions()
	{
		ConstructContainerDefinition(typeof(List<BountyTarget>));
		ConstructContainerDefinition(typeof(List<string>));
	}
}
