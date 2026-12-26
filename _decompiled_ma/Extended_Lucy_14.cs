using System.Collections;
using System.Collections.Generic;

public class Extended_Lucy_14 : Skill_Extended
{
	public override IEnumerator DrawAction()
	{
		BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(BattleSystem.instance.AllyTeam.LucyChar, MySkill));
		return base.DrawAction();
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			ally.MyBasicSkill.buttonData.ExtendedAdd(new Extended_Lucy_14_0());
		}
		BattleSystem.instance.AllyTeam.Draw();
	}
}
