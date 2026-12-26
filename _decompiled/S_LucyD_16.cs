using System.Collections.Generic;
using I2.Loc;

public class S_LucyD_16 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills_Deck.Count && i < 3; i++)
		{
			list.Add(BattleSystem.instance.AllyTeam.Skills_Deck[i]);
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del(SkillButton Myskill)
	{
		BattleSystem.instance.AllyTeam.Draw(Myskill.Myskill, Drawinput);
	}

	public void Drawinput(Skill skill)
	{
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.APChange = -2;
		skill.ExtendedAdd(skill_Extended);
	}
}
