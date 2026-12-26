using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_MissChain_0 : Skill_Extended
{
	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_MissChain_P, BChar);
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData == GDEItemKeys.Character_MissChain)
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_MissChain_P, BChar);
				break;
			}
		}
	}
}
