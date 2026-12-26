using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class RE_abandonedwarehouse : RandomEventBaseScript
{
	public bool flag;

	public override void UseButton1()
	{
		List<ItemBase> list = new List<ItemBase>();
		if (!flag)
		{
			MasterAudio.PlaySound("MetalScrap");
			flag = true;
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_0));
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_0));
			InventoryManager.Reward(list);
			ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: false);
			ButtonTextChange(0, MyUI.MainEventData.OrderStrings[1], MyUI.MainEventData.OrderStrings[4]);
			ButtonTextChange(1, MyUI.MainEventData.OrderStrings[3], MyUI.MainEventData.OrderStrings[5]);
		}
		else if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) >= 1)
		{
			MasterAudio.PlaySound("DoorOpenMetal");
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_1));
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_1));
			InventoryManager.Reward(list);
			EventDisable();
			ChangeDesc(MyUI.MainEventData.OrderStrings[2], buttonoff: true);
		}
		base.UseButton1();
	}

	public override void UseButton2()
	{
		if (flag)
		{
			UIManager.inst.StartCoroutine(Co_Delay());
		}
		base.UseButton2();
	}

	private IEnumerator Co_Delay()
	{
		List<ItemBase> TempItem = new List<ItemBase>();
		List<Skill> list = new List<Skill>();
		MasterAudio.PlaySound("DoorOpenMetal");
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyCurse_Heavy, PlayData.BattleLucy, PlayData.TempBattleTeam));
		GameObject g = SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.System_Item.SkillAdd, list, LucySkillGet, ManaView: true, HideButtonView: false).gameObject;
		TempItem.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_1));
		TempItem.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Scrap_1));
		yield return new WaitUntil(() => g == null);
		InventoryManager.Reward(TempItem);
		EventDisable();
		ChangeDesc(MyUI.MainEventData.OrderStrings[2], buttonoff: true);
	}

	public void LucySkillGet(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
	}
}
