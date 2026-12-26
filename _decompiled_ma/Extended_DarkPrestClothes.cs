using System.Collections.Generic;
using GameDataEditor;

public class Extended_DarkPrestClothes : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		NoClone = true;
		if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_onetarget);
		}
		if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_other)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_onetarget);
		}
		HandInit();
	}

	public override void HandInit()
	{
		base.HandInit();
		SkillBasePlus.Target_BaseDMG = 0;
		PlusSkillPerStat.Heal = 0;
		IsDamage = true;
		SkillBasePlusPreview.Target_BaseDMG = (int)((float)MySkill.TargetHeal * 1.3f);
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		IsDamage = false;
		SkillBasePlus.Target_BaseDMG = 0;
		PlusSkillPerFinal.Heal = 0;
		if (!Targets[0].Info.Ally)
		{
			IsDamage = true;
			SkillBasePlus.Target_BaseDMG = (int)((float)SkillD.TargetHeal * 1.3f);
			PlusSkillPerFinal.Heal = -100;
		}
	}
}
