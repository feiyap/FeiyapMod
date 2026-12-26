using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class RE_SacrificeSkill : RandomEventBaseScript
{
	public int State;

	public override void UseButton1()
	{
		if (State <= 0)
		{
			List<Skill> list = new List<Skill>();
			foreach (BattleAlly battleally in PlayData.Battleallys)
			{
				foreach (Skill skill in battleally.Skills)
				{
					if (!skill.Enforce && !skill.Enforce_CantUse && !skill.Enforce_Weak && skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_PublicSkill)
					{
						list.Add(skill);
					}
				}
			}
			if (list.Count >= 1)
			{
				SelectSkillList.NewSelectSkillList(back: true, MyUI.MainEventData.OrderStrings[5], list, ButtonDel);
			}
			else
			{
				EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedSkill);
			}
			return;
		}
		List<Skill> list2 = new List<Skill>();
		foreach (BattleAlly battleally2 in PlayData.Battleallys)
		{
			foreach (Skill skill2 in battleally2.Skills)
			{
				if (!skill2.Enforce && !skill2.Enforce_CantUse && !skill2.Enforce_Weak && skill2.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill)
				{
					list2.Add(skill2);
				}
			}
		}
		if (list2.Count >= 1)
		{
			UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>().Init(_Weak: false);
			ChangeDesc(base.Orderstrings[4], buttonoff: true);
			EventDisable();
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedSkill);
		}
	}

	public void ButtonDel(SkillButton Mybutton)
	{
		CharInfoSkillData item = Mybutton.Myskill.Master.Info.SkillDatas.Find((CharInfoSkillData a) => a == Mybutton.Myskill.CharinfoSkilldata);
		Mybutton.Myskill.Master.Info.SkillDatas.Remove(item);
		Mybutton.Myskill.Master.Info.SkillAdd(new GDESkillData(GDEItemKeys.Skill_S_SacrificeSkill));
		if (State == 0)
		{
			State++;
			ChangeDesc(MyUI.MainEventData.OrderStrings[1], buttonoff: false);
			ButtonTextChange(0, MyUI.MainEventData.OrderStrings[2]);
		}
	}
}
