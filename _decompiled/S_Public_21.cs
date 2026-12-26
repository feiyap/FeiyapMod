using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class S_Public_21 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInputAfter(Del());
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		List<Skill> list = new List<Skill>();
		List<Skill> list2 = new List<Skill>();
		list2.AddRange(MySkill.Master.MyTeam.Skills);
		for (int i = 0; i < list2.Count; i++)
		{
			if (list2[i].CharinfoSkilldata == MySkill.CharinfoSkilldata)
			{
				list2.RemoveAt(i);
				break;
			}
		}
		if (list2.Count >= 1)
		{
			list.Add(list2[0]);
		}
		list2.Clear();
		list2.AddRange(MySkill.Master.MyTeam.Skills);
		for (int j = 0; j < list2.Count; j++)
		{
			if (list2[j].CharinfoSkilldata == MySkill.CharinfoSkilldata)
			{
				list2.RemoveAt(j);
				break;
			}
		}
		if (list2.Count >= 1)
		{
			list2.RemoveAt(0);
			if (list2.Count >= 1)
			{
				list.Add(list2[list2.Count - 1]);
			}
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillButton, ScriptLocalization.System_SkillSelect.WasteSkill, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void SkillButton(SkillButton Mybutton)
	{
		BattleSystem.DelayInput(Waste(Mybutton));
	}

	private IEnumerator Waste(SkillButton Mybutton)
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
}
