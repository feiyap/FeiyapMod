using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_AddDefDebuff : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		BuffTag buffTag = new BuffTag();
		buffTag.User = BChar;
		buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_EnAddDebuff);
		TargetBuff.Clear();
		TargetBuff.Add(buffTag);
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy || MainSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy || MainSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingleAfter(SkillD, Targets);
		if (Targets.Count == 1)
		{
			Targets[0].BuffAdd(GDEItemKeys.Buff_B_EnAddDebuff, BChar);
		}
	}
}
