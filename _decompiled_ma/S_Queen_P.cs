using System.Collections.Generic;
using GameDataEditor;

public class S_Queen_P : Skill_Extended, IP_ParticleOut_Before
{
	public BattleChar Target;

	public void ParticleOut_Before(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.AP--;
		int num = RandomManager.RandomInt(BChar.GetRandomClass().Main, 1, 3);
		if (Targets[0].Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_0 || Targets[0].Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_1)
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				foreach (CastingSkill item in enemy.SkillQueue)
				{
					item._CastSpeed += num;
				}
			}
			return;
		}
		if (!(Targets[0] is BattleEnemy))
		{
			return;
		}
		foreach (CastingSkill item2 in (Targets[0] as BattleEnemy).SkillQueue)
		{
			item2._CastSpeed += num;
		}
	}
}
