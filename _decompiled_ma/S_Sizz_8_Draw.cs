using System.Collections.Generic;

public class S_Sizz_8_Draw : SizzSkill
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2);
		if (base.ReturnBuff != null && base.ReturnBuff.Stack >= 2)
		{
			BattleSystem.instance.AllyTeam.AP++;
		}
	}
}
