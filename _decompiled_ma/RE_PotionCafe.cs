using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;

public class RE_PotionCafe : RandomEventBaseScript
{
	public override void UseButton1()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Potions, out dataKeys);
		List<ItemBase> items = new List<ItemBase>
		{
			ItemBase.GetItem(dataKeys.Random(MainData.Key)),
			ItemBase.GetItem(dataKeys.Random(MainData.Key))
		};
		MasterAudio.PlaySound("GlassBottles");
		InventoryManager.Reward(items);
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		EventDisable();
	}
}
