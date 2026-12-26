using System.Collections;
using System.Collections.Generic;

public class S_PopcornGirl_Lucy_1 : Skill_Extended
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
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Heal(BattleSystem.instance.AllyTeam.LucyChar, 5f, Cri: false);
			aliveChar.BuffAdd("B_PopcornGirl_Lucy_1", BattleSystem.instance.AllyTeam.LucyChar);
		}
		if (BattleSystem.instance.AllyTeam.Skills_Deck.Count + BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count + BattleSystem.instance.AllyTeam.Skills.Count <= 15)
		{
			MySkill.Except();
		}
	}
}
