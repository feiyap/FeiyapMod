using System.Collections;
using System.Collections.Generic;

public class S_Lucy_22 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw();
		BattleSystem.DelayInput(Effect());
	}

	public IEnumerator Effect()
	{
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (!skill.Master.IsLucyNoC && !skill.Enforce)
			{
				Skill_Extended skill_Extended = PlayData.GetBattleEnforce(skill).Random(BChar.GetRandomClass().Main);
				if (skill_Extended != null)
				{
					skill.ExtendedAdd_Battle(skill_Extended);
					skill.MyButton.InputData(skill);
				}
			}
		}
		yield return null;
	}
}
