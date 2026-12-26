using System.Collections.Generic;

public class S_Phoenix_8_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.MyTeam.Draw(drawuse);
	}

	public void drawuse(Skill skill)
	{
		BattleTeam.SkillRandomUse(BChar, skill);
	}
}
