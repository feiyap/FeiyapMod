using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_TW_Blue_2 : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (BattleSystem.instance.AllyTeam.Skills_Deck.Count != 0)
		{
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(new List<Skill> { BattleSystem.instance.AllyTeam.Skills_Deck[0] }, Del, ScriptLocalization.System_SkillSelect.Next1SKillView));
		}
	}

	private void Del(SkillButton Mybutton)
	{
		if (!Mybutton.Myskill.Master.IsLucy)
		{
			Mybutton.Myskill.Master.BuffAdd(GDEItemKeys.Buff_B_TW_Blue_2_T, BChar);
		}
		else
		{
			BattleSystem.instance.AllyTeam.AP += MySkill.UsedApNum;
		}
	}
}
