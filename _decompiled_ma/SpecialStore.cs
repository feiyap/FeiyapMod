using System.Collections.Generic;
using GameDataEditor;

public class SpecialStore : BaseEventObject
{
	public bool SpecialRuleStore;

	public SpecialStoreSave Save
	{
		get
		{
			return MainSaveData as SpecialStoreSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public List<ItemBase> StoreItems
	{
		get
		{
			return Save.StoreItems;
		}
		set
		{
			Save.StoreItems = value;
		}
	}

	public int IdenfityGold
	{
		get
		{
			return Save.IdenfityGold;
		}
		set
		{
			Save.IdenfityGold = value;
		}
	}

	public void Start()
	{
		Save = new SpecialStoreSave();
		if (SaveManager.Difficalty == 2)
		{
			IdenfityGold = 200;
		}
		else
		{
			IdenfityGold = 150;
		}
		if (PlayData.TSavedata.NowStageMapKey == "MasterMap")
		{
			if (PlayData.TSavedata.Data_SpecialStoreSave != null)
			{
				PlayData.TSavedata.Data_SpecialStoreSave = null;
				Save.Data_StoreItems.Clear();
				StoreItems.Clear();
			}
			if (PlayData.TSavedata.Data_MasterMapStore != null)
			{
				Save = PlayData.TSavedata.Data_MasterMapStore;
				Save.Load();
				PlayData.TSavedata.Data_MasterMapStore = null;
			}
			if (Save.Data_StoreItems.Count > 0)
			{
				StoreItems = Save.StoreItems;
			}
			else
			{
				StoreItems.Clear();
				StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SmallChest, (SaveManager.Difficalty == 2) ? 1 : 2));
				List<string> list = new List<string>();
				foreach (string swimDLCItemKey in CharacterSkinData.SwimDLCItemKeyList)
				{
					list.Add(swimDLCItemKey);
				}
				foreach (string casinoDLCItemKey in CharacterSkinData.CasinoDLCItemKeyList)
				{
					list.Add(casinoDLCItemKey);
				}
				StoreItems.Add(ItemBase.GetItem(PlayData.GetEquipRandom(3, Duplicatepossible: false, list)));
				StoreItems.Add(ItemBase.GetItem(PlayData.GetEquipRandom(3, Duplicatepossible: false, list)));
				StoreItems.Add(PlayData.GetPassiveRandom(Duplicatepossible: false, list, combateffectonly: false, LockDrop: false));
				StoreItems.Add(PlayData.GetPassiveRandom(Duplicatepossible: false, list, combateffectonly: false, LockDrop: false));
				StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_Bread, 2));
				StoreItems.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenBread));
			}
			Save.Save();
			PlayData.TSavedata.Data_MasterMapStore = Save;
		}
		else if (PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage2_Camp && !string.IsNullOrEmpty(PlayData.SpalcialRule) && PlayData.TSavedata.SpRule.OpenSpecialStore)
		{
			if (PlayData.TSavedata.Data_SpecialStoreSave != null)
			{
				Save = PlayData.TSavedata.Data_SpecialStoreSave;
				Save.Load();
				PlayData.TSavedata.Data_SpecialStoreSave = null;
			}
			if (Save.Data_StoreItems.Count > 0)
			{
				StoreItems = Save.StoreItems;
			}
			else if (PlayData.TSavedata.SpRule.StoreItems() != null)
			{
				StoreItems.Clear();
				StoreItems.AddRange(PlayData.TSavedata.SpRule.StoreItems());
			}
			Save.Save();
			PlayData.TSavedata.Data_SpecialStoreSave = Save;
		}
	}

	public void OpenStore()
	{
		BuyWindow component = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_StoreUI, AddressableLoadManager.ManageType.Battle).GetComponent<BuyWindow>();
		component.sMain = this;
		component.Init(StoreItems);
		Save.StoreItems = StoreItems;
	}

	public void StoreItemSave()
	{
		if (Save != null)
		{
			Save.Save();
			if (PlayData.TSavedata.NowStageMapKey == "MasterMap")
			{
				PlayData.TSavedata.Data_MasterMapStore = Save;
			}
			if (PlayData.TSavedata.NowStageMapKey == GDEItemKeys.Stage_Stage2_Camp && !string.IsNullOrEmpty(PlayData.SpalcialRule) && PlayData.TSavedata.SpRule.OpenSpecialStore)
			{
				PlayData.TSavedata.Data_SpecialStoreSave = Save;
			}
		}
	}
}
