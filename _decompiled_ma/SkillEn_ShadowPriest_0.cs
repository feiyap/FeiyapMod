using System.Collections;
using UnityEngine;

public class SkillEn_ShadowPriest_0 : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		APChange = -1;
		OnePassive = true;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		BattleSystem.DelayInput(PainDamage());
	}

	public IEnumerator PainDamage()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		BChar.Damage(BChar, 4, Cri: false, Pain: true);
	}

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 1)
		{
			return true;
		}
		return false;
	}
}
