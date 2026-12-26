using System.Collections.Generic;

public class S_Ilya_Draw : SkillExtedned_IlyaP
{
	public override void IlyaWaste()
	{
		base.IlyaWaste();
		BattleSystem.instance.AllyTeam.Draw(2);
		BattleSystem.instance.AllyTeam.AP++;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw(2);
		base.SkillUseSingle(SkillD, Targets);
	}
}
