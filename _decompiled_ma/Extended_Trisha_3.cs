using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Trisha_3 : Skill_Extended
{
	private BattleChar TargetTemp;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", BattleChar.CalculationResult(BChar.GetStat.atk, 50, 0).ToString());
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		TargetTemp = hit;
		List<Skill> list = new List<Skill>();
		if (hit.IsDead)
		{
			foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
			{
				enemy.BuffAdd(GDEItemKeys.Buff_B_Trisha_3_S, BChar);
			}
			return;
		}
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Trisha_3_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Trisha_3_1, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.FreeUse = true;
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Trisha_3_0)
		{
			TargetTemp.BuffAdd(GDEItemKeys.Buff_B_Trisha_3_0_T, BChar);
		}
		if (!(Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Trisha_3_1))
		{
			return;
		}
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			enemy.BuffAdd(GDEItemKeys.Buff_B_Trisha_3_S, BChar);
		}
	}
}
