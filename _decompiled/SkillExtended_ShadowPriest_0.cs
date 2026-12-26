using System.Collections.Generic;
using GameDataEditor;

public class SkillExtended_ShadowPriest_0 : SkillExtended_ShadowPriest, IP_ChangeDamageState
{
	public override void Special_PointerEnter(BattleChar Char)
	{
		base.Special_PointerEnter(Char);
		SkillBasePlus.Target_BaseDMG = 0;
		if (!Char.Info.Ally && Char.HP <= Char.GetStat.maxhp / 2)
		{
			SkillBasePlusPreview.Target_BaseDMG = (int)Misc.PerToNum(BChar.GetStat.atk, 50f);
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.atk, 50f)).ToString());
	}

	public override void Init()
	{
		SkillBasePlus.Target_BaseHeal = 0;
		SkillBasePlus.Target_BaseDMG = 0;
		base.Init();
	}

	public override void HandInit()
	{
		SkillBasePlus.Target_BaseHeal = 0;
		SkillBasePlus.Target_BaseDMG = 0;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		SkillBasePlus.Target_BaseHeal = 0;
		SkillBasePlus.Target_BaseDMG = 0;
		IsDamage = false;
		IsHeal = false;
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0].HP <= Targets[0].GetStat.maxhp / 2)
		{
			SkillBasePlus.Target_BaseDMG = (int)Misc.PerToNum(BChar.GetStat.atk, 50f);
		}
	}

	private void ObtainCopy()
	{
		if (MySkill.ExtendedFind(GDEItemKeys.SkillExtended_Ex_ShadowPriest_0) == null)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ShadowPriest_0, BChar, BChar.MyTeam);
			skill.isExcept = true;
			skill.AutoDelete = 1;
			skill.AP = 0;
			skill.NotCount = true;
			skill.ExtendedAdd_Battle(GDEItemKeys.SkillExtended_Ex_ShadowPriest_0);
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}

	public override void SkillKill(SkillParticle SP)
	{
		base.SkillKill(SP);
		ObtainCopy();
	}

	public void ChangeDamageState(SkillParticle SP, BattleChar Target, int DMG, bool Cri, ref bool ToHeal, ref bool ToPain)
	{
		if (Target.Info.Ally && SP.SkillData == MySkill)
		{
			ToHeal = true;
		}
	}
}
