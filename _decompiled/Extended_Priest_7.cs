using System.Collections.Generic;
using I2.Loc;

public class Extended_Priest_7 : Skill_Extended
{
	private List<Skill> Listskill = new List<Skill>();

	private List<Skill> Skills = new List<Skill>();

	private List<Skill> DrawSkills = new List<Skill>();

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Listskill.Clear();
		Skills.Clear();
		Listskill.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		int num = 4;
		if (Listskill.Count <= num)
		{
			num = Listskill.Count;
		}
		for (int i = 0; i < num; i++)
		{
			Skill item = Listskill.Random(BChar.GetRandomClass().Main);
			Skills.Add(item);
			Listskill.Remove(item);
		}
		DrawSkills = new List<Skill>();
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(Skills, Del1, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del1(SkillButton Mybutton)
	{
		DrawSkills.Add(Mybutton.Myskill);
		Skills.Remove(Mybutton.Myskill);
		if (Skills.Count > 0)
		{
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(Skills, Del2, ScriptLocalization.System_SkillSelect.DrawSkill));
			return;
		}
		foreach (Skill drawSkill in DrawSkills)
		{
			P_Priest.Del(drawSkill.MyButton);
		}
	}

	public void Del2(SkillButton Mybutton)
	{
		DrawSkills.Add(Mybutton.Myskill);
		Skills.Remove(Mybutton.Myskill);
		foreach (Skill drawSkill in DrawSkills)
		{
			P_Priest.Del(drawSkill.MyButton);
		}
	}

	public void DrawInput(Skill skill)
	{
		foreach (Skill_Extended allExtended in skill.AllExtendeds)
		{
			if (allExtended is PriestPBase)
			{
				(allExtended as PriestPBase).PassiveDraw = true;
			}
		}
	}
}
