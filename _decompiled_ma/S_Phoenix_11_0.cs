using System.Collections.Generic;

public class S_Phoenix_11_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Buff> buffs = Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true);
		if (buffs.Count != 0)
		{
			buffs.Random(BChar.GetRandomClass().Main).SelfDestroy();
			BChar.MyTeam.AP++;
		}
	}
}
