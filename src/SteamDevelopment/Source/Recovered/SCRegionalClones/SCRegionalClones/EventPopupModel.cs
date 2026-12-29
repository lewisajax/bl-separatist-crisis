using System.Collections.Generic;
using TaleWorlds.Core;
using TaleWorlds.Library;

namespace SCRegionalClones;

public sealed class EventPopupModel : ViewModel
{
	private readonly List<InquiryElement> choices;

	[DataSourceProperty]
	public string Title { get; }

	[DataSourceProperty]
	public string Description { get; }

	[DataSourceProperty]
	public string First => choices[0].Title;

	[DataSourceProperty]
	public string Second => choices[1].Title;

	[DataSourceProperty]
	public string FirstHint => choices[0].Hint ?? "";

	[DataSourceProperty]
	public string SecondHint => choices[1].Hint ?? "";

	[DataSourceProperty]
	public bool FirstEnabled => choices[0].IsEnabled;

	[DataSourceProperty]
	public bool SecondEnabled => choices[1].IsEnabled;

	internal EventPopupModel(string title, string desc, List<InquiryElement> list)
	{
		Title = title;
		Description = desc;
		choices = list;
	}

	public void ExecuteFirst()
	{
		if (FirstEnabled)
		{
			EventPopup.Choose(choices[0]);
		}
	}

	public void ExecuteSecond()
	{
		if (SecondEnabled)
		{
			EventPopup.Choose(choices[1]);
		}
	}

	public void ExecuteLeave()
	{
		EventPopup.Choose(null);
	}
}
