using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Extended_LucyD_9 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(BattleSystem.instance.AllyTeam.Skills_Deck, Del, ScriptLocalization.System_SkillSelect.DrawSkill));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.Draw(Mybutton.Myskill);
		BattleSystem.DelayInput(Delay());
	}

	public IEnumerator Delay()
	{
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(BattleSystem.instance.AllyTeam.Skills_Deck, Del2, ScriptLocalization.System_SkillSelect.DrawSkill));
		yield return null;
	}

	public void Del2(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.MyTeam.Draw(Mybutton.Myskill);
	}
}
