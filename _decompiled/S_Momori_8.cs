using System.Collections.Generic;
using GameDataEditor;

public class S_Momori_8 : Skill_Extended
{
	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&b", ((int)(BChar.GetStat.atk * 0.5f)).ToString()).Replace("&c", ((int)(BChar.GetStat.atk * 0.4f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Momori_8_0, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Momori_8_1, BChar, BChar.MyTeam));
		foreach (Skill item in list)
		{
			item.DelObj = Targets[0];
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, "", back: false, ManaView: false));
	}

	private void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_8_0)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Momori_8_0, BChar, BChar.MyTeam).CloneSkill();
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill, Mybutton.Myskill.DelObj as BattleChar, UseButton: false, Debuff: false, Quick: true));
		}
		else if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Momori_8_1)
		{
			Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_Momori_8_1, BChar, BChar.MyTeam).CloneSkill();
			BattleSystem.DelayInput(BattleSystem.instance.ForceAction(skill2, Mybutton.Myskill.DelObj as BattleChar, UseButton: false, Debuff: false, Quick: true));
		}
	}
}
