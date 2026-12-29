using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Library;
using TaleWorlds.MountAndBlade;
using TaleWorlds.MountAndBlade.CustomBattle.CustomBattle;

namespace SeparatistCrisis.CustomBattle;

public class SCArmyCompositionGroupVM : ViewModel
{
	private readonly bool _isPlayerSide;

	private bool _updatingSliders;

	private BasicCultureObject? _selectedCulture;

	private readonly MBReadOnlyList<SkillObject> _allSkills = Game.Current.ObjectManager.GetObjectTypeList<SkillObject>();

	private readonly List<BasicCharacterObject> _allCharacterObjects = new List<BasicCharacterObject>();

	private SCArmyCompositionItemVM _meleeInfantryComposition;

	private SCArmyCompositionItemVM _rangedInfantryComposition;

	private SCArmyCompositionItemVM _meleeCavalryComposition;

	private SCArmyCompositionItemVM _rangedCavalryComposition;

	private int _armySize;

	private int _maxArmySize;

	private int _minArmySize;

	private string _armySizeTitle;

	public int[] CompositionValues { get; set; }

	public SCTroopSelectionItemListVM? ItemListVM { get; private set; }

	public int ArmySize
	{
		get
		{
			return _armySize;
		}
		set
		{
			if (_armySize != (int)MathF.Clamp(value, MinArmySize, MaxArmySize))
			{
				_armySize = (int)MathF.Clamp(value, MinArmySize, MaxArmySize);
				OnPropertyChangedWithValue(_armySize, "ArmySize");
			}
		}
	}

	public int MaxArmySize
	{
		get
		{
			return _maxArmySize;
		}
		set
		{
			if (_maxArmySize != value)
			{
				_maxArmySize = value;
				OnPropertyChangedWithValue(value, "MaxArmySize");
			}
		}
	}

	public int MinArmySize
	{
		get
		{
			return _minArmySize;
		}
		set
		{
			if (_minArmySize != value)
			{
				_minArmySize = value;
				OnPropertyChangedWithValue(value, "MinArmySize");
			}
		}
	}

	[DataSourceProperty]
	public SCArmyCompositionItemVM MeleeInfantryComposition
	{
		get
		{
			return _meleeInfantryComposition;
		}
		set
		{
			if (value != _meleeInfantryComposition)
			{
				_meleeInfantryComposition = value;
				OnPropertyChangedWithValue(value, "MeleeInfantryComposition");
			}
		}
	}

	[DataSourceProperty]
	public SCArmyCompositionItemVM RangedInfantryComposition
	{
		get
		{
			return _rangedInfantryComposition;
		}
		set
		{
			if (value != _rangedInfantryComposition)
			{
				_rangedInfantryComposition = value;
				OnPropertyChangedWithValue(value, "RangedInfantryComposition");
			}
		}
	}

	[DataSourceProperty]
	public SCArmyCompositionItemVM MeleeCavalryComposition
	{
		get
		{
			return _meleeCavalryComposition;
		}
		set
		{
			if (value != _meleeCavalryComposition)
			{
				_meleeCavalryComposition = value;
				OnPropertyChangedWithValue(value, "MeleeCavalryComposition");
			}
		}
	}

	[DataSourceProperty]
	public SCArmyCompositionItemVM RangedCavalryComposition
	{
		get
		{
			return _rangedCavalryComposition;
		}
		set
		{
			if (value != _rangedCavalryComposition)
			{
				_rangedCavalryComposition = value;
				OnPropertyChangedWithValue(value, "RangedCavalryComposition");
			}
		}
	}

	[DataSourceProperty]
	public string ArmySizeTitle
	{
		get
		{
			return _armySizeTitle;
		}
		set
		{
			if (value != _armySizeTitle)
			{
				_armySizeTitle = value;
				OnPropertyChangedWithValue(value, "ArmySizeTitle");
			}
		}
	}

	public SCArmyCompositionGroupVM(bool isPlayerSide, SCTroopSelectionPopUpVM troopTypeSelectionPopUp)
	{
		_isPlayerSide = isPlayerSide;
		MinArmySize = 1;
		MaxArmySize = BannerlordConfig.MaxBattleSize;
		foreach (BasicCharacterObject item in from c in Game.Current.ObjectManager.GetObjectTypeList<BasicCharacterObject>()
			where c.IsSoldier && !c.IsObsolete
			select c)
		{
			_allCharacterObjects.Add(item);
		}
		CompositionValues = new int[4];
		CompositionValues[0] = 25;
		CompositionValues[1] = 25;
		CompositionValues[2] = 25;
		CompositionValues[3] = 25;
		ItemListVM = new SCTroopSelectionItemListVM();
		MeleeInfantryComposition = new SCArmyCompositionItemVM(SCArmyCompositionItemVM.CompositionType.MeleeInfantry, _allCharacterObjects, _allSkills, UpdateSliders, OnPopUpDone, troopTypeSelectionPopUp, ItemListVM, CompositionValues);
		RangedInfantryComposition = new SCArmyCompositionItemVM(SCArmyCompositionItemVM.CompositionType.RangedInfantry, _allCharacterObjects, _allSkills, UpdateSliders, OnPopUpDone, troopTypeSelectionPopUp, ItemListVM, CompositionValues);
		MeleeCavalryComposition = new SCArmyCompositionItemVM(SCArmyCompositionItemVM.CompositionType.MeleeCavalry, _allCharacterObjects, _allSkills, UpdateSliders, OnPopUpDone, troopTypeSelectionPopUp, ItemListVM, CompositionValues);
		RangedCavalryComposition = new SCArmyCompositionItemVM(SCArmyCompositionItemVM.CompositionType.RangedCavalry, _allCharacterObjects, _allSkills, UpdateSliders, OnPopUpDone, troopTypeSelectionPopUp, ItemListVM, CompositionValues);
		ItemListVM.MeleeTroopTypes = MeleeInfantryComposition.TroopTypes;
		ItemListVM.RangedTroopTypes = RangedInfantryComposition.TroopTypes;
		ItemListVM.CavalryTroopTypes = MeleeCavalryComposition.TroopTypes;
		ItemListVM.MountedArcherTroopTypes = RangedCavalryComposition.TroopTypes;
		ArmySize = BannerlordConfig.GetRealBattleSize() / 5;
		RefreshValues();
	}

	public void OnPopUpDone()
	{
		SCArmyCompositionItemVM[] array = new SCArmyCompositionItemVM[4] { MeleeInfantryComposition, RangedInfantryComposition, MeleeCavalryComposition, RangedCavalryComposition };
		for (int i = 0; i < array.Length; i++)
		{
			if (array[i].TroopTypes.Count <= 0)
			{
				for (int j = 0; j < array.Length; j++)
				{
					if (array[j].TroopTypes.Count > 0)
					{
						array[j].IsValid = true;
					}
				}
				UpdateSliders(0, i);
				array[i].IsValid = false;
			}
			else if (!array[i].IsValid)
			{
				array[i].IsValid = true;
			}
		}
		RefreshValues();
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		ArmySizeTitle = GameTexts.FindText("str_army_size").ToString();
		MeleeInfantryComposition.RefreshValues();
		RangedInfantryComposition.RefreshValues();
		MeleeCavalryComposition.RefreshValues();
		RangedCavalryComposition.RefreshValues();
	}

	private static int SumOfValues(int[] array, bool[] enabledArray, int excludedIndex = -1)
	{
		int num = 0;
		for (int i = 0; i < array.Length; i++)
		{
			if (enabledArray[i] && excludedIndex != i)
			{
				num += array[i];
			}
		}
		return num;
	}

	public void SetCurrentSelectedCulture(BasicCultureObject selectedCulture)
	{
		if (_selectedCulture != selectedCulture)
		{
			MeleeInfantryComposition.SetCurrentSelectedCulture(selectedCulture);
			RangedInfantryComposition.SetCurrentSelectedCulture(selectedCulture);
			MeleeCavalryComposition.SetCurrentSelectedCulture(selectedCulture);
			RangedCavalryComposition.SetCurrentSelectedCulture(selectedCulture);
			_selectedCulture = selectedCulture;
		}
	}

	private void UpdateSliders(int value, int changedSliderIndex)
	{
		if (_updatingSliders)
		{
			return;
		}
		_updatingSliders = true;
		bool[] array = new bool[4]
		{
			!MeleeInfantryComposition.IsLocked,
			!RangedInfantryComposition.IsLocked,
			!MeleeCavalryComposition.IsLocked,
			!RangedCavalryComposition.IsLocked
		};
		int[] array2 = new int[4]
		{
			CompositionValues[0],
			CompositionValues[1],
			CompositionValues[2],
			CompositionValues[3]
		};
		int[] array3 = new int[4]
		{
			CompositionValues[0],
			CompositionValues[1],
			CompositionValues[2],
			CompositionValues[3]
		};
		int num = array.Count((bool s) => s);
		if (array[changedSliderIndex])
		{
			num--;
		}
		if (num > 0)
		{
			int num2 = SumOfValues(array2, array);
			if (value >= num2)
			{
				value = num2;
			}
			int num3 = value - array2[changedSliderIndex];
			if (num3 != 0)
			{
				int num4 = SumOfValues(array2, array, changedSliderIndex);
				int num5 = num4 - num3;
				if (num5 > 0)
				{
					int num6 = 0;
					array3[changedSliderIndex] = value;
					for (int num7 = 0; num7 < array.Length; num7++)
					{
						if (changedSliderIndex != num7 && array[num7] && array2[num7] != 0)
						{
							int num8 = MathF.Round((float)array2[num7] / (float)num4 * (float)num5);
							num6 += num8;
							array3[num7] = num8;
						}
					}
					int num9 = num5 - num6;
					if (num9 != 0)
					{
						int num10 = 0;
						for (int num11 = 0; num11 < array.Length; num11++)
						{
							if (array[num11] && num11 != changedSliderIndex && 0 < array2[num11] + num9 && 100 > array2[num11] + num9)
							{
								num10++;
							}
						}
						for (int num12 = 0; num12 < array.Length; num12++)
						{
							if (array[num12] && num12 != changedSliderIndex && 0 < array2[num12] + num9 && 100 > array2[num12] + num9)
							{
								int num13 = MathF.Round((float)num9 / (float)num10);
								array3[num12] += num13;
								num9 -= num13;
							}
						}
						if (num9 != 0)
						{
							for (int num14 = 0; num14 < array.Length; num14++)
							{
								if (array[num14] && num14 != changedSliderIndex && 0 <= array2[num14] + num9 && 100 >= array2[num14] + num9)
								{
									array3[num14] += num9;
									break;
								}
							}
						}
					}
				}
				else
				{
					array3[changedSliderIndex] = value;
					for (int num15 = 0; num15 < array.Length; num15++)
					{
						if (changedSliderIndex != num15 && array[num15])
						{
							array3[num15] = 0;
						}
					}
				}
			}
		}
		SetArmyCompositionValue(0, array3[0], MeleeInfantryComposition);
		SetArmyCompositionValue(1, array3[1], RangedInfantryComposition);
		SetArmyCompositionValue(2, array3[2], MeleeCavalryComposition);
		SetArmyCompositionValue(3, array3[3], RangedCavalryComposition);
		_updatingSliders = false;
	}

	private void SetArmyCompositionValue(int index, int value, SCArmyCompositionItemVM composition)
	{
		CompositionValues[index] = value;
		composition.RefreshCompositionValue();
	}

	public void ExecuteRandomize()
	{
		ArmySize = MBRandom.RandomInt(MinArmySize, MaxArmySize);
		int num = MBRandom.RandomInt(100);
		int num2 = MBRandom.RandomInt(100);
		int num3 = MBRandom.RandomInt(100);
		int num4 = MBRandom.RandomInt(100);
		int num5 = num + num2 + num3 + num4;
		int num6 = MathF.Round(100f * ((float)num / (float)num5));
		int num7 = MathF.Round(100f * ((float)num2 / (float)num5));
		int num8 = MathF.Round(100f * ((float)num3 / (float)num5));
		int compositionValue = 100 - (num6 + num7 + num8);
		MeleeInfantryComposition.ExecuteRandomize(num6);
		RangedInfantryComposition.ExecuteRandomize(num7);
		MeleeCavalryComposition.ExecuteRandomize(num8);
		RangedCavalryComposition.ExecuteRandomize(compositionValue);
	}

	public void OnPlayerTypeChange(CustomBattlePlayerType playerType)
	{
		MinArmySize = ((playerType == CustomBattlePlayerType.Commander) ? 1 : 2);
		ArmySize = (int)MathF.Clamp(ArmySize, MinArmySize, MaxArmySize);
	}
}
