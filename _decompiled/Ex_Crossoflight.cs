using System.Collections.Generic;

public class Ex_Crossoflight : BuffSkillExHand
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!SkillD.Master.Info.Ally || SkillD.Master.Info.Ally == Targets[0].Info.Ally || SkillD.FreeUse || SkillD.PlusHit || SkillD.ForceAction || SkillD.BasicSkill)
		{
			return;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar != Targets[0])
			{
				Targets.Add(aliveChar);
			}
		}
		MainBuff.SelfDestroy();
	}
}
