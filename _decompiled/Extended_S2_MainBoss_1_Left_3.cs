using System.Collections.Generic;
using GameDataEditor;

public class Extended_S2_MainBoss_1_Left_3 : Skill_Extended
{
	public override List<BattleChar> Special_Target()
	{
		List<BattleChar> list = new List<BattleChar>();
		for (int i = 0; i < 2; i++)
		{
			if (!BattleSystem.instance.AllyTeam.Chars[i].IsDead)
			{
				list.Add(BattleSystem.instance.AllyTeam.Chars[i]);
			}
		}
		return list;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Skill skill = null;
		BattleEnemy battleEnemy = new BattleEnemy();
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.Info.KeyData == GDEItemKeys.Enemy_S2_MainBoss_1_1)
			{
				battleEnemy = enemy;
				skill = Skill.TempSkill(GDEItemKeys.Skill_S_S2_Mainboss_1_Right_3, enemy, enemy.MyTeam);
				break;
			}
		}
		if (skill == null)
		{
			return;
		}
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			if (allExtended.Special_Target() != null)
			{
				battleEnemy.SaveTarget = allExtended.Special_Target();
			}
		}
		battleEnemy.SelectedSkill = skill;
		BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_S2_MainBoss_1_0, BChar);
		battleEnemy.UseSkill();
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		base.AttackEffectSingle(hit, SP, DMG, Heal);
		hit.BuffAdd(GDEItemKeys.Buff_B_S2_Mainboss_1_RightDebuf, BChar);
	}
}
