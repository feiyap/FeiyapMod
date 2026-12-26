using System.Collections.Generic;

public class S_Potion_Clone : Extended_PotionIdentify
{
	public override void SkillTargetSingle(List<Skill> Targets)
	{
		BattleSystem.instance.AllyTeam.Add(Targets[0].CloneSkill(Perfect: true, Targets[0].Master, null, NewCharinfo: true), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Targets[0].CloneSkill(Perfect: true, Targets[0].Master, null, NewCharinfo: true), NotDraw: true);
	}

	public override bool SkillTargetSelectExcept(Skill ExceptSkill)
	{
		if (ExceptSkill.Master.IsLucy)
		{
			return true;
		}
		if (ExceptSkill.MySkill.Rare)
		{
			return true;
		}
		return base.SkillTargetSelectExcept(ExceptSkill);
	}
}
