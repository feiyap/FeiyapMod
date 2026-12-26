using System.Collections;
using System.Collections.Generic;

public class Extended_Trailofmadness : Skill_Extended
{
	public B_Trailofmadness_Ally Mainbuff;

	private bool flag;

	public override string ExtendedDes()
	{
		return base.ExtendedDes().Replace("&a", Mainbuff.PlusValue.ToString());
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		Result(Targets[0].Info.Ally, Targets.Count);
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!flag && Mainbuff.DestroyBuff)
		{
			flag = true;
			BattleSystem.DelayInput(Destroybuff());
		}
	}

	public IEnumerator Destroybuff()
	{
		SelfDestroy();
		yield return null;
	}

	public void Result(bool ally, int count)
	{
		int num = Mainbuff.PlusValue;
		if (num >= 50)
		{
			num = 50;
		}
		SkillBaseFinal.Target_BaseHeal = 0;
		SkillBaseFinal.Target_BaseDMG = 0;
		if (num > 0)
		{
			num /= count;
			if (ally)
			{
				SkillBaseFinal.Target_BaseHeal = num;
			}
			else
			{
				SkillBaseFinal.Target_BaseDMG = num;
			}
			Mainbuff.SelfDestroy();
		}
	}
}
