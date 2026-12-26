using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class S_Shiranui_Bonus_3 : S_Shiranui_BonusBase
{
	private List<Skill> skills = new List<Skill>();

	public override IEnumerator Del(BattleChar bc, bool NOHP)
	{
		yield return new WaitForFixedUpdate();
		skills.Clear();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills_Deck.Count && i < 3; i++)
		{
			skills.Add(BattleSystem.instance.AllyTeam.Skills_Deck[i]);
		}
		yield return Del1(NOHP);
	}

	private IEnumerator Del1(bool NOHP)
	{
		if (skills.Count > 0)
		{
			if (NOHP)
			{
				yield return BattleSystem.I_OtherSkillSelect(skills, SkillSelect, ScriptLocalization.UI_Skill.S_Shiranui_Bonus_3.Replace("&a", "2"));
			}
			else
			{
				yield return BattleSystem.I_OtherSkillSelect(skills, SkillSelect, ScriptLocalization.UI_Skill.S_Shiranui_Bonus_3.Replace("&a", "1"));
			}
		}
		if (NOHP)
		{
			yield return Del1(NOHP: false);
		}
	}

	public void SkillSelect(SkillButton Mybutton)
	{
		skills.Remove(Mybutton.Myskill);
		BattleSystem.instance.AllyTeam.ForceDraw(Mybutton.Myskill, delegate(Skill s)
		{
			s.ExtendedAdd(new Skill_Extended
			{
				APChange = -2
			});
		});
	}
}
