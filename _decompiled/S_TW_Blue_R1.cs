using System.Collections;
using System.Collections.Generic;
using I2.Loc;

public class S_TW_Blue_R1 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		for (int i = 0; i < BattleSystem.instance.AllyList.Count; i++)
		{
			BattleSystem.DelayInputAfter(Effect(BattleSystem.instance.AllyList.Count - i));
		}
	}

	public IEnumerator Effect(int Num)
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills_Deck.Count; i++)
		{
			list.Add(BattleSystem.instance.AllyTeam.Skills_Deck[i]);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.TW_Blue_R1.Replace("&a", Num.ToString()), back: true));
		yield return null;
	}

	public void Del(SkillButton skillButton)
	{
		BattleSystem.instance.AllyTeam.Skills_Deck.Remove(skillButton.Myskill);
		BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, skillButton.Myskill);
	}
}
