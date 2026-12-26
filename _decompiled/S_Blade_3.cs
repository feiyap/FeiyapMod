using System.Collections.Generic;
using GameDataEditor;

public class S_Blade_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0] is BattleEnemy && (Targets[0] as BattleEnemy).istaunt)
		{
			foreach (Buff buff in Targets[0].Buffs)
			{
				if (buff.BuffData.TauntStat)
				{
					buff.SelfDestroy();
				}
			}
		}
		Targets[0].BuffAdd(GDEItemKeys.Buff_B_Blade_2, BChar);
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar != Targets[0])
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, BChar);
			}
		}
	}
}
