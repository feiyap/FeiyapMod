using System.Collections.Generic;
using GameDataEditor;

public class Extended_Priest_8 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 1.1f)).ToString());
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Priest_8_0, BChar, BChar.MyTeam).CloneSkill();
		if (DMG >= 1 && BChar.Info.Equip.Find((ItemBase a) => a.itemkey == GDEItemKeys.Item_Equip_DarkPrestClothes) != null)
		{
			skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_DarkPrestClothes_Ex));
			skill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_onetarget);
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, hit, UseButton: false, Debuff: false, Quick: true));
		}
		else
		{
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, hit, UseButton: false, Debuff: false, Quick: true));
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}
}
