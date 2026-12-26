using System.Collections.Generic;

public class Extended_Joey_9 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2);
		Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true).Random(BChar.GetRandomClass().Main)?.SelfDestroy();
	}
}
