using System.Collections;
using System.Collections.Generic;
using I2.Loc;

public class S_Lucy_23 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw();
		BattleSystem.DelayInput(Effect());
		base.SkillUseSingle(SkillD, Targets);
	}

	public IEnumerator Effect()
	{
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		list = RandomManager.Shuffle(RandomClass.CreateRandomClass(BChar.GetRandomClass().Main), list);
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillSelect, ScriptLocalization.UI_Skill.Lucy_23));
		yield return null;
	}

	public void SkillSelect(SkillButton Mybutton)
	{
		Mybutton.Myskill.ExtendedAdd_Battle(new S_Lucy_23_0());
		BattleSystem.instance.AllyTeam.Skills_Deck.Remove(Mybutton.Myskill);
		BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, Mybutton.Myskill);
	}
}
