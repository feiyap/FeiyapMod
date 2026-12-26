using System.Collections.Generic;

public class SkillEn_MP1Twice : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP <= 2 && !MainSkill.Disposable && !MainSkill.isExcept)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		base.Init();
		APChange = 2;
		Disposable = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Skill skill = MySkill.CloneSkill(Perfect: true, MySkill.Master);
		skill.ExtendedFind("SkillEn_MP1Twice").SelfDestroy();
		BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(MySkill.Master, skill, Debuff: false, Quick: false, UseButton: false));
	}
}
