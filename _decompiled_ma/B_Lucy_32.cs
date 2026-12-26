using System.Collections.Generic;

public class B_Lucy_32 : Buff, IP_BeforeHit
{
	private bool flag;

	public void BeforeHit(SkillParticle SP, int DMG, bool Cri)
	{
		if (!flag && DMG >= 1)
		{
			List<Skill> handSkills = BattleSystem.instance.BattleLogs.getHandSkills((BattleLog log) => log.WhoUse.Info.Ally && !log.WhoUse.IsDead && !log.WhoUse.Dummy && log.isUsedinHand, (Skill skill2) => !skill2.FreeUse, BattleSystem.instance.TurnNum);
			if (handSkills.Count != 0 && handSkills.Contains(SP.SkillData))
			{
				flag = true;
				SelfDestroy();
				Skill skill = SP.SkillData.CloneSkill(Perfect: true, null, null, NewCharinfo: true);
				skill.ExtendedAdd(new Skill_Extended
				{
					APChange = -1
				});
				skill.isExcept = true;
				BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
			}
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}
}
