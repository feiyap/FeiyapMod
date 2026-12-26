using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_Queen_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_SkillEn_Queen_0, BChar);
		}
		base.SkillUseSingle(SkillD, Targets);
	}
}
