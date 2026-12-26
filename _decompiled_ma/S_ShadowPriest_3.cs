using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_ShadowPriest_3 : Skill_Extended
{
	private BattleText MyBT;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", "8");
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		Targets[0].Damage(BChar, 8, Cri: false, Pain: true);
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		base.Special_PointerEnter(Char);
		Special_PointerExit();
		if (Char.Info.KeyData == GDEItemKeys.Character_Phoenix && Char.HP <= 0)
		{
			MyBT = BattleText.CustomText(Char.GetTopPos(), ScriptLocalization.UI_Skill.PhoenixText_3);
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
