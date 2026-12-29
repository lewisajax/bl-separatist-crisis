using TaleWorlds.Library;

namespace SeparatistCrisis.Force;

public sealed class ForceHudVM : ViewModel
{
	private bool visible;

	private bool cooling;

	private string nameText = "";

	private string cooldownText = "";

	private string status = "";

	[DataSourceProperty]
	public bool IsVisible
	{
		get
		{
			return visible;
		}
		set
		{
			if (visible != value)
			{
				visible = value;
				OnPropertyChangedWithValue(value, "IsVisible");
			}
		}
	}

	[DataSourceProperty]
	public bool IsCooling
	{
		get
		{
			return cooling;
		}
		set
		{
			if (cooling != value)
			{
				cooling = value;
				OnPropertyChangedWithValue(value, "IsCooling");
			}
		}
	}

	[DataSourceProperty]
	public string NameText
	{
		get
		{
			return nameText;
		}
		set
		{
			if (!(nameText == value))
			{
				nameText = value;
				OnPropertyChangedWithValue(value, "NameText");
			}
		}
	}

	[DataSourceProperty]
	public string CooldownText
	{
		get
		{
			return cooldownText;
		}
		set
		{
			if (!(cooldownText == value))
			{
				cooldownText = value;
				OnPropertyChangedWithValue(value, "CooldownText");
			}
		}
	}

	[DataSourceProperty]
	public string Status
	{
		get
		{
			return status;
		}
		set
		{
			if (!(status == value))
			{
				status = value;
				OnPropertyChangedWithValue(value, "Status");
			}
		}
	}

	internal void Update(int selected, int remaining)
	{
		IsVisible = true;
		NameText = ((selected >= 0) ? Powers.Name[selected] : "Select Force power");
		IsCooling = selected >= 0 && remaining > 0;
		CooldownText = (IsCooling ? remaining.ToString() : "");
		string text;
		if (selected >= 0)
		{
			text = (IsCooling ? "RECHARGING" : "B  |  READY");
		}
		else
		{
			text = "Hold C";
		}
		Status = text;
	}
}
