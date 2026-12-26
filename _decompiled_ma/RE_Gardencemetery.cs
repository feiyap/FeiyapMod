using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class RE_Gardencemetery : RandomEventBaseScript
{
	public override void UseButton1()
	{
		base.UseButton1();
		List<ItemBase> list = new List<ItemBase>();
		MasterAudio.PlaySound("DigPickup");
		if (RandomManager.RandomPer(MainData.Key, 100, 80))
		{
			list.Add(ItemBase.GetItem(PlayData.GetEquipRandom(1)));
		}
		else
		{
			list.Add(ItemBase.GetItem(PlayData.GetEquipRandom(2)));
		}
		(list[0] as Item_Equip).Curse = EquipCurse.RandomCurse(list[0] as Item_Equip);
		InventoryManager.Reward(list);
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		EventDisable();
	}

	public override void UseButton2()
	{
		base.UseButton2();
		UIManager.inst.StartCoroutine(Co_Delay());
	}

	private IEnumerator Co_Delay()
	{
		MasterAudio.PlaySound("DigPickup");
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyCurse_Late, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
		SkillButton.SkillClickDel skillClickDel = LucySkillAdd;
		GameObject s = SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.UI_Field_Object_Oblivi.LucySkillSelect, list, skillClickDel, ManaView: true, HideButtonView: true, IsShowMySkill: true).gameObject;
		yield return new WaitUntil(() => s == null);
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 1200));
		ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: true);
		EventDisable();
	}

	private void LucySkillAdd(SkillButton skill)
	{
		PlayData.TSavedata.LucySkills.Add(skill.Myskill.MySkill.KeyID);
	}
}
