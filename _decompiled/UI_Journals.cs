using System.Collections.Generic;
using GameDataEditor;

public class UI_Journals : UI, ITEM_USE
{
	public InventoryManager Inven = new InventoryManager();

	public Dialogue EmptyJ;

	public void ItemUse(ItemObject select)
	{
		Delete();
	}

	public void Instanti()
	{
		if (SaveManager.NowData.unlockList.UnlockRecord.Count == 0)
		{
			EmptyJ.Activate();
		}
		else
		{
			InstantiateInsp();
		}
	}

	private new void Start()
	{
		List<ItemBase> list = new List<ItemBase>();
		new List<string>
		{
			GDEItemKeys.Item_Misc_VoiceRecording_0,
			GDEItemKeys.Item_Misc_Record_1,
			GDEItemKeys.Item_Misc_Record_2,
			GDEItemKeys.Item_Misc_Record_3,
			GDEItemKeys.Item_Misc_Record_4
		};
		for (int i = 0; i < SaveManager.NowData.unlockList.UnlockRecord.Count; i++)
		{
			list.Add(ItemBase.GetItem(SaveManager.NowData.unlockList.UnlockRecord[i]));
		}
		Inven.CreateInven(list);
	}

	private void Update()
	{
	}
}
