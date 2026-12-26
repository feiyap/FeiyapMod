using System.Collections.Generic;

public class S_TW_Red_5 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		PlusSkillStat.cri = 0f;
		OnePassive = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		List<Skill> list2 = new List<Skill>();
		list2.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		list2.Reverse();
		for (int i = 0; i < list2.Count && i < 3; i++)
		{
			list.Add(list2[i]);
		}
		if (list.Count > 0)
		{
			list.Reverse();
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, MySkill.MySkill.Description, back: true));
		}
	}

	private void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Skills_Deck.Remove(Mybutton.Myskill);
		BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, Mybutton.Myskill);
		S_TW_Red_5_Ex s_TW_Red_5_Ex = new S_TW_Red_5_Ex();
		s_TW_Red_5_Ex.APChange = 2;
		Mybutton.Myskill.ExtendedAdd_Battle(s_TW_Red_5_Ex);
	}
}
