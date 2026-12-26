using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;

public class RE_LucyCurseRemover : RandomEventBaseScript
{
	public bool flag;

	public override void UseButton1()
	{
		new List<Skill>();
		for (int i = 0; i < PlayData.TSavedata.LucySkills.Count; i++)
		{
			if (new GDESkillData(PlayData.TSavedata.LucySkills[i]).User == "LucyCurse")
			{
				PlayData.TSavedata.LucySkills.RemoveAt(i);
				i--;
				flag = true;
			}
		}
		foreach (Character item in PlayData.TSavedata.Party)
		{
			foreach (ItemBase item2 in item.Equip)
			{
				if (item2 != null && (item2 as Item_Equip).IsCurse)
				{
					(item2 as Item_Equip).Curse = new EquipCurse();
				}
			}
		}
		foreach (ItemBase inventoryItem in PartyInventory.InvenM.InventoryItems)
		{
			if (inventoryItem != null && inventoryItem is Item_Equip && (inventoryItem as Item_Equip).IsCurse)
			{
				(inventoryItem as Item_Equip).Curse = new EquipCurse();
			}
		}
		MasterAudio.PlaySound("WaterSpell");
		if (flag)
		{
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 200));
		}
		EventDisable(base.Orderstrings[0]);
	}
}
