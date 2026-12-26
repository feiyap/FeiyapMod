using System.Collections.Generic;
using GameDataEditor;

public class S_TW_Blue_5 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		ChoiceSkillList = new List<string>();
		ChoiceSkillList.Add(GDEItemKeys.Skill_S_TW_Blue_5_1);
		ChoiceSkillList.Add(GDEItemKeys.Skill_S_TW_Blue_5_2);
	}
}
