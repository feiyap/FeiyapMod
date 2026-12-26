using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_Azar_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleChar battleChar = null;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData == GDEItemKeys.Character_Azar)
			{
				battleChar = aliveChar;
			}
		}
		if (battleChar != null)
		{
			Azar_Ex_0.SwordAdd(battleChar, SkillD.UsedApNum);
		}
	}
}
