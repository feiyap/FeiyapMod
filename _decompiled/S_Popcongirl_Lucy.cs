using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class S_Popcongirl_Lucy : Skill_Extended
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
			aliveChar.Heal(BChar, 5f, Cri: false);
		}
		if (BattleSystem.instance.AllyTeam.Skills_Deck.Count + BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count >= 20)
		{
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(Skill.TempSkill(GDEItemKeys.Skill_S_Popcongirl_Lucy_0, BChar.MyTeam.DummyCharAlly, BChar.MyTeam), BChar, UseButton: false, Debuff: false, Quick: true));
		}
	}
}
