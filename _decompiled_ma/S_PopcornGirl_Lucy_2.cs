using System.Collections;
using System.Collections.Generic;

public class S_PopcornGirl_Lucy_2 : Skill_Extended
{
	public override IEnumerator DrawAction()
	{
		BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(BattleSystem.instance.AllyTeam.LucyChar, MySkill));
		return base.DrawAction();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw();
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_PopcornGirl_Lucy_2", BattleSystem.instance.AllyTeam.LucyChar);
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_PopcornGirl_Lucy_2", BattleSystem.instance.AllyTeam.LucyChar);
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd("B_PopcornGirl_Lucy_2", BattleSystem.instance.AllyTeam.LucyChar);
		if (BattleSystem.instance.AllyTeam.Skills_Deck.Count + BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count + BattleSystem.instance.AllyTeam.Skills.Count <= 15)
		{
			MySkill.Except();
		}
	}
}
