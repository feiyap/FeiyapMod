using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_DebugSkill : Skill_Extended
{
	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingleAfter(SkillD, Targets);
		List<Skill> skills = DebugScript.SkillCheck();
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(skills, Del, ScriptLocalization.System_SkillSelect.CreateSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(Mybutton.Myskill.MySkill.KeyID, BChar, BChar.MyTeam), NotDraw: true);
	}
}
