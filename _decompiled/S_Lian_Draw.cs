using System.Collections.Generic;

public class S_Lian_Draw : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0] is BattleEnemy && (Targets[0] as BattleEnemy).istaunt)
		{
			foreach (Buff buff in Targets[0].Buffs)
			{
				if (buff.BuffData.TauntStat)
				{
					buff.SelfDestroy();
				}
			}
		}
		BattleSystem.instance.AllyTeam.Draw(2);
	}
}
