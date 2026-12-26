using System.Collections.Generic;
using GameDataEditor;

public class S_Control_11 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw();
		base.SkillUseSingle(SkillD, Targets);
		Targets[0].BuffAdd(GDEItemKeys.Buff_B_Control_P, BChar);
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_Control_11_T, BChar);
		}
	}
}
