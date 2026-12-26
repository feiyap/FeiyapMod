using System.Collections;
using System.Collections.Generic;

public class Ex_PopcornGirl_Lucy_2 : BuffSkillExHand
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		PlusSkillPerFinal.Damage = 33;
		PlusSkillPerFinal.Heal = 33;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		flag = true;
		BattleSystem.DelayInput(Del());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (!flag)
		{
			PlusSkillPerFinal.Damage = 0;
			PlusSkillPerFinal.Heal = 0;
		}
	}

	public IEnumerator Del()
	{
		MainBuff.SelfStackDestroy();
		yield break;
	}
}
