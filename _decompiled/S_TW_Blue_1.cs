using System.Collections;
using System.Collections.Generic;
using I2.Loc;

public class S_TW_Blue_1 : Skill_Extended
{
	public override IEnumerator SkillUseSingle_IEnum(Skill SkillD, List<BattleChar> Targets)
	{
		return base.SkillUseSingle_IEnum(SkillD, Targets);
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInput(Delay(SkillD, Targets));
	}

	public void Del(SkillButton btn)
	{
		BattleSystem.instance.ActWindow.Window.GetSkillData(BattleSystem.instance.AllyTeam);
		BattleSystem.DelayInput(Input(btn.Myskill));
	}

	public IEnumerator Delay(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills);
		list.Remove(MySkill);
		if (list.Count != 0)
		{
			List<Skill> list2 = new List<Skill>();
			int num = -1;
			bool flag = false;
			Skill skill = null;
			for (int i = 0; i < list.Count; i++)
			{
				if (num < list[i].AP)
				{
					num = list[i].AP;
					skill = list[i];
				}
			}
			for (int j = 0; j < list.Count; j++)
			{
				if (num == list[j].AP && skill != list[j])
				{
					list2.Add(list[j]);
					flag = true;
				}
			}
			if (flag)
			{
				list2.Add(skill);
				List<Skill> list3 = new List<Skill>();
				for (int k = 0; k < list2.Count; k++)
				{
					list3.Add(list2[k].CloneSkill(Perfect: true, list2[k].Master));
				}
				BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, ScriptLocalization.System_SkillSelect.UseSkillSelect));
			}
			else
			{
				BattleSystem.DelayInput(Input(skill));
			}
		}
		yield return null;
	}

	public IEnumerator Input(Skill Useskill)
	{
		Skill Temp = Useskill.CloneSkill(Perfect: true, Useskill.Master);
		if (!Useskill.isExcept && !Useskill.Disposable)
		{
			BattleSystem.instance.AllyTeam.Skills.Remove(Useskill);
			BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, Useskill);
		}
		else
		{
			Useskill.Delete();
		}
		yield return BattleSystem.instance.ActAfter();
		yield return BattleSystem.instance.SkillRandomUseIenum(Useskill.Master, Temp, Debuff: false, Quick: false, UseButton: false);
		yield return null;
	}
}
