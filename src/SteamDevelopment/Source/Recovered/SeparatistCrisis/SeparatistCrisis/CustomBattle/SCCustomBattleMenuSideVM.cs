using System.Collections.Generic;
using System.Linq;
using TaleWorlds.Core;
using TaleWorlds.Core.ViewModelCollection;
using TaleWorlds.Core.ViewModelCollection.Selector;
using TaleWorlds.Library;
using TaleWorlds.Localization;
using TaleWorlds.MountAndBlade.CustomBattle.CustomBattle;
using TaleWorlds.MountAndBlade.CustomBattle.CustomBattle.SelectionItem;
using TaleWorlds.ObjectSystem;

namespace SeparatistCrisis.CustomBattle;

public class SCCustomBattleMenuSideVM : ViewModel
{
	private readonly TextObject _sideName;

	private readonly bool _isPlayerSide;

	private SCArmyCompositionGroupVM _compositionGroup;

	private SelectorVM<SCFactionItemVM> _factionSelectionGroup;

	private SelectorVM<CharacterItemVM> _characterSelectionGroup;

	private CharacterViewModel _currentSelectedCharacter;

	private string _characterName;

	private string _selectedFactionName;

	private MBBindingList<CharacterEquipmentItemVM> _armorsList;

	private MBBindingList<CharacterEquipmentItemVM> _weaponsList;

	private string _name;

	private string _factionText;

	private string _titleText;

	public BasicCultureObject SelectedFaction { get; private set; }

	public BasicCharacterObject SelectedCharacter { get; private set; }

	public SCCustomBattleMenuSideVM OppositeSide { get; set; }

	[DataSourceProperty]
	public CharacterViewModel CurrentSelectedCharacter
	{
		get
		{
			return _currentSelectedCharacter;
		}
		set
		{
			if (value != _currentSelectedCharacter)
			{
				_currentSelectedCharacter = value;
				OnPropertyChangedWithValue(value, "CurrentSelectedCharacter");
			}
		}
	}

	[DataSourceProperty]
	public string CharacterName
	{
		get
		{
			return _characterName;
		}
		set
		{
			if (value != _characterName)
			{
				_characterName = value;
				OnPropertyChangedWithValue(value, "CharacterName");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> ArmorsList
	{
		get
		{
			return _armorsList;
		}
		set
		{
			if (value != _armorsList)
			{
				_armorsList = value;
				OnPropertyChangedWithValue(value, "ArmorsList");
			}
		}
	}

	[DataSourceProperty]
	public MBBindingList<CharacterEquipmentItemVM> WeaponsList
	{
		get
		{
			return _weaponsList;
		}
		set
		{
			if (value != _weaponsList)
			{
				_weaponsList = value;
				OnPropertyChangedWithValue(value, "WeaponsList");
			}
		}
	}

	[DataSourceProperty]
	public string FactionText
	{
		get
		{
			return _factionText;
		}
		set
		{
			if (value != _factionText)
			{
				_factionText = value;
				OnPropertyChangedWithValue(value, "FactionText");
			}
		}
	}

	[DataSourceProperty]
	public string TitleText
	{
		get
		{
			return _titleText;
		}
		set
		{
			if (value != _titleText)
			{
				_titleText = value;
				OnPropertyChangedWithValue(value, "TitleText");
			}
		}
	}

	[DataSourceProperty]
	public string Name
	{
		get
		{
			return _name;
		}
		set
		{
			if (value != _name)
			{
				_name = value;
				OnPropertyChangedWithValue(value, "Name");
			}
		}
	}

	[DataSourceProperty]
	public SelectorVM<CharacterItemVM> CharacterSelectionGroup
	{
		get
		{
			return _characterSelectionGroup;
		}
		set
		{
			if (value != _characterSelectionGroup)
			{
				_characterSelectionGroup = value;
				OnPropertyChangedWithValue(value, "CharacterSelectionGroup");
			}
		}
	}

	[DataSourceProperty]
	public SCArmyCompositionGroupVM CompositionGroup
	{
		get
		{
			return _compositionGroup;
		}
		set
		{
			if (value != _compositionGroup)
			{
				_compositionGroup = value;
				OnPropertyChangedWithValue(value, "CompositionGroup");
			}
		}
	}

	[DataSourceProperty]
	public SelectorVM<SCFactionItemVM> FactionSelectionGroup
	{
		get
		{
			return _factionSelectionGroup;
		}
		set
		{
			if (value != _factionSelectionGroup)
			{
				_factionSelectionGroup = value;
				OnPropertyChangedWithValue(value, "FactionSelectionGroup");
			}
		}
	}

	[DataSourceProperty]
	public string SelectedFactionName
	{
		get
		{
			return _selectedFactionName;
		}
		set
		{
			if (value != _selectedFactionName)
			{
				_selectedFactionName = value;
				OnPropertyChangedWithValue(value, "SelectedFactionName");
			}
		}
	}

	public SCCustomBattleMenuSideVM(TextObject sideName, bool isPlayerSide, SCTroopSelectionPopUpVM troopTypeSelectionPopUp)
	{
		_sideName = sideName;
		_isPlayerSide = isPlayerSide;
		CompositionGroup = new SCArmyCompositionGroupVM(_isPlayerSide, troopTypeSelectionPopUp);
		FactionSelectionGroup = new SelectorVM<SCFactionItemVM>(0, OnCultureSelection);
		CharacterSelectionGroup = new SelectorVM<CharacterItemVM>(0, OnCharacterSelection);
		ArmorsList = new MBBindingList<CharacterEquipmentItemVM>();
		WeaponsList = new MBBindingList<CharacterEquipmentItemVM>();
		RefreshValues();
	}

	public override void RefreshValues()
	{
		base.RefreshValues();
		Name = _sideName.ToString();
		FactionText = GameTexts.FindText("str_faction").ToString();
		if (_isPlayerSide)
		{
			TitleText = new TextObject("{=bLXleed8}Player Character").ToString();
		}
		else
		{
			TitleText = new TextObject("{=QAYngoNQ}Enemy Character").ToString();
		}
		CharacterSelectionGroup.ItemList.Clear();
		BasicCharacterObject character = MBObjectManager.Instance.GetObject<BasicCharacterObject>("kenobi");
		BasicCharacterObject character2 = MBObjectManager.Instance.GetObject<BasicCharacterObject>("dooku");
		CharacterSelectionGroup.AddItem(new CharacterItemVM(character));
		CharacterSelectionGroup.AddItem(new CharacterItemVM(character2));
		CharacterSelectionGroup.SelectedIndex = ((!_isPlayerSide) ? 1 : 0);
		FactionSelectionGroup.ItemList.Clear();
		BasicCultureObject[] array = (from x in Game.Current.ObjectManager.GetObjectTypeList<BasicCultureObject>()
			where x.IsMainCulture
			select x).ToArray();
		foreach (BasicCultureObject faction in array)
		{
			FactionSelectionGroup.AddItem(new SCFactionItemVM(faction));
		}
		FactionSelectionGroup.SelectedIndex = ((!_isPlayerSide) ? 1 : 0);
		UpdateCharacterVisual();
		CompositionGroup.RefreshValues();
		CharacterSelectionGroup.RefreshValues();
		FactionSelectionGroup.RefreshValues();
	}

	public void OnPlayerTypeChange(CustomBattlePlayerType playerType)
	{
		CompositionGroup.OnPlayerTypeChange(playerType);
	}

	public void OnHeroSelection()
	{
		List<InquiryElement> list = new List<InquiryElement>();
		foreach (BasicCharacterObject item in from x in Game.Current.ObjectManager.GetObjectTypeList<BasicCharacterObject>()
			where x.IsHero && x.Culture == FactionSelectionGroup.SelectedItem.Faction
			select x)
		{
			list.Add(new InquiryElement(new CharacterItemVM(item), item.Name.ToString(), null));
		}
		MBInformationManager.ShowMultiSelectionInquiry(new MultiSelectionInquiryData(new TextObject("Select a Hero").ToString(), string.Empty, list, isExitShown: true, 1, 1, GameTexts.FindText("str_done").ToString(), GameTexts.FindText("str_cancel").ToString(), (List<InquiryElement> selectedElements) =>
		{
			InquiryElement inquiryElement = selectedElements.FirstOrDefault();
			if (inquiryElement != null)
			{
				SelectedCharacter = ((CharacterItemVM)inquiryElement.Identifier).Character;
				CharacterName = SelectedCharacter.Name.ToString();
				UpdateCharacterVisual();
			}
		}, (List<InquiryElement> target) =>
		{
		}, "", isSeachAvailable: true));
	}

	private void OnCultureSelection(SelectorVM<SCFactionItemVM> selector)
	{
		BasicCultureObject basicCultureObject = (SelectedFaction = selector.SelectedItem.Faction);
		CompositionGroup.SetCurrentSelectedCulture(basicCultureObject);
		if (CurrentSelectedCharacter != null)
		{
			CurrentSelectedCharacter.ArmorColor1 = basicCultureObject.Color;
			CurrentSelectedCharacter.ArmorColor2 = basicCultureObject.Color2;
			CurrentSelectedCharacter.BannerCodeText = basicCultureObject.Banner.BannerCode;
		}
		if (basicCultureObject != null)
		{
			SelectedFactionName = basicCultureObject.Name.ToString();
		}
		else
		{
			SelectedFactionName = string.Empty;
		}
		if (OppositeSide == null)
		{
			return;
		}
		int num = 0;
		foreach (SCFactionItemVM item in selector.ItemList)
		{
			SCFactionItemVM sCFactionItemVM = OppositeSide.FactionSelectionGroup.ItemList[num];
			if (num == selector.SelectedIndex)
			{
				sCFactionItemVM.CanBeSelected = false;
			}
			else
			{
				sCFactionItemVM.CanBeSelected = true;
			}
			num++;
		}
	}

	private void OnCharacterSelection(SelectorVM<CharacterItemVM> selector)
	{
		BasicCharacterObject basicCharacterObject = (SelectedCharacter = selector.SelectedItem.Character);
		CharacterName = basicCharacterObject.Name.ToString();
		UpdateCharacterVisual();
		if (OppositeSide == null)
		{
			return;
		}
		int num = 0;
		foreach (CharacterItemVM item in selector.ItemList)
		{
			CharacterItemVM characterItemVM = OppositeSide.CharacterSelectionGroup.ItemList[num];
			if (num == selector.SelectedIndex)
			{
				characterItemVM.CanBeSelected = false;
			}
			else
			{
				characterItemVM.CanBeSelected = true;
			}
			num++;
		}
	}

	public void UpdateCharacterVisual()
	{
		CurrentSelectedCharacter = new CharacterViewModel(CharacterViewModel.StanceTypes.EmphasizeFace);
		CurrentSelectedCharacter.FillFrom(SelectedCharacter, -1, FactionSelectionGroup?.SelectedItem?.Faction.Banner.BannerCode);
		if (FactionSelectionGroup?.SelectedItem != null && FactionSelectionGroup != null)
		{
			CurrentSelectedCharacter.ArmorColor1 = FactionSelectionGroup.SelectedItem.Faction.Color;
			CurrentSelectedCharacter.ArmorColor2 = FactionSelectionGroup.SelectedItem.Faction.Color2;
			CurrentSelectedCharacter.BannerCodeText = FactionSelectionGroup.SelectedItem.Faction.Banner.BannerCode;
		}
		ArmorsList.Clear();
		ArmorsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.NumAllWeaponSlots].Item));
		ArmorsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.Cape].Item));
		ArmorsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.Body].Item));
		ArmorsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.Gloves].Item));
		ArmorsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.Leg].Item));
		WeaponsList.Clear();
		WeaponsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.WeaponItemBeginSlot].Item));
		WeaponsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.Weapon1].Item));
		WeaponsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.Weapon2].Item));
		WeaponsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.Weapon3].Item));
		WeaponsList.Add(new CharacterEquipmentItemVM(SelectedCharacter.Equipment[EquipmentIndex.ExtraWeaponSlot].Item));
	}

	public void Randomize()
	{
		FactionSelectionGroup.ExecuteRandomize();
		BasicCharacterObject[] array = (from x in Game.Current.ObjectManager.GetObjectTypeList<BasicCharacterObject>()
			where x.IsHero && x.Culture == FactionSelectionGroup.SelectedItem.Faction
			select x).ToArray();
		if (array != null)
		{
			int num = ((array.Length > 1) ? MBRandom.RandomInt(0, array.Length - 1) : 0);
			SelectedCharacter = array[num];
			CharacterName = SelectedCharacter.Name.ToString();
			UpdateCharacterVisual();
		}
		CompositionGroup.ExecuteRandomize();
	}
}
