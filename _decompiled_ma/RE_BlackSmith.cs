using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_BlackSmith : RandomEventBaseScript
{
	public override void UseButton1()
	{
		if (MyInven.InventoryItems[0] == null)
		{
			return;
		}
		if (!(MyInven.InventoryItems[0] is Item_Active) && !(MyInven.InventoryItems[0] is Item_Equip) && !(MyInven.InventoryItems[0] is Item_Passive))
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
			return;
		}
		if (MyInven.InventoryItems[0] is Item_Active && (MyInven.InventoryItems[0] as Item_Active).Data.Special)
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
			return;
		}
		List<ItemBase> list = new List<ItemBase>();
		if (MyInven.InventoryItems[0] is Item_Equip)
		{
			SelectItemUI component = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
			List<string> list2 = new List<string>();
			foreach (ItemBase inventoryItem in MyInven.InventoryItems)
			{
				list2.Add(inventoryItem.itemkey);
			}
			List<ItemBase> equip_NoOverlap = PlayData.GetEquip_NoOverlap(MyInven.InventoryItems[0].ItemClassNum, 3, Duplicatepossible: false, list2);
			list.AddRange(equip_NoOverlap);
			component.Init(list);
		}
		if (MyInven.InventoryItems[0] is Item_Passive)
		{
			SelectItemUI component2 = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
			for (int i = 0; i < 3; i++)
			{
				list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_GetArkPart));
			}
			component2.Init(list);
		}
		MasterAudio.PlaySound("Anvil");
		MyInven.DelItem(0);
		ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
		EventDisable();
	}
}
