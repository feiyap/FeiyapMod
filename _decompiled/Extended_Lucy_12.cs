using System.Collections;
using System.Collections.Generic;

public class Extended_Lucy_12 : Skill_Extended
{
	public int Num = 3;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Num = 3;
		base.SkillUseSingle(SkillD, Targets);
		BChar.MyTeam.Draw(drawuse);
		Num--;
	}

	public void drawuse(Skill skill)
	{
		BattleTeam.SkillRandomUse(BChar, skill);
		BattleSystem.DelayInput(DrawUseAction());
	}

	public IEnumerator DrawUseAction()
	{
		if (Num >= 1)
		{
			Num--;
			BChar.MyTeam.Draw(drawuse);
		}
		yield return null;
	}
}
