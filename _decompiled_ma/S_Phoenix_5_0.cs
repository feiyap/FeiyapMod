using System.Collections.Generic;
using GameDataEditor;

public class S_Phoenix_5_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		int num = 3;
		if (BattleSystem.instance.AllyTeam.Skills_Deck.Count <= 3)
		{
			num = BattleSystem.instance.AllyTeam.Skills_Deck.Count;
		}
		for (int i = 0; i < num; i++)
		{
			if (i == 0)
			{
				list.Add(BattleSystem.instance.AllyTeam.Skills_Deck[0]);
				continue;
			}
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Phoenix_5_1, BattleSystem.instance.AllyTeam.Skills_Deck[i].Master, BattleSystem.instance.AllyTeam).CloneSkill();
			skill.MySkill.UseAp = BattleSystem.instance.AllyTeam.Skills_Deck[i].MySkill.UseAp;
			skill.AP = BattleSystem.instance.AllyTeam.Skills_Deck[i].MySkill.UseAp;
			if (BattleSystem.instance.AllyTeam.Skills_Deck[i].Master.IsLucy)
			{
				skill.MySkill.Category = new GDESkillCategoryData(GDEItemKeys.SkillCategory_LucySkill);
			}
			list.Add(skill);
		}
		if (BChar.Info.Passive is P_Phoenix)
		{
			(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Remove(GDEItemKeys.Skill_S_Phoenix_5_0);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, null, "", back: true));
	}
}
