using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Control_12 : Skill_Extended
{
	public BattleChar TargetTemp;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)((float)BChar.GetStat.maxhp * 0.7f)).ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		TargetTemp = Targets[0];
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Control_12_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Control_12_1, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Control_12_0)
		{
			TargetTemp.BuffAdd(GDEItemKeys.Buff_B_Control_12_0_T, BChar).BarrierHP += (int)((float)BChar.GetStat.maxhp * 0.7f);
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Control_12_1)
		{
			TargetTemp.Overload = 0;
			List<Buff> buffs = TargetTemp.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: true);
			if (buffs.Count != 0)
			{
				buffs.Random(BChar.GetRandomClass().Main).SelfDestroy();
			}
		}
	}
}
