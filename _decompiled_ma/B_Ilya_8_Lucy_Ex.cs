using System.Collections.Generic;

public class B_Ilya_8_Lucy_Ex : BuffSkillExHand
{
	public override void Init()
	{
		base.Init();
		if (MySkill.IsDamage)
		{
			IgnoreTaunt = true;
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		if (MySkill.IsDamage)
		{
			MainBuff.SelfDestroy();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (MySkill.IsDamage)
		{
			MainBuff.SelfDestroy();
		}
	}
}
