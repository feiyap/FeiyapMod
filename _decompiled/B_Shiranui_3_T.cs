using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class B_Shiranui_3_T : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (10 * base.StackNum).ToString()).Replace("&name", BChar.Info.Name);
	}

	public IEnumerator Damage()
	{
		MasterAudio.PlaySound("SE_AcidEffect");
		BChar.Damage(base.Usestate_L, 10 * base.StackNum, Cri: false, Pain: true, NOEFFECT: true);
		yield return new WaitForSecondsRealtime(0.3f);
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.BasicSkill && skill.Master == BChar)
		{
			BattleSystem.DelayInputAfter(Damage());
		}
	}
}
