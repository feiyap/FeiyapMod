using System.Collections.Generic;
using GameDataEditor;

public class S_Megaphone : Skill_Extended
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
			return;
		}
		Targets[0].BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, Targets[0]);
	}
}
