using System.Collections.Generic;
using I2.Loc;

public class S_Lucy_18 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		new List<Skill>();
		List<Skill> list = new List<Skill>();
		list.AddRange(BattleSystem.instance.AllyTeam.Skills_Deck);
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].Master.IsLucyNoC || list[i].MySkill.Rare)
			{
				list.RemoveAt(i);
				i--;
			}
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del2, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del2(SkillButton Mybutton)
	{
		Skill skill = Mybutton.Myskill.CloneSkill(Perfect: true, null, null, NewCharinfo: true);
		Skill skill2 = Mybutton.Myskill.CloneSkill(Perfect: true, null, null, NewCharinfo: true);
		Mybutton.Myskill.Master.MyTeam.Add(skill, NotDraw: true);
		Mybutton.Myskill.Master.MyTeam.Add(skill2, NotDraw: true);
	}
}
