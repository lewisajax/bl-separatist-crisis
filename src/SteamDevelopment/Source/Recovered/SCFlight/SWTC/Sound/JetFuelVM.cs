using System;
using TaleWorlds.Library;

namespace SWTC.Sound;

internal sealed class JetFuelVM : ViewModel
{
	private bool _show;

	private bool _s1;

	private bool _s2;

	private bool _s3;

	private bool _low;

	private bool _empty;

	private bool _thrust;

	private bool _i1;

	private bool _i2;

	private bool _i3;

	private bool _ticks;

	private float _fuel = 6f;

	private float _max = 6f;

	private float _mark = 1f;

	private float _alpha = 1f;

	private float _pulse;

	private float _flash;

	private string _pct = "";

	private readonly float[] _seg = new float[10];

	[DataSourceProperty]
	public bool IsBarVisible
	{
		get
		{
			return _show;
		}
		set
		{
			if (SetB(ref _show, value))
			{
				OnPropertyChanged("IsBarVisible");
			}
		}
	}

	[DataSourceProperty]
	public float Fuel
	{
		get
		{
			return _fuel;
		}
		set
		{
			if (SetF(ref _fuel, value, 0.004f))
			{
				OnPropertyChanged("Fuel");
			}
		}
	}

	[DataSourceProperty]
	public float FuelMax
	{
		get
		{
			return _max;
		}
		set
		{
			if (SetF(ref _max, value, 0f))
			{
				OnPropertyChanged("FuelMax");
			}
		}
	}

	[DataSourceProperty]
	public float Mark
	{
		get
		{
			return _mark;
		}
		set
		{
			if (SetF(ref _mark, value, 0f))
			{
				OnPropertyChanged("Mark");
			}
		}
	}

	[DataSourceProperty]
	public bool ShowStyle1
	{
		get
		{
			return _s1;
		}
		set
		{
			if (SetB(ref _s1, value))
			{
				OnPropertyChanged("ShowStyle1");
			}
		}
	}

	[DataSourceProperty]
	public bool ShowStyle2
	{
		get
		{
			return _s2;
		}
		set
		{
			if (SetB(ref _s2, value))
			{
				OnPropertyChanged("ShowStyle2");
			}
		}
	}

	[DataSourceProperty]
	public bool ShowStyle3
	{
		get
		{
			return _s3;
		}
		set
		{
			if (SetB(ref _s3, value))
			{
				OnPropertyChanged("ShowStyle3");
			}
		}
	}

	[DataSourceProperty]
	public bool ShowTicks
	{
		get
		{
			return _ticks;
		}
		set
		{
			if (SetB(ref _ticks, value))
			{
				OnPropertyChanged("ShowTicks");
			}
		}
	}

	[DataSourceProperty]
	public bool IsLow
	{
		get
		{
			return _low;
		}
		set
		{
			if (SetB(ref _low, value))
			{
				OnPropertyChanged("IsLow");
				OnPropertyChanged("IsNotLow");
			}
		}
	}

	[DataSourceProperty]
	public bool IsNotLow => !_low;

	[DataSourceProperty]
	public bool IsEmpty
	{
		get
		{
			return _empty;
		}
		set
		{
			if (SetB(ref _empty, value))
			{
				OnPropertyChanged("IsEmpty");
			}
		}
	}

	[DataSourceProperty]
	public bool IsThrusting
	{
		get
		{
			return _thrust;
		}
		set
		{
			if (SetB(ref _thrust, value))
			{
				OnPropertyChanged("IsThrusting");
			}
		}
	}

	[DataSourceProperty]
	public bool ShowIcon1
	{
		get
		{
			return _i1;
		}
		set
		{
			if (SetB(ref _i1, value))
			{
				OnPropertyChanged("ShowIcon1");
			}
		}
	}

	[DataSourceProperty]
	public bool ShowIcon2
	{
		get
		{
			return _i2;
		}
		set
		{
			if (SetB(ref _i2, value))
			{
				OnPropertyChanged("ShowIcon2");
			}
		}
	}

	[DataSourceProperty]
	public bool ShowIcon3
	{
		get
		{
			return _i3;
		}
		set
		{
			if (SetB(ref _i3, value))
			{
				OnPropertyChanged("ShowIcon3");
			}
		}
	}

	[DataSourceProperty]
	public float BarAlpha
	{
		get
		{
			return _alpha;
		}
		set
		{
			if (SetF(ref _alpha, value, 0.01f))
			{
				OnPropertyChanged("BarAlpha");
			}
		}
	}

	[DataSourceProperty]
	public float PulseAlpha
	{
		get
		{
			return _pulse;
		}
		set
		{
			if (SetF(ref _pulse, value, 0.01f))
			{
				OnPropertyChanged("PulseAlpha");
			}
		}
	}

	[DataSourceProperty]
	public float FullFlash
	{
		get
		{
			return _flash;
		}
		set
		{
			if (SetF(ref _flash, value, 0.01f))
			{
				OnPropertyChanged("FullFlash");
			}
		}
	}

	[DataSourceProperty]
	public string PercentText
	{
		get
		{
			return _pct;
		}
		set
		{
			if (value != _pct)
			{
				_pct = value;
				OnPropertyChanged("PercentText");
			}
		}
	}

	[DataSourceProperty]
	public float Seg1
	{
		get
		{
			return _seg[0];
		}
		set
		{
			SetSeg(0, value, "Seg1");
		}
	}

	[DataSourceProperty]
	public float Seg2
	{
		get
		{
			return _seg[1];
		}
		set
		{
			SetSeg(1, value, "Seg2");
		}
	}

	[DataSourceProperty]
	public float Seg3
	{
		get
		{
			return _seg[2];
		}
		set
		{
			SetSeg(2, value, "Seg3");
		}
	}

	[DataSourceProperty]
	public float Seg4
	{
		get
		{
			return _seg[3];
		}
		set
		{
			SetSeg(3, value, "Seg4");
		}
	}

	[DataSourceProperty]
	public float Seg5
	{
		get
		{
			return _seg[4];
		}
		set
		{
			SetSeg(4, value, "Seg5");
		}
	}

	[DataSourceProperty]
	public float Seg6
	{
		get
		{
			return _seg[5];
		}
		set
		{
			SetSeg(5, value, "Seg6");
		}
	}

	[DataSourceProperty]
	public float Seg7
	{
		get
		{
			return _seg[6];
		}
		set
		{
			SetSeg(6, value, "Seg7");
		}
	}

	[DataSourceProperty]
	public float Seg8
	{
		get
		{
			return _seg[7];
		}
		set
		{
			SetSeg(7, value, "Seg8");
		}
	}

	[DataSourceProperty]
	public float Seg9
	{
		get
		{
			return _seg[8];
		}
		set
		{
			SetSeg(8, value, "Seg9");
		}
	}

	[DataSourceProperty]
	public float Seg10
	{
		get
		{
			return _seg[9];
		}
		set
		{
			SetSeg(9, value, "Seg10");
		}
	}

	private static bool SetB(ref bool f, bool v)
	{
		if (f == v)
		{
			return false;
		}
		f = v;
		return true;
	}

	private static bool SetF(ref float f, float v, float eps)
	{
		if (Math.Abs(f - v) <= eps)
		{
			return false;
		}
		f = v;
		return true;
	}

	private void SetSeg(int i, float v, string name)
	{
		if (Math.Abs(_seg[i] - v) > 0.01f)
		{
			_seg[i] = v;
			OnPropertyChanged(name);
		}
	}

	public void SetSegments(float share)
	{
		float num = Math.Max(0f, Math.Min(1f, share)) * 10f;
		for (int i = 0; i < 10; i++)
		{
			float num2 = Math.Max(0f, Math.Min(1f, num - (float)i));
			float num3 = 0.12f + 0.88f * num2;
			switch (i)
			{
			case 0:
				Seg1 = num3;
				break;
			case 1:
				Seg2 = num3;
				break;
			case 2:
				Seg3 = num3;
				break;
			case 3:
				Seg4 = num3;
				break;
			case 4:
				Seg5 = num3;
				break;
			case 5:
				Seg6 = num3;
				break;
			case 6:
				Seg7 = num3;
				break;
			case 7:
				Seg8 = num3;
				break;
			case 8:
				Seg9 = num3;
				break;
			default:
				Seg10 = num3;
				break;
			}
		}
	}
}
