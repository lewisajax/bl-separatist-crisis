using System.Collections.Generic;
using System.Linq;
using System.Text;
using TaleWorlds.Library;
using TaleWorlds.Localization;

namespace SeparatistCrisis.Helpers;

internal static class MessageHelper
{
	public static void SendFailedActionMessage(string action, List<string> exceptions)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(action);
		if (exceptions.Count > 0)
		{
			stringBuilder.Append(exceptions.First());
		}
		InformationManager.DisplayMessage(new InformationMessage(stringBuilder.ToString()));
	}

	public static void SendFailedActionMessage(string action, List<TextObject> exceptions)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append(action);
		if (exceptions.Count > 0)
		{
			stringBuilder.Append(exceptions.First());
		}
		InformationManager.DisplayMessage(new InformationMessage(stringBuilder.ToString()));
	}
}
