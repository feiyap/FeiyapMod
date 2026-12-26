using System.Collections.Generic;

public class Extended_Prime_S_1 : Skill_Extended
{
	private int getbarrier
	{
		get
		{
			int num = 0;
			foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
			{
				num += aliveChar.BarrierHP;
			}
			return num;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.MyTeam.partybarrier.BarrierHP += getbarrier;
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			foreach (Buff barrier in aliveChar.Barriers)
			{
				barrier.BarrierHP = 0;
			}
		}
		BattleSystem.instance.AllyTeam.Draw();
	}
}
