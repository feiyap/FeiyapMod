using System.Collections.Generic;
using GameDataEditor;

public class Extended_Public_24 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		foreach (Buff buff in Targets[0].Buffs)
		{
			if (buff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
			{
				MySkill.MySkill.Effect_Target.CRI = 100;
			}
		}
	}
}
