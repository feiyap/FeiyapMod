using System.Collections.Generic;
using GameDataEditor;

public class S_Mement_1 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (hit.IsDead)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Mement_1_0_S, BChar);
			return;
		}
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Mement_1_0, BChar, BChar.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Mement_1_1, BChar, BChar.MyTeam));
		foreach (Skill item in list)
		{
			item.DelObj = hit;
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, "", back: false, ManaView: false));
	}

	private void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Mement_1_0)
		{
			if (Mybutton.Myskill.DelObj != null)
			{
				((BattleChar)Mybutton.Myskill.DelObj).BuffAdd(GDEItemKeys.Buff_B_Priest_3_T_0, BChar);
			}
		}
		else if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Mement_1_1)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Mement_1_0_S, BChar);
		}
	}
}
