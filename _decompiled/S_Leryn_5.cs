using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Leryn_5 : Skill_Extended
{
	private List<BattleChar> temp = new List<BattleChar>();

	private int Percent = 100;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		temp = Targets;
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(new List<Skill>
		{
			Skill.TempSkill(GDEItemKeys.Skill_S_Leryn_5_0, MySkill.Master, MySkill.Master.MyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_Leryn_5_1, MySkill.Master, MySkill.Master.MyTeam),
			Skill.TempSkill(GDEItemKeys.Skill_S_Leryn_5_2, MySkill.Master, MySkill.Master.MyTeam)
		}, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false));
	}

	private void Del(SkillButton Mybutton)
	{
		int num = 0;
		int num2 = 0;
		if (!(Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Leryn_5_0))
		{
			if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Leryn_5_1)
			{
				if (temp[0].HP >= 1)
				{
					num = temp[0].HP - 1;
				}
			}
			else if (temp[0].HP >= 1)
			{
				num = temp[0].HP;
			}
		}
		if (num != 0)
		{
			num = temp[0].Damage(BChar, num, Cri: false, Pain: true);
		}
		num2 = (int)Misc.PerToNum(BChar.GetStat.reg, Percent);
		num2 += num;
		if (!temp[0].BuffFind(GDEItemKeys.Buff_P_Leryn_0))
		{
			temp[0].BuffAdd(GDEItemKeys.Buff_P_Leryn_0, BChar);
		}
		foreach (Buff buff in temp[0].Buffs)
		{
			if (buff.BuffData.OriginalKey == GDEItemKeys.Buff_P_Leryn_0 || buff.BuffData.Key == GDEItemKeys.Buff_P_Leryn_0)
			{
				(buff as LerynMainBuff).Barrier += num2;
			}
		}
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.reg, Percent)).ToString());
	}
}
