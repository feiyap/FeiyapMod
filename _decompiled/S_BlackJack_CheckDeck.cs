using System.Collections.Generic;

public class S_BlackJack_CheckDeck : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		list = RandomManager.Shuffle(RandomClass.CreateRandomClass(BChar.GetRandomClass().Main), list);
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillSelect, SkillD.MySkill.Description, back: true));
	}

	public void SkillSelect(SkillButton Mybutton)
	{
	}
}
