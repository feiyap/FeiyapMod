using System.Collections;
using System.Collections.Generic;

public class B_Taunt : Buff, IP_SkillUse_User, IP_Awake
{
	public virtual void Awake()
	{
		Buff.TauntSkill(BChar, BChar, AggroDown: true);
	}

	public override string DescExtended()
	{
		return BuffData.Description.Replace("&target", base.Usestate_F.Info.Name);
	}

	public override void Init()
	{
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		while (base.Usestate_F != null && base.Usestate_F.IsDead)
		{
			SelfStackDestroy();
		}
	}

	public virtual void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.IsDamage && Targets.Find((BattleChar a) => a == base.Usestate_F) != null)
		{
			BattleSystem.DelayInput(SkillUseAfter());
		}
	}

	public IEnumerator SkillUseAfter()
	{
		SelfStackDestroy();
		yield return null;
	}
}
