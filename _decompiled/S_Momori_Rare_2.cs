using System.Collections.Generic;

public class S_Momori_Rare_2 : Skill_Momori
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<S_Momori_P> momoriPskill = GetMomoriPskill();
		for (int i = 0; i < momoriPskill.Count; i++)
		{
			momoriPskill[i].SaveDMG = 0;
			momoriPskill[i].MySkill.MyButton.Waste();
			if (MySkill.BasicSkill)
			{
				break;
			}
			BattleSystem.instance.AllyTeam.Draw();
		}
	}
}
