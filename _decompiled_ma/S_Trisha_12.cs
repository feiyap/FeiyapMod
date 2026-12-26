using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class S_Trisha_12 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BChar.BuffRemove(GDEItemKeys.Buff_B_Trisha_P_1);
		BattleSystem.DelayInputAfter(Del());
	}

	public IEnumerator Del()
	{
		P_Trisha.TrishaPassiveOn(BChar);
		yield return null;
	}
}
