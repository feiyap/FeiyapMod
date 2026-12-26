using System.Collections;
using System.Collections.Generic;
using I2.Loc;

public class SkillEn_IlyaPassive : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		APChange = -1;
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP == 1 && !MainSkill.NotCount)
		{
			return true;
		}
		if (MainSkill.AP >= 2)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		List<Skill> list = new List<Skill>();
		List<Skill> list2 = new List<Skill>();
		list2.AddRange(MySkill.Master.MyTeam.Skills);
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[i] == MySkill)
			{
				list2.RemoveAt(i);
				break;
			}
		}
		if (list2.Count >= 1)
		{
			list.Add(list2[list2.Count - 1]);
		}
		list2.Clear();
		list2.AddRange(MySkill.Master.MyTeam.Skills);
		for (int j = 0; j < list2.Count; j++)
		{
			if (list2[j] == MySkill)
			{
				list2.RemoveAt(j);
				break;
			}
		}
		if (list2.Count >= 1)
		{
			list2.RemoveAt(list2.Count - 1);
			if (list2.Count >= 1)
			{
				list.Add(list2[0]);
			}
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillButton, ScriptLocalization.System_SkillSelect.WasteSkill));
	}

	public IEnumerator Waste(SkillButton Mybutton)
	{
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == Mybutton.Myskill)
			{
				yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ActWindow.Window.SkillInstantiate(BattleSystem.instance.AllyTeam, itsdraw: true));
				BattleSystem.instance.AllyTeam.Skills[i].Delete();
				break;
			}
		}
		yield return null;
	}

	public void SkillButton(SkillButton Mybutton)
	{
		BattleSystem.DelayInput(Waste(Mybutton));
	}
}
