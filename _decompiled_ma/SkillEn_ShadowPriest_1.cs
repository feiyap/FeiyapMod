using System.Collections.Generic;

public class SkillEn_ShadowPriest_1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 1)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			int num = 0;
			foreach (Buff buff in aliveChar.Buffs)
			{
				num += buff.DotDMGView();
			}
			aliveChar.Damage(BattleSystem.instance.DummyChar, num, Cri: false, Pain: true);
		}
	}
}
