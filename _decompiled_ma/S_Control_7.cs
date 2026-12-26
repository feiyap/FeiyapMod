using System.Collections.Generic;
using GameDataEditor;

public class S_Control_7 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 999);
		}
	}
}
