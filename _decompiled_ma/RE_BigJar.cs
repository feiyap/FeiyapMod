using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_BigJar : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		if (MyInven.InventoryItems[0] == null)
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
		else if (MyInven.InventoryItems[0] is Item_Potions)
		{
			MyInven.DelItem(MyInven.InventoryItems[0], 1);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
			ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
			EventDisable();
			MasterAudio.PlaySound("Open_GoldBag");
		}
		else if (MyInven.InventoryItems[0].itemkey == GDEItemKeys.Item_Misc_Item_Key)
		{
			MyInven.DelItem(MyInven.InventoryItems[0], 1);
			SelectItemUI component = UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>();
			List<ItemBase> list = new List<ItemBase>();
			list.AddRange(PlayData.GetPassive_NoOverlap(3));
			component.Init(list);
			ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
			EventDisable();
			MasterAudio.PlaySound("Open_GoldBag");
		}
		else if (MyInven.InventoryItems[0] is Item_Passive)
		{
			MyInven.DelItem(0);
			UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
			{
				ItemBase.GetItem(PlayData.GetEquipRandom(3)),
				ItemBase.GetItem(PlayData.GetEquipRandom(3)),
				ItemBase.GetItem(PlayData.GetEquipRandom(3))
			});
			ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
			EventDisable();
			MasterAudio.PlaySound("Open_GoldBag");
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
	}
}
