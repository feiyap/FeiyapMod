using System.Collections.Generic;
using GameDataEditor;

public class S_Trisha_5 : Skill_Extended
{
	public bool flag;

	public int Num;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(125f + BChar.GetStat.HIT_CC)).ToString());
	}

	public override void Init()
	{
		base.Init();
		SkillParticleObject = new GDESkillExtendedData(GDEItemKeys.SkillExtended_Public_1_Ex).Particle_Path;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Trisha_P_0))
		{
			if (!flag)
			{
				BuffTag buffTag = new BuffTag();
				buffTag.User = BChar;
				buffTag.BuffData = new GDEBuffData(GDEItemKeys.Buff_B_Trisha_5_S);
				SelfBuff.Clear();
				SelfBuff.Add(buffTag);
				flag = true;
				SkillParticleOn();
			}
		}
		else if (flag)
		{
			SelfBuff.Clear();
			flag = false;
			SkillParticleOff();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Trisha_P_0) && BattleSystem.instance.EnemyList.Count != 0)
		{
			BattleSystem.instance.EnemyList.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 125);
		}
	}
}
