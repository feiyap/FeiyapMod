using System.Collections.Generic;
using GameDataEditor;

public class S_Phoenix_P_1 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		if (BChar.Info.Passive is P_Phoenix)
		{
			ChoiceSkillList = (BChar.Info.Passive as P_Phoenix).ChoiceListBattle;
		}
		else
		{
			ChoiceSkillList = new List<string>();
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override string DescExtended(string desc)
	{
		string text = "";
		foreach (string choiceSkill in ChoiceSkillList)
		{
			text = text + "\n - " + new GDESkillData(choiceSkill).Name;
		}
		return base.DescExtended(desc).Replace("a&", text);
	}
}
