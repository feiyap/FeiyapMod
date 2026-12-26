using System.Collections.Generic;

public class S_TW_Red_R0_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.instance.AllyTeam.Draw();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar != null && BChar is BattleAlly)
		{
			BattleAlly battleAlly = BChar as BattleAlly;
			if (BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a == MySkill) != null || (battleAlly.MyBasicSkill != null && battleAlly.MyBasicSkill.buttonData != null && battleAlly.MyBasicSkill.buttonData.CharinfoSkilldata == MySkill.CharinfoSkilldata))
			{
				APChange = 0;
			}
			else
			{
				APChange = 8;
			}
		}
	}

	public override void Init()
	{
		base.Init();
		if (BattleSystem.instance != null)
		{
			FixedUpdate();
		}
	}
}
