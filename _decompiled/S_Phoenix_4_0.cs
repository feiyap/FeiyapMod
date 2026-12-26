using System.Collections.Generic;
using GameDataEditor;

public class S_Phoenix_4_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (BChar.Info.Passive is P_Phoenix)
		{
			(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Add(GDEItemKeys.Skill_S_Phoenix_4);
		}
	}
}
