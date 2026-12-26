using GameDataEditor;
using I2.Loc;

public class RE_MagicShow : RandomEventBaseScript
{
	public override void UseButton1()
	{
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Passive)
		{
			MyInven.DelItem(0);
			EventDisable(base.Orderstrings[0]);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key, 2));
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
		base.UseButton1();
	}

	public override void UseButton2()
	{
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Passive)
		{
			MyInven.DelItem(0);
			EventDisable(base.Orderstrings[0]);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_ArtifactPouch));
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
		base.UseButton2();
	}

	public override void UseButton3()
	{
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Passive)
		{
			MyInven.DelItem(0);
			EventDisable(base.Orderstrings[0]);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity));
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
		base.UseButton3();
	}

	public override void UseButton4()
	{
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Passive)
		{
			MyInven.DelItem(0);
			EventDisable(base.Orderstrings[0]);
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 800));
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.PutConditionalItem);
		}
		base.UseButton4();
	}
}
