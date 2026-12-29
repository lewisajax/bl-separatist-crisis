using TaleWorlds.Library;

namespace SeparatistCrisis.GunshipTest;

public sealed class RadioHudVM : ViewModel
{
	private string status = "";

	private string detail = "";

	private bool visible;

	private bool cooling;

	private string cooldownText = "";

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

	[DataSourceProperty]
	public string Detail
	{
		get
		{
			return detail;
		}
		set
		{
			if (!(detail == value))
			{
				detail = value;
				OnPropertyChangedWithValue(value, "Detail");
			}
		}
	}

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
}
