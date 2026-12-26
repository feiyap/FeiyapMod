using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class RE_GarbageDump : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		UIManager.inst.StartCoroutine(Co_Delay());
	}

	public override void UseButton2()
	{
		base.UseButton2();
		List<ItemBase> list = new List<ItemBase>();
		list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetScroll));
		list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetScroll));
		list.AddRange(InventoryManager.RewardKey(GDEItemKeys.Reward_R_GetScroll));
		InventoryManager.Reward(list);
		EventDisable(base.Orderstrings[0]);
	}

	private IEnumerator Co_Delay()
	{
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyCurse_Banana, PlayData.BattleLucy, PlayData.TempBattleTeam));
		GameObject g = SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.System_Item.SkillAdd, list, LucySkillGet, ManaView: true, HideButtonView: false).gameObject;
		yield return new WaitUntil(() => g == null);
		InventoryManager.Reward(ItemBase.GetItem(PlayData.GetEquipRandom(3)));
		EventDisable(base.Orderstrings[0]);
	}

	public void LucySkillGet(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
	}
}
