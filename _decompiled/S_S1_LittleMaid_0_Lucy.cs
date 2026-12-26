using System.Collections.Generic;
using GameDataEditor;

public class S_S1_LittleMaid_0_Lucy : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		if (SaveManager.Difficalty == 0)
		{
			APChange = -1;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		for (int i = 0; i < PlayData.TSavedata.LucySkills.Count; i++)
		{
			if (PlayData.TSavedata.LucySkills[i] == GDEItemKeys.Skill_S_S1_LittleMaid_0_Lucy)
			{
				PlayData.TSavedata.LucySkills.RemoveAt(i);
				break;
			}
		}
	}
}
