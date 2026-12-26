using System.Collections.Generic;
using GameDataEditor;

public class S_Queen_4 : TurnEnhancement
{
	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Queen_4_0, BChar, BChar.MyTeam);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		if (!Active)
		{
			return;
		}
		foreach (BattleChar Target in Targets)
		{
			if (Target is BattleEnemy && (Target as BattleEnemy).istaunt)
			{
				foreach (Buff buff in Target.Buffs)
				{
					if (buff.BuffData.TauntStat)
					{
						buff.SelfDestroy();
					}
				}
			}
			else
			{
				Target.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, Target);
			}
		}
	}
}
