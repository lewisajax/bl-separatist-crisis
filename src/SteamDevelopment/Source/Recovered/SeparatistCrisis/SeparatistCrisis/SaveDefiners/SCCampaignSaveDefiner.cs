using System.Collections.Generic;
using SeparatistCrisis.CampaignSystem;
using SeparatistCrisis.Components;
using SeparatistCrisis.ObjectTypes;
using TaleWorlds.CampaignSystem;
using TaleWorlds.CampaignSystem.Settlements;
using TaleWorlds.Library;
using TaleWorlds.SaveSystem;

namespace SeparatistCrisis.SaveDefiners;

public class SCCampaignSaveDefiner : SaveableTypeDefiner
{
	public SCCampaignSaveDefiner()
		: base(6033269)
	{
	}

	protected override void DefineClassTypes()
	{
		AddClassDefinition(typeof(SCCampaign), 1);
		AddClassDefinition(typeof(SCCampaignObjectManager), 2);
		AddClassDefinition(typeof(SettlementGroupComponent), 3);
		AddClassDefinition(typeof(SpaceShip), 4);
		AddClassDefinition(typeof(AssignedSpaceShip), 5);
	}

	protected override void DefineContainerDefinitions()
	{
		ConstructContainerDefinition(typeof(MBList<SpaceShip>));
		ConstructContainerDefinition(typeof(Dictionary<Settlement, MBList<SpaceShip>>));
		ConstructContainerDefinition(typeof(Dictionary<Hero, MBList<SpaceShip>>));
	}
}
