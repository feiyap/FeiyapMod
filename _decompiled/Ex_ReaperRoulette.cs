using System.Collections;

public class Ex_ReaperRoulette : BuffSkillExHand
{
	private bool flag;

	public override void Init()
	{
		base.Init();
		PlusSkillPerFinal.Damage = 30;
		PlusSkillPerFinal.Heal = 30;
	}

	public override void FixedUpdate()
	{
		if (!flag && (MainBuff == null || MainBuff.DestroyBuff))
		{
			SelfDestroy();
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		base.SkillUseHand(Target);
		flag = true;
		BattleSystem.DelayInput(Del());
	}

	public IEnumerator Del()
	{
		MainBuff.SelfDestroy();
		yield break;
	}
}
