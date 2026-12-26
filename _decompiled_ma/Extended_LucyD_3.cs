using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_LucyD_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(BattleSystem.instance.AllyTeam.Skills_Deck, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.ForceDraw(Mybutton.Myskill);
	}
}
