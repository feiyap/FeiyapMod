using System.Collections.Generic;
using GameDataEditor;

public class S_TW_Blue_5_1 : Skill_Extended
{
	public override void SkillTargetSingle(List<Skill> Targets)
	{
		base.SkillTargetSingle(Targets);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_TW_Blue_5_0, BChar, BChar.MyTeam);
		if (Targets[0].AP >= 2)
		{
			BuffTag buffTag = new BuffTag();
			buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_TW_Blue_2_T);
			buffTag.User = BChar;
			skill.ExtendedFind("S_TW_Blue_5_0").TargetBuff.Add(buffTag);
		}
		(skill.ExtendedFind("S_TW_Blue_5_0") as S_TW_Blue_5_0).SelectedTarget = Targets[0].Master;
		BattleSystem.instance.AllyTeam.Skills.Remove(Targets[0]);
		BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, Targets[0]);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
	}
}
