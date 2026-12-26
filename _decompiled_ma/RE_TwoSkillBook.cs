using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class RE_TwoSkillBook : RandomEventBaseScript
{
	public override void UseButton1()
	{
		if (PlayData.Gold < 400)
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
			return;
		}
		InventoryManager.Reward(new List<ItemBase> { ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookCharacter, 2) });
		PlayData.Gold -= 400;
		ChangeDesc("끝", buttonoff: true);
		EventDisable();
	}
}
