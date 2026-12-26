using System.Collections.Generic;
using GameDataEditor;

public class Extended_Azar_8 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw(Drawinput);
		BattleSystem.instance.AllyTeam.Draw(Drawinput);
	}

	public void Drawinput(Skill skill)
	{
		if (BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Azar) != null)
		{
			Azar_Ex_0.Add(skill, BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Azar));
		}
	}
}
