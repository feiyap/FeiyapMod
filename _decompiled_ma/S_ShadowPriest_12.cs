using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_ShadowPriest_12 : Skill_Extended
{
	private BattleText MyBT;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", "12").Replace("&b", ((int)(BChar.GetStat.atk * 1.1f)).ToString());
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		base.Special_PointerEnter(Char);
		Special_PointerExit();
		if (Char.Info.KeyData == GDEItemKeys.Character_Phoenix && Char.HP <= 0)
		{
			MyBT = BattleText.CustomText(Char.GetTopPos(), ScriptLocalization.UI_Skill.PhoenixText_2);
		}
	}

	public override bool Special_TargetSelectClick(BattleChar Char)
	{
		if (Char.Info.KeyData == GDEItemKeys.Character_Phoenix && Char.HP <= 0)
		{
			return false;
		}
		return base.Special_TargetSelectClick(Char);
	}

	public override void Special_PointerExit()
	{
		if (MyBT != null)
		{
			MyBT.End();
			MyBT = null;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].Damage(BChar, 12, Cri: false, Pain: true);
		BattleSystem.DelayInputAfter(AttactAfter(Targets[0]));
		if (SkillD.ExtendedFind(GDEItemKeys.SkillExtended_Ex_ShadowPriest_12) == null)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ShadowPriest_12, BChar, BChar.MyTeam);
			skill.isExcept = true;
			skill.NotCount = true;
			skill.AutoDelete = 1;
			skill.AP = 0;
			skill.ExtendedAdd_Battle(GDEItemKeys.SkillExtended_Ex_ShadowPriest_12);
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		}
	}

	public IEnumerator AttactAfter(BattleChar Target)
	{
		yield return new WaitForFixedUpdate();
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_ShadowPriest_12_0, BChar, BChar.MyTeam);
		if (Target.BuffFind(GDEItemKeys.Buff_B_Neardeath))
		{
			S_ShadowPriest_12_0 s_ShadowPriest_12_ = new S_ShadowPriest_12_0();
			s_ShadowPriest_12_.SkillBasePlus.Target_BaseDMG = (int)(BChar.GetStat.atk * 1.1f);
			skill.ExtendedAdd(s_ShadowPriest_12_);
		}
		BChar.MyTeam.Add(skill, NotDraw: true);
	}
}
