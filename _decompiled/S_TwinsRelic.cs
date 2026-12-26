using System.Collections.Generic;

public class S_TwinsRelic : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Targets[0].Heal(BChar, (int)((float)Targets[0].GetStat.maxhp * 0.5f), Cri: false, Force: true);
		foreach (Buff buff in Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.ALLDEBUFF, IsDisable: true))
		{
			buff.SelfDestroy();
		}
	}
}
