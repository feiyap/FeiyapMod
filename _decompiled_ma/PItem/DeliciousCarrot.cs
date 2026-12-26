using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

namespace PItem;

public class DeliciousCarrot : PassiveItemBase, PassiveItem_EnableItem
{
	public override void Init()
	{
		base.Init();
		NoBattleRelic = true;
	}

	public void EnableItem()
	{
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		foreach (GDESkillData i in PlayData.ALLSKILLLIST)
		{
			if (i.Category.Key == GDEItemKeys.SkillCategory_LucySkill && i.User == "Lucy" && SaveManager.IsUnlock(i) && PlayData.TSavedata.LucySkillList_Legendary.Find((string a) => a == i.Key) == null)
			{
				list2.Add(i);
			}
		}
		for (int num = 0; num < 6; num++)
		{
			GDESkillData gDESkillData = list2.Random(MyItem.itemkey);
			list2.Remove(gDESkillData);
			list.Add(Skill.TempSkill(gDESkillData.Key, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
		}
		SkillButton.SkillClickDel skillClickDel = SkillAdd;
		SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.UI_Field_Object_Oblivi.LucySkillSelect, list, skillClickDel, ManaView: true, HideButtonView: true, IsShowMySkill: true);
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
		ChildClear.Clear(UIManager.inst.CharstatUI.GetComponent<CharStatV4>().LucySkillAlign);
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			GameObject gameObject = Object.Instantiate(UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillBtn);
			gameObject.transform.SetParent(UIManager.inst.CharstatUI.GetComponent<CharStatV4>().LucySkillAlign);
			Misc.UIInit(gameObject);
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.InputData(Skill.TempSkill(lucySkill, PlayData.BattleDummy, PlayData.TempBattleTeam));
		}
	}
}
