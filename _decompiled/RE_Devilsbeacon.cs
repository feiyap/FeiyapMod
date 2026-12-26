using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_Devilsbeacon : RandomEventBaseScript
{
	public override void UseButton1()
	{
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Equip && (MyInven.InventoryItems[0] as Item_Equip).ItemClassNum >= 2)
		{
			MasterAudio.PlaySound("TW_Red_Fire2");
			(MyInven.InventoryItems[0] as Item_Equip).Curse = EquipCurse.RandomCurse(MyInven.InventoryItems[0] as Item_Equip);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter, 2));
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
		base.UseButton1();
	}

	public override void UseButton2()
	{
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Equip && (MyInven.InventoryItems[0] as Item_Equip).ItemClassNum >= 2)
		{
			MasterAudio.PlaySound("TW_Red_Fire2");
			(MyInven.InventoryItems[0] as Item_Equip).Curse = EquipCurse.RandomCurse(MyInven.InventoryItems[0] as Item_Equip);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[1].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
		base.UseButton2();
	}
}
