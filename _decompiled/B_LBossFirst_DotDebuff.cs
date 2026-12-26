using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class B_LBossFirst_DotDebuff : Buff, IP_SkillUseHand_Team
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
		return base.DescExtended().Replace("&a", ((int)(base.Usestate_L.GetStat.atk * 0.4f) * base.StackNum).ToString()).Replace("&name", BChar.Info.Name);
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.BasicSkill && skill.Master == BChar)
		{
			BattleSystem.DelayInputAfter(Damage());
		}
	}

	public IEnumerator Damage()
	{
		MasterAudio.PlaySound("SE_AcidEffect");
		BChar.Damage(base.Usestate_L, (int)(base.Usestate_L.GetStat.atk * 0.4f) * base.StackNum, Cri: false, Pain: true, NOEFFECT: true);
		yield return new WaitForSecondsRealtime(0.3f);
	}
}
