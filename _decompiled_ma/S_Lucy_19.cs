using System.Collections;
using System.Collections.Generic;

public class S_Lucy_19 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		for (int i = 0; i < 6; i++)
		{
			BattleSystem.DelayInputAfter(DDrawAction());
		}
	}

	public IEnumerator DDrawAction()
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count < 6)
		{
			yield return BattleSystem.instance.AllyTeam._Draw();
		}
		yield return null;
	}
}
