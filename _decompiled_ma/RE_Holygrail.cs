using DarkTonic.MasterAudio;
using I2.Loc;

public class RE_Holygrail : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Equip && (MyInven.InventoryItems[0] as Item_Equip).ItemClassNum <= 3 && (MyInven.InventoryItems[0] as Item_Equip).IsCurse)
		{
			(MyInven.InventoryItems[0] as Item_Equip).Curse = new EquipCurse();
			ItemEnchant.RandomCurseEnchant(MyInven.InventoryItems[0] as Item_Equip);
			MasterAudio.PlaySound("MudSquish");
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
	}

	public override void UseButton2()
	{
		base.UseButton2();
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Equip && (MyInven.InventoryItems[0] as Item_Equip).ItemClassNum <= 3 && (MyInven.InventoryItems[0] as Item_Equip).IsCurse)
		{
			MasterAudio.PlaySound("MudSquish");
			InventoryManager.Reward(ItemBase.GetItem(PlayData.GetEquipRandom((MyInven.InventoryItems[0] as Item_Equip).ItemClassNum + 1)));
			MyInven.DelItem(0);
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
	}
}
