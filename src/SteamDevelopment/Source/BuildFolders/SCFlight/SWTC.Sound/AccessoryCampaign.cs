using System;
using System.Collections.Generic;
using System.Linq;
using TaleWorlds.CampaignSystem;
using TaleWorlds.Core;

namespace SWTC.Sound;

internal sealed class AccessoryCampaign : CampaignBehaviorBase
{
	internal readonly Dictionary<Hero, EquipmentElement> slots = new Dictionary<Hero, EquipmentElement>();

	private bool aviationMigrated;

	public override void RegisterEvents()
	{
		CampaignEvents.OnSessionLaunchedEvent.AddNonSerializedListener(this, SeedExistingFlyers);
	}

	private void SeedExistingFlyers(CampaignGameStarter starter)
	{
		if (aviationMigrated)
		{
			return;
		}
		try
		{
			foreach (Hero item2 in Hero.AllAliveHeroes.ToList())
			{
				if (item2 == Hero.MainHero || !item2.IsWanderer || item2.IsDead || item2.HeroDeveloper == null)
				{
					continue;
				}
				Equipment battleEquipment = item2.BattleEquipment;
				bool flag = Packs.IsPack(Packs.Read(item2));
				for (int i = 5; i <= 9; i++)
				{
					if (flag)
					{
						break;
					}
					ItemObject item = battleEquipment[(EquipmentIndex)i].Item;
					if (item != null)
					{
						flag = Packs.IsPack(battleEquipment[(EquipmentIndex)i]) || item.StringId == "sc_b1_air_backpack" || (item.StringId.StartsWith("sw_mcl_") && item.StringId.EndsWith("_jetpack"));
					}
				}
				if (flag)
				{
					int num;
					if (item2.Level <= 11)
					{
						num = 40;
					}
					else if (item2.Level <= 16)
					{
						num = 65;
					}
					else if (item2.Level <= 21)
					{
						num = 100;
					}
					else
					{
						num = ((item2.Level <= 26) ? 140 : 180);
					}
					if (item2.GetSkillValue(DefaultSkills.Crafting) < num)
					{
						item2.SetSkillValue(DefaultSkills.Crafting, num);
						item2.HeroDeveloper.InitializeSkillXp(DefaultSkills.Crafting);
					}
				}
			}
			aviationMigrated = true;
		}
		catch (Exception e)
		{
			Packs.Error(e);
		}
	}

	public override void SyncData(IDataStore store)
	{
		store.SyncData("sc_pack_aviation_seed_v1", ref aviationMigrated);
		int data = slots.Count;
		store.SyncData("sc_pack_count_v1", ref data);
		if (store.IsLoading)
		{
			slots.Clear();
		}
		KeyValuePair<Hero, EquipmentElement>[] array = slots.ToArray();
		for (int i = 0; i < data; i++)
		{
			Hero data2 = (store.IsLoading ? null : array[i].Key);
			EquipmentElement data3 = (store.IsLoading ? default(EquipmentElement) : array[i].Value);
			store.SyncData("sc_pack_owner_" + i, ref data2);
			store.SyncData("sc_pack_item_" + i, ref data3);
			if (store.IsLoading && data2 != null && Packs.IsPack(data3))
			{
				slots[data2] = data3;
			}
		}
	}
}
