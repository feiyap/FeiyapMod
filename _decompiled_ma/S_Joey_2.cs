using System.Collections.Generic;

public class S_Joey_2 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillBasePlus.Target_BaseDMG = 0;
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		base.Special_PointerEnter(Char);
		SkillBasePlusPreview.Target_BaseDMG = 0;
		int num = 0;
		foreach (Buff buff in Char.Buffs)
		{
			num += buff.DotDMGView();
		}
		SkillBasePlusPreview.Target_BaseDMG = num;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		int num = 0;
		foreach (Buff buff in Targets[0].Buffs)
		{
			num += buff.DotDMGView();
		}
		SkillBasePlus.Target_BaseDMG = num;
	}
}
