using System.Collections.Generic;
using GameDataEditor;

public class S_Lucy_27 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill2 != MySkill)
			{
				Skill skill = skill2.CloneSkill(Perfect: true, null, null, NewCharinfo: true);
				skill.ExtendedAdd_Battle(GDEItemKeys.SkillExtended_S_Lucy_27_0);
				BChar.MyTeam.Skills_Deck.Add(skill);
			}
		}
		BChar.MyTeam.ShuffleDeck();
	}
}
