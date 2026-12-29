using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;

namespace SeparatistCrisis.GunshipTest;

public sealed class GunnerInput : AgentComponent
{
	public volatile bool AttackHeld;

	public volatile bool Restrained;

	public Agent Target;

	public bool Bubble;

	public bool BubbleReady;

	public Vec3 BubbleMuzzle;

	public Vec3 BubbleForward;

	public GunnerInput(Agent agent)
		: base(agent)
	{
	}

	public override void OnAIInputSet(ref Agent.EventControlFlag events, ref Agent.MovementControlFlag movement, ref Vec2 input)
	{
		if (Restrained)
		{
			input = Vec2.Zero;
			events &= ~(Agent.EventControlFlag.Dismount | Agent.EventControlFlag.Mount | Agent.EventControlFlag.Jump | Agent.EventControlFlag.Kick);
			movement = (AttackHeld ? Agent.MovementControlFlag.AttackDown : Agent.MovementControlFlag.None);
		}
	}
}
