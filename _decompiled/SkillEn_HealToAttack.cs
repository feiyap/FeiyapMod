using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_HealToAttack : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally && MainSkill.IsHeal)
		{
			return true;
		}
		return false;
	}

	public override void Init()
	{
		ChangedTarget = GDEItemKeys.s_targettype_all_onetarget;
		HandInit();
		base.Init();
	}

	public override void HandInit()
	{
		SkillBasePlus.Target_BaseDMG = 0;
		PlusSkillPerStat.Heal = 0;
		IsDamage = true;
		SkillBasePlusPreview.Target_BaseDMG = (int)((float)MySkill.TargetHeal * 1.2f);
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		IsDamage = false;
		SkillBasePlus.Target_BaseDMG = 0;
		PlusSkillPerStat.Heal = 0;
		if (!Targets[0].Info.Ally)
		{
			IsDamage = true;
			SkillBasePlus.Target_BaseDMG = (int)((float)SkillD.TargetHeal * 1.2f);
			PlusSkillPerStat.Heal = -99999;
		}
	}
}
