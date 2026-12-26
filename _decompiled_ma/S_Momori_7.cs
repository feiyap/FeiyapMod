using System.Collections.Generic;
using GameDataEditor;

public class S_Momori_7 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar is BattleEnemy && (aliveChar as BattleEnemy).istaunt)
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_Momori_7_T, BChar);
				continue;
			}
			Buff buff = aliveChar.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, BChar, hide: false, 0, debuffnonuser: false, 3);
			buff.TimeUseless = false;
			buff.LifeTime = 3;
			buff.StackInfo[0].RemainTime = 3;
		}
	}
}
