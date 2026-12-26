using System.Collections.Generic;
using GameDataEditor;

public class S_TW_Blue_4 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (CheckUsedSkills())
		{
			SkillParticleOn();
			if (TargetBuff.Count == 0)
			{
				BuffTag buffTag = new BuffTag();
				buffTag.User = BChar;
				buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_TW_Blue_2_T);
				TargetBuff.Add(buffTag);
			}
		}
		else
		{
			SkillParticleOff();
			if (TargetBuff.Count != 0)
			{
				TargetBuff.Clear();
			}
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (TargetBuff.Count == 0 && CheckUsedSkills())
		{
			BuffTag buffTag = new BuffTag();
			buffTag.User = BChar;
			buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_TW_Blue_2_T);
			TargetBuff.Add(buffTag);
		}
	}

	private bool CheckUsedSkills()
	{
		return BattleSystem.instance.BattleLogs.getSkills((BattleLog log) => log.WhoUse.Info.Ally, (Skill skill) => !skill.FreeUse, BattleSystem.instance.TurnNum).Count >= 2;
	}
}
