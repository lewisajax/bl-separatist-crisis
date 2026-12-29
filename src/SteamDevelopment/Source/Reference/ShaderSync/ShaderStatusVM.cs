using TaleWorlds.Library;

namespace SeparatistCrisis.ShaderSync;

public sealed class ShaderStatusVM : ViewModel
{
	private string _status = "Shaders sync at startup and compile as needed.";

	[DataSourceProperty]
	public string Status
	{
		get
		{
			return _status;
		}
		set
		{
			if (_status != value)
			{
				_status = value;
				OnPropertyChangedWithValue(value, "Status");
			}
		}
	}
}

