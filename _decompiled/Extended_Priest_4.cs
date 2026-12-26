using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_Priest_4 : PriestPBase
{
	private BattleChar TargetTemp;

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		TargetTemp = hit;
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Priest_4_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Priest_4_1, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.TargetEffectSelect, back: false, ManaView: false));
	}

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 0.2f)).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (PassiveDraw)
		{
			SkillBasePlus.Target_BaseHeal = (int)(BChar.GetStat.reg * 0.2f);
		}
		else
		{
			SkillBasePlus.Target_BaseHeal = 0;
		}
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.FreeUse = true;
		Mybutton.CharData.UseSkill(Mybutton.Myskill, TargetTemp);
	}
}
