using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Lucy_4 : Skill_Extended
{
	public List<Skill> Buttons;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			list.Add(item2);
		}
		Buttons = new List<Skill>();
		for (int i = 0; i < 3; i++)
		{
			Skill item = list.Random(BChar.GetRandomClass().Main);
			list.Remove(item);
			Buttons.Add(item);
		}
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(Buttons, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.ForceDraw(Mybutton.Myskill);
		Mybutton.Myskill.ExtendedAdd(new Extended_Lucy_3_1());
		foreach (Skill button in Buttons)
		{
			if (button != Mybutton.Myskill)
			{
				BattleSystem.instance.AllyTeam.Skills_Deck.Remove(button);
			}
		}
	}
}
