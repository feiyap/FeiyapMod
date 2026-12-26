using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class SkillWe_SelfpainDMG : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		if (!MySkill.BasicSkill)
		{
			BattleSystem.DelayInputAfter(Damage());
		}
	}

	public IEnumerator Damage()
	{
		MasterAudio.PlaySound("SE_AcidEffect");
		BChar.Damage(BChar, 3, Cri: false, Pain: true, NOEFFECT: true);
		yield return new WaitForSecondsRealtime(0.3f);
	}
}
