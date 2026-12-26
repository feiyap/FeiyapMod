using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_Silver_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.IsDamage && (MainSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_onetarget || MainSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy || MainSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy))
		{
			return true;
		}
		return false;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (Targets[0].BuffFind(GDEItemKeys.Buff_B_SilverStein_P_1))
		{
			BattleSystem.instance.AllyTeam.AP++;
		}
	}
}
