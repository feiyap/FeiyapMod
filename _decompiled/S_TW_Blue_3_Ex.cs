using System.Collections.Generic;

public class S_TW_Blue_3_Ex : Skill_Extended
{
	public override void Init()
	{
		CanMultyStack = true;
		base.Init();
		APChange = 2;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		SelfDestroy();
		BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(SkillD.Master, SkillD.CloneSkill(Perfect: false, SkillD.Master), Debuff: false, Quick: false, UseButton: false));
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}
}
