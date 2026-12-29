using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.Missions;

public class AbilityControllerLeaveLogic : MissionLogic
{
	public bool IsAbilitySelectionActive { get; private set; }

	public void SetIsAbilitySelectionActive(bool isActive)
	{
		IsAbilitySelectionActive = isActive;
		Debug.Print("IsAbilitySelectionActive: " + isActive);
	}

	public override InquiryData OnEndMissionRequest(out bool canLeave)
	{
		canLeave = !IsAbilitySelectionActive;
		return null;
	}
}
