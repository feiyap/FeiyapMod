using System.Collections;
using System.Collections.Generic;
using I2.Loc;
using UnityEngine;

public class S_Lucy_CasinoDLC_4 : Skill_Extended
{
	private List<Skill> skills = new List<Skill>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2);
		BattleSystem.DelayInputAfter(Effect());
	}

	private IEnumerator Effect()
	{
		yield return new WaitForFixedUpdate();
		skills.Clear();
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		list.Reverse();
		for (int i = 0; i < list.Count && i < 2; i++)
		{
			skills.Add(list[i]);
		}
		if (skills.Count > 0)
		{
			skills.Reverse();
			yield return new WaitForFixedUpdate();
			int num = skills.Count;
			for (int i2 = skills.Count - 1; i2 >= 0; i2--)
			{
				yield return BattleSystem.I_OtherSkillSelect(skills, Del, ScriptLocalization.System_SkillSelect.TW_Blue_R1.Replace("&a", num.ToString()), back: true);
				yield return new WaitForSeconds(0.3f);
				yield return new WaitForFixedUpdate();
				num--;
			}
		}
	}

	public void Del(SkillButton Mybutton)
	{
		skills.Remove(Mybutton.Myskill);
		BattleSystem.instance.AllyTeam.Skills_Deck.Remove(Mybutton.Myskill);
		BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, Mybutton.Myskill);
	}
}
