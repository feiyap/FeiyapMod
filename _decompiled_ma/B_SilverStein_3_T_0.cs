using System.Collections.Generic;

public class B_SilverStein_3_T_0 : Buff, IP_Hit
{
	private bool flag;

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (!flag && Dmg >= 1)
		{
			List<Skill> handSkills = BattleSystem.instance.BattleLogs.getHandSkills((BattleLog log) => log.WhoUse.Info.Ally && !log.WhoUse.IsDead && !log.WhoUse.Dummy && log.isUsedinHand, (Skill skill) => !skill.FreeUse, BattleSystem.instance.TurnNum);
			if (handSkills.Count != 0 && handSkills.Contains(SP.SkillData))
			{
				flag = true;
				SelfDestroy();
			}
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
