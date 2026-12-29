using TaleWorlds.InputSystem;

namespace SeparatistCrisis.InputSystem;

public sealed class SCGameKeyContext : GameKeyContext
{
	public static SCGameKeyContext Current { get; private set; }

	public SCGameKeyContext()
		: base("SCGameKeyContext", 110)
	{
		Current = this;
		RegisterHotKeys();
		RegisterGameKeys();
		RegisterGameAxisKeys();
	}

	private void RegisterHotKeys()
	{
	}

	private void RegisterGameKeys()
	{
		RegisterGameKey(new GameKey(109, "SwitchFiringMode", "SeparatistCrisis", InputKey.MiddleMouseButton, "SCGameKeyContext"));
	}

	private void RegisterGameAxisKeys()
	{
	}
}
