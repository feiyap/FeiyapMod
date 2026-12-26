using System.Collections;
using UnityEngine;

public class B_HuntersNose_0 : Buff, IP_SkillUse_User_After
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended("Ex_HuntersNose_0");
	}

	public void SkillUseAfter(Skill SkillD)
	{
		if (SkillD.IsDamage)
		{
			BattleSystem.DelayInputAfter(Del());
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		SelfDestroy();
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if (AddedSkill.Master == BChar && AddedSkill.IsDamage)
		{
			return true;
		}
		return false;
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", (10 * base.StackNum).ToString());
	}
}
