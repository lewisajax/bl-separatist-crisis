using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection.Generic;
using TaleWorlds.Core.ViewModelCollection.Information;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.CustomBattle;
using TaleWorlds.MountAndBlade.CustomBattle.CustomBattle;

namespace SeparatistCrisis.CustomBattle;

public class SCArmyCompositionItemVM : ViewModel
{
	public enum CompositionType
	{
		MeleeInfantry,
		RangedInfantry,
		MeleeCavalry,
		RangedCavalry
	}

	private readonly MBReadOnlyList<SkillObject> _allSkills;

	private readonly List<BasicCharacterObject> _allCharacterObjects;

	private readonly Action<int, int> _onCompositionValueChanged;

	private readonly SCTroopSelectionPopUpVM _troopTypeSelectionPopUp;

	private BasicCultureObject? _culture;

	private readonly StringItemWithHintVM _typeIconData;

	private readonly CompositionType _type;

	private readonly int[] _compositionValues;

	private MBBindingList<CustomBattleTroopTypeVM> _troopTypes;

	private HintViewModel _invalidHint;

	private HintViewModel _addTroopTypeHint;

	private bool _isLocked;

	private bool _isValid;

	private string _compositionValuePercentageText;

	public Action? OnDone { get; set; }

	public SCTroopSelectionItemListVM? ItemListVM { get; private set; }

	[DataSourceProperty]
	public MBBindingList<CustomBattleTroopTypeVM> TroopTypes
	{
		get
		{
			return _troopTypes;
		}
		set
		{
			if (value != _troopTypes)
			{
				_troopTypes = value;
				OnPropertyChangedWithValue(value, "TroopTypes");
			}
		}
	}

	[DataSourceProperty]
	public HintViewModel InvalidHint
	{
		get
		{
			return _invalidHint;
		}
		set
		{
			if (value != _invalidHint)
			{
				_invalidHint = value;
				OnPropertyChangedWithValue(value, "InvalidHint");
			}
		}
	}

	[DataSourceProperty]
	public HintViewModel AddTroopTypeHint
	{
		get
		{
			return _addTroopTypeHint;
		}
		set
		{
			if (value != _addTroopTypeHint)
			{
				_addTroopTypeHint = value;
				OnPropertyChangedWithValue(value, "AddTroopTypeHint");
			}
		}
	}

	[DataSourceProperty]
	public bool IsLocked
	{
		get
		{
			return _isLocked;
		}
		set
		{
			if (value != _isLocked)
			{
				_isLocked = value;
				OnPropertyChangedWithValue(value, "IsLocked");
			}
		}
	}

	[DataSourceProperty]
	public bool IsValid
	{
		get
		{
			return _isValid;
		}
		set
		{
			if (value != _isValid)
			{
				_isValid = value;
				OnPropertyChangedWithValue(value, "IsValid");
			}
			OnValidityChanged(value);
		}
	}

	[DataSourceProperty]
	public int CompositionValue
	{
		get
		{
			return _compositionValues[(int)_type];
		}
		set
		{
			if (value != _compositionValues[(int)_type])
			{
				_onCompositionValueChanged(value, (int)_type);
			}
		}
	}

	[DataSourceProperty]
	public string CompositionValuePercentageText
	{
		get
		{
			return _compositionValuePercentageText;
		}
		set
		{
			if (value != _compositionValuePercentageText)
			{
				_compositionValuePercentageText = value;
				OnPropertyChangedWithValue(value, "CompositionValuePercentageText");
			}
		}
	}

	public SCArmyCompositionItemVM(CompositionType type, List<BasicCharacterObject> allCharacterObjects, MBReadOnlyList<SkillObject> allSkills, Action<int, int> onCompositionValueChanged, Action onPopUpDone, SCTroopSelectionPopUpVM troopTypeSelectionPopUp, SCTroopSelectionItemListVM? itemList, int[] compositionValues)
	{
		_allCharacterObjects = allCharacterObjects;
		_allSkills = allSkills;
		_onCompositionValueChanged = onCompositionValueChanged;
		_troopTypeSelectionPopUp = troopTypeSelectionPopUp;
		_type = type;
		_compositionValues = compositionValues;
		_typeIconData = GetTroopTypeIconData(type);
		TroopTypes = new MBBindingList<CustomBattleTroopTypeVM>();
		InvalidHint = new HintViewModel(new TextObject("{=iSQTtNUD}This faction doesn't have this troop type."));
		AddTroopTypeHint = new HintViewModel(new TextObject("{=eMbuGGus}Select troops to spawn in formation."));
		UpdatePercentageText(_compositionValues[(int)_type]);
		ItemListVM = itemList;
		OnDone = onPopUpDone;
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
	}

	public void SetCurrentSelectedCulture(BasicCultureObject culture)
	{
		IsLocked = false;
		_culture = culture;
		PopulateTroopTypes();
	}

	public void ExecuteRandomize(int compositionValue)
	{
		IsValid = true;
		IsLocked = false;
		CompositionValue = compositionValue;
		IsValid = TroopTypes.Count > 0;
		TroopTypes.ApplyActionOnAllItems((CustomBattleTroopTypeVM x) =>
		{
			x.ExecuteRandomize();
		});
		if (!TroopTypes.Any((CustomBattleTroopTypeVM x) => x.IsSelected) && IsValid)
		{
			TroopTypes[0].IsSelected = true;
		}
	}

	public void ExecuteAddTroopTypes()
	{
		string title = GameTexts.FindText("str_custom_battle_choose_troop", _type.ToString()).ToString();
		SCTroopSelectionPopUpVM troopTypeSelectionPopUp = _troopTypeSelectionPopUp;
		if (troopTypeSelectionPopUp != null)
		{
			ResetFilters(ItemListVM);
			troopTypeSelectionPopUp.ItemList = ItemListVM;
			troopTypeSelectionPopUp.OnDone = OnDone;
			troopTypeSelectionPopUp.OpenPopUp(title);
		}
	}

	public void ResetFilters(SCTroopSelectionItemListVM? itemList)
	{
		TextObject textObject = _type switch
		{
			CompositionType.MeleeCavalry => SCTroopSelectionItemListVM.FilterClassCavalary, 
			CompositionType.RangedCavalry => SCTroopSelectionItemListVM.FilterClassMountedArcher, 
			CompositionType.RangedInfantry => SCTroopSelectionItemListVM.FilterClassRanged, 
			_ => SCTroopSelectionItemListVM.FilterClassInfantry, 
		};
		if (_culture != null)
		{
			IEnumerable<TextObject> filterNames = new TextObject[3]
			{
				SCTroopSelectionItemListVM.FilterTypeSoldier,
				_culture.Name,
				textObject
			};
			itemList?.ReCheckFilters(filterNames);
		}
	}

	public void RefreshCompositionValue()
	{
		OnPropertyChanged("CompositionValue");
		UpdatePercentageText(_compositionValues[(int)_type]);
	}

	private void UpdatePercentageText(int percentage)
	{
		int variable = (int)MathF.Clamp(percentage, 0f, 100f);
		CompositionValuePercentageText = GameTexts.FindText("str_NUMBER_percent").SetTextVariable("NUMBER", variable).ToString();
	}

	private void OnValidityChanged(bool value)
	{
		IsLocked = false;
		if (!value)
		{
			CompositionValue = 0;
		}
		IsLocked = !value;
	}

	private void PopulateTroopTypes()
	{
		TroopTypes.Clear();
		MBReadOnlyList<BasicCharacterObject> defaultCharacters = GetDefaultCharacters();
		foreach (BasicCharacterObject allCharacterObject in _allCharacterObjects)
		{
			if (IsValidUnitItem(allCharacterObject))
			{
				TroopTypes.Add(new CustomBattleTroopTypeVM(allCharacterObject, _troopTypeSelectionPopUp.OnItemSelectionToggled, _typeIconData, _allSkills, defaultCharacters.Contains(allCharacterObject)));
			}
		}
		IsValid = TroopTypes.Count > 0;
		if (IsValid && !TroopTypes.Any((CustomBattleTroopTypeVM x) => x.IsDefault))
		{
			TroopTypes[0].IsDefault = true;
		}
		TroopTypes.ApplyActionOnAllItems((CustomBattleTroopTypeVM x) =>
		{
			x.IsSelected = x.IsDefault;
		});
	}

	private bool IsValidUnitItem(BasicCharacterObject o)
	{
		if (o == null || _culture != o.Culture)
		{
			return false;
		}
		switch (_type)
		{
		case CompositionType.MeleeInfantry:
			if (o.DefaultFormationClass != FormationClass.Infantry)
			{
				return o.DefaultFormationClass == FormationClass.HeavyInfantry;
			}
			return true;
		case CompositionType.RangedInfantry:
			return o.DefaultFormationClass == FormationClass.Ranged;
		case CompositionType.MeleeCavalry:
			if (o.DefaultFormationClass != FormationClass.Cavalry && o.DefaultFormationClass != FormationClass.HeavyCavalry)
			{
				return o.DefaultFormationClass == FormationClass.LightCavalry;
			}
			return true;
		case CompositionType.RangedCavalry:
			return o.DefaultFormationClass == FormationClass.HorseArcher;
		default:
			return false;
		}
	}

	private MBReadOnlyList<BasicCharacterObject> GetDefaultCharacters()
	{
		MBList<BasicCharacterObject> mBList = new MBList<BasicCharacterObject>();
		FormationClass formation = FormationClass.NumberOfAllFormations;
		switch (_type)
		{
		case CompositionType.MeleeInfantry:
			formation = FormationClass.Infantry;
			break;
		case CompositionType.RangedInfantry:
			formation = FormationClass.Ranged;
			break;
		case CompositionType.MeleeCavalry:
			formation = FormationClass.Cavalry;
			break;
		case CompositionType.RangedCavalry:
			formation = FormationClass.HorseArcher;
			break;
		}
		mBList.Add(CustomBattleHelper.GetDefaultTroopOfFormationForFaction(_culture, formation));
		return mBList;
	}

	public static StringItemWithHintVM GetTroopTypeIconData(CompositionType type, bool isBig = false)
	{
		TextObject empty = TextObject.GetEmpty();
		string text;
		switch (type)
		{
		case CompositionType.MeleeInfantry:
			text = (isBig ? "infantry_big" : "infantry");
			empty = GameTexts.FindText("str_troop_type_name", "Infantry");
			break;
		case CompositionType.RangedInfantry:
			text = (isBig ? "bow_big" : "bow");
			empty = GameTexts.FindText("str_troop_type_name", "Ranged");
			break;
		case CompositionType.MeleeCavalry:
			text = (isBig ? "cavalry_big" : "cavalry");
			empty = GameTexts.FindText("str_troop_type_name", "Cavalry");
			break;
		case CompositionType.RangedCavalry:
			text = (isBig ? "horse_archer_big" : "horse_archer");
			empty = GameTexts.FindText("str_troop_type_name", "HorseArcher");
			break;
		default:
			return new StringItemWithHintVM("", TextObject.GetEmpty());
		}
		return new StringItemWithHintVM("General\\TroopTypeIcons\\icon_troop_type_" + text, new TextObject("{=!}" + empty.ToString()));
	}
}
