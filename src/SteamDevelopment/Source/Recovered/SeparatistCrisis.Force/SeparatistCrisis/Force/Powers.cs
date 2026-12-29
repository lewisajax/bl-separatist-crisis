using TaleWorlds.Library;

namespace SeparatistCrisis.Force;

internal static class Powers
{
	internal static readonly string[] Id = new string[3] { "abi_force_push", "abi_force_choke", "abi_force_lightning" };

	internal static readonly string[] Name = new string[3] { "Force Push", "Force Choke", "Force Lightning" };

	internal static readonly string[] Book = new string[3] { "sc_book_force_push", "sc_book_force_choke", "sc_book_force_lightning" };

	internal static readonly float[] Cooldown = new float[3] { 12f, 16f, 20f };

	internal static readonly int[] Damage = new int[3] { 10, 30, 25 };

	internal static void Say(string text)
	{
		InformationManager.DisplayMessage(new InformationMessage(text));
	}
}
