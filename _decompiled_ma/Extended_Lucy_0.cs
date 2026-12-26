using System.Collections.Generic;

public class Extended_Lucy_0 : Skill_Extended
{
	public override void SkillTargetSingle(List<Skill> Targets)
	{
		Extended_Lucy_0_1 extended = new Extended_Lucy_0_1();
		Targets[0].ExtendedAdd_Battle(extended);
		Extended_Lucy_0_2 extended2 = new Extended_Lucy_0_2();
		Targets[0].ExtendedAdd(extended2);
	}
}
