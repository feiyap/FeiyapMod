using System.Collections;
using System.Collections.Generic;

public class S_ProgramMaster_LastAttack : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BattleSystem.DelayInput(Dead(Targets[0]));
	}

	public IEnumerator Dead(BattleChar Target)
	{
		Target.Damage(BChar, 9999, Cri: false, Pain: false, NOEFFECT: false, 100);
		Target.Dead();
		yield return null;
	}
}
