using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_S4_King_P2Start_1 : Skill_Extended
{
	public int Per = 40;

	public int BuffPer = 20;

	private BattleText MyBT;

	public override void Init()
	{
		base.Init();
		if (SaveManager.Difficalty == 2)
		{
			Per = 50;
		}
		IsDamage = true;
	}

	public override void DiscardSingle(bool Click)
	{
		BattleSystem.DelayInputAfter(BattleSystem.instance.SkillRandomUseIenum(BChar, MySkill, Debuff: false, Quick: true, UseButton: false));
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", Per.ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		float num = Misc.PerToNum(Targets[0].GetStat.maxhp, Per);
		if (Targets[0].BuffFind(GDEItemKeys.Buff_B_S4_King_P2Start_1_T))
		{
			num += Misc.PerToNum(Targets[0].GetStat.maxhp, BuffPer * Targets[0].BuffReturn(GDEItemKeys.Buff_B_S4_King_P2Start_1_T).StackNum);
		}
		PlusSkillStat.Penetration = 100f;
		SkillBasePlus.Target_BaseDMG = (int)num;
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		base.Special_PointerEnter(Char);
		Special_PointerExit();
		if (Char.Info.KeyData == GDEItemKeys.Character_Phoenix && Char.HP <= 0)
		{
			MyBT = BattleText.CustomText(Char.GetTopPos(), ScriptLocalization.UI_Skill.PhoenixText_1);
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
}
