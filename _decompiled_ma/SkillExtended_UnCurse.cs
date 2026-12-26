using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_UnCurse : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			foreach (Buff buff in enemy.Buffs)
			{
				if (buff is B_CursedMob)
				{
					(buff as B_CursedMob).Uncurse();
				}
			}
		}
		foreach (BattleEnemy enemy2 in BattleSystem.instance.EnemyList)
		{
			enemy2.BuffRemove(GDEItemKeys.Buff_B_CursedMob_0);
			enemy2.BuffRemove(GDEItemKeys.Buff_B_CursedMob_1);
			enemy2.BuffRemove(GDEItemKeys.Buff_B_CursedMob_2);
			enemy2.BuffRemove(GDEItemKeys.Buff_B_CursedMob_3);
			enemy2.BuffRemove(GDEItemKeys.Buff_B_CursedMob_4);
			enemy2.BuffRemove(GDEItemKeys.Buff_B_CursedMob_5);
		}
		BattleSystem.instance.CurseBattle = false;
		PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Scroll_Scroll_Uncurse, 1);
		AddressableLoadManager.Instantiate(MySkill.MySkill.Particle_Path, AddressableLoadManager.ManageType.None);
		foreach (BattleEnemy enemy3 in BattleSystem.instance.EnemyList)
		{
			if (enemy3.BuffFind(GDEItemKeys.Buff_P_Guard_LifeShare))
			{
				enemy3.BuffReturn(GDEItemKeys.Buff_P_Guard_LifeShare).PlusStat.maxhp = 0;
			}
		}
	}
}
