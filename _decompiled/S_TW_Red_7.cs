using System.Collections.Generic;
using GameDataEditor;

public class S_TW_Red_7 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		bool flag = false;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_B_TW_Blue_2_T))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			SkillParticleOn();
		}
		else
		{
			SkillParticleOff();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		bool flag = false;
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_B_TW_Blue_2_T))
			{
				flag = true;
				break;
			}
		}
		if (flag)
		{
			BuffTag buffTag = new BuffTag();
			buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_TW_Red_3_T);
			buffTag.User = BChar;
			TargetBuff.Clear();
			TargetBuff.Add(buffTag);
		}
	}
}
