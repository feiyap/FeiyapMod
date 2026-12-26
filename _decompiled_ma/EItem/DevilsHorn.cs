using System.Collections;

namespace EItem;

public class DevilsHorn : EquipBase, IP_BuffAdd
{
	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (BuffUser == BChar && !BuffTaker.Info.Ally && addedbuff.BuffData.Debuff)
		{
			BattleSystem.DelayInput(Del(BuffUser, BuffTaker));
		}
	}

	public IEnumerator Del(BattleChar BuffUser, BattleChar BuffTaker)
	{
		if (BuffTaker != null && !BuffTaker.IsDead)
		{
			BuffTaker.Damage(BuffUser, 3, Cri: false, Pain: true);
		}
		yield break;
	}

	public override void Init()
	{
		PlusStat.HIT_DOT = 20f;
		PlusStat.HIT_DEBUFF = 20f;
		PlusStat.atk = 1f;
		PlusStat.dod = 10f;
		OnePassive = true;
		base.Init();
	}
}
