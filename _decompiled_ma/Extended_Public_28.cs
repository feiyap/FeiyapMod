using System.Collections.Generic;

public class Extended_Public_28 : Skill_Extended
{
	public override void Init()
	{
		IsDamage = false;
		SkillBasePlus.Target_BaseDMG = 0;
		PlusSkillPerStat.Heal = 0;
	}

	public override void HandInit()
	{
		base.HandInit();
		IsDamage = true;
		SkillBasePlus.Target_BaseDMG = 0;
		PlusSkillPerStat.Heal = 0;
		SkillBasePlusPreview.Target_BaseDMG = (int)((float)MySkill.TargetHeal * 1.3f);
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		IsDamage = false;
		SkillBasePlus.Target_BaseDMG = 0;
		PlusSkillPerStat.Heal = 0;
		if (!Targets[0].Info.Ally)
		{
			IsDamage = true;
			SkillBasePlus.Target_BaseDMG = (int)((float)SkillD.TargetHeal * 1.3f);
			PlusSkillPerStat.Heal = -99999;
		}
	}
}
