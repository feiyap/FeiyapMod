using System.Collections.Generic;

public class S_Lucy_CasinoDLC_10_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (MySkill.ExtendedFind("Ex_Lucy_CasinoDLC_10") != null)
		{
			Ex_Lucy_CasinoDLC_10 ex_Lucy_CasinoDLC_ = MySkill.ExtendedFind<Ex_Lucy_CasinoDLC_10>();
			if (ex_Lucy_CasinoDLC_.num > 0)
			{
				BattleSystem.instance.AllyTeam.Draw();
				ex_Lucy_CasinoDLC_.num--;
			}
			if (ex_Lucy_CasinoDLC_.num > 0)
			{
				Skill skill = Skill.TempSkill("S_Lucy_CasinoDLC_10_0", BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
				skill.AutoDelete = MySkill.AutoDelete;
				(skill.ExtendedAdd_Battle("Ex_Lucy_CasinoDLC_10") as Ex_Lucy_CasinoDLC_10).num = ex_Lucy_CasinoDLC_.num;
				BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
			}
		}
	}
}
