using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;

public class RE_KeyGarden : RandomEventBaseScript
{
	public override void UseButton1()
	{
		InventoryManager.Reward(new List<ItemBase> { ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key) });
		ChangeDesc(MainData.OrderStrings[0], buttonoff: true);
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (!item.GetBattleChar.IsDead)
			{
				item.Damage(6);
			}
		}
		MasterAudio.PlaySound("BlackFogWhosh");
		EventDisable();
	}

	public override void UseButton2()
	{
		InventoryManager.Reward(new List<ItemBase>
		{
			ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter, 1),
			ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 200)
		});
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (!item.GetBattleChar.IsDead)
			{
				item.Damage(6);
			}
		}
		MasterAudio.PlaySound("BlackFogWhosh");
		ChangeDesc(MainData.OrderStrings[1], buttonoff: true);
		EventDisable();
	}
}
