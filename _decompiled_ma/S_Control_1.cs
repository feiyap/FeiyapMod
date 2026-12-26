using System.Collections.Generic;
using GameDataEditor;

public class S_Control_1 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(100f + BChar.GetStat.HIT_CC)).ToString());
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		base.AttackEffectSingle(hit, SP, DMG, Heal);
		if (!hit.Info.Ally)
		{
			if (BattleSystem.instance.EnemyList.Count == 1)
			{
				hit.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, (int)(100f + BChar.GetStat.HIT_CC));
				return;
			}
			int Mynum = 0;
			List<BattleEnemy> list = (hit as BattleEnemy).EnemyPosNum(out Mynum);
			if (Mynum != 0)
			{
				list[Mynum - 1].BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, (int)(100f + BChar.GetStat.HIT_CC));
			}
			if (list.Count > Mynum)
			{
				list[Mynum + 1].BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, (int)(100f + BChar.GetStat.HIT_CC));
			}
			return;
		}
		if (BattleSystem.instance.AllyList.Count == 1)
		{
			hit.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, (int)(100f + BChar.GetStat.HIT_CC));
			return;
		}
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars[i] == hit)
			{
				num = i;
			}
		}
		List<BattleChar> aliveChars = BattleSystem.instance.AllyTeam.AliveChars;
		if (num != 0)
		{
			aliveChars[num - 1].BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, (int)(100f + BChar.GetStat.HIT_CC));
		}
		if (aliveChars.Count > num)
		{
			aliveChars[num + 1].BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, (int)(100f + BChar.GetStat.HIT_CC));
		}
	}
}
