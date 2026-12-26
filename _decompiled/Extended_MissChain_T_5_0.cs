using System.Collections;
using System.Collections.Generic;

public class Extended_MissChain_T_5_0 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BChar.MyTeam.AP++;
	}

	public override IEnumerator DrawAction()
	{
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(MySkill, BChar, UseButton: false, Debuff: false, Quick: false));
		yield return BattleSystem.instance.StartCoroutine(BChar.MyTeam._Draw());
	}
}
