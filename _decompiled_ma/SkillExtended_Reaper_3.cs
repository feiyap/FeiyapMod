using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_Reaper_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		switch (RandomManager.RandomInt(BChar.GetRandomClass().Main, 0, 3))
		{
		case 0:
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S3_Pharos_Tanker));
			if (!(BChar is BattleEnemy) || !(BChar as BattleEnemy).istaunt)
			{
				break;
			}
			{
				foreach (Buff buff in BChar.Buffs)
				{
					if (buff.BuffData.TauntStat)
					{
						buff.SelfDestroy();
					}
				}
				break;
			}
		case 1:
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S3_Pharos_HighPriest));
			BChar.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, BChar);
			break;
		case 2:
			BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_S3_Pharos_Assassin));
			BChar.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, BChar);
			break;
		}
	}
}
