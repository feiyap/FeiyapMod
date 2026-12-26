using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_Invertedcross : RandomEventBaseScript
{
	public override void UseButton1()
	{
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Equip)
		{
			if ((MyInven.InventoryItems[0] as Item_Equip).Enchant == null || !(MyInven.InventoryItems[0] as Item_Equip).Enchant.CurseEnchant)
			{
				if (RandomManager.RandomPer(MainData.Key, 100, 40))
				{
					ItemEnchant.RandomEnchantTarget(MyInven.InventoryItems[0] as Item_Equip, GDEItemKeys.EnchantList_En_Broken);
				}
				else
				{
					ItemEnchant.RandomEnchantTarget(MyInven.InventoryItems[0] as Item_Equip, GDEItemKeys.EnchantList_En_uncomfortable);
				}
			}
			ChangeDesc(base.Orderstrings[0], buttonoff: true);
			EventDisable();
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter, 1),
				ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 200)
			});
			MasterAudio.PlaySound("MudSquish");
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
	}
}
