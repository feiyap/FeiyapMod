using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class Ex_WaterMelon_SwimDLC : BuffSkillExHand
{
	public override string DescExtended(string desc)
	{
		B_WaterMelon_SwimDLC b_WaterMelon_SwimDLC = MainBuff as B_WaterMelon_SwimDLC;
		return base.DescExtended(desc).Replace("&a", b_WaterMelon_SwimDLC.Count.ToString());
	}

	public override void Init()
	{
		base.Init();
		SkillBasePlus.Target_BaseDMG = 0;
		if (MainBuff is B_WaterMelon_SwimDLC b_WaterMelon_SwimDLC)
		{
			SkillBasePlus.Target_BaseDMG = b_WaterMelon_SwimDLC.Count;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		Skill skill = new Skill();
		skill.PlusHit = true;
		skill.Init(new GDESkillData(GDEItemKeys.Skill_S_WaterMelon_SwimDLC), BChar, BChar.MyTeam);
		Skill_Extended skill_Extended = new Skill_Extended();
		skill_Extended.IsDamage = true;
		B_WaterMelon_SwimDLC b_WaterMelon_SwimDLC = MainBuff as B_WaterMelon_SwimDLC;
		skill_Extended.SkillBasePlus.Target_BaseDMG = b_WaterMelon_SwimDLC.Count;
		skill.ExtendedAdd(skill_Extended);
		BChar.ParticleOut(skill, Targets.Random(BChar.GetRandomClass().Target));
		BattleSystem.DelayInputAfter(Del());
	}

	public IEnumerator Del()
	{
		MainBuff.SelfStackDestroy();
		yield break;
	}
}
