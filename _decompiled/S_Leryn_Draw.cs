using System.Collections.Generic;

public class S_Leryn_Draw : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(2);
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			foreach (Buff buff in BattleSystem.instance.AllyTeam.AliveChars[i].Buffs)
			{
				if (buff.BarrierHP >= 1)
				{
					buff.BarrierHP += 8;
				}
			}
		}
	}
}
