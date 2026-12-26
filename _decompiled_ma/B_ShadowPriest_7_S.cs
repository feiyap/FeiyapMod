using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_ShadowPriest_7_S : Buff, IP_DamageTake, IP_HPChange1
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (BChar.Info.Ally == User.Info.Ally && !User.Dummy)
		{
			foreach (BattleChar @char in BattleSystem.instance.EnemyTeam.Chars)
			{
				if (!@char.IsDead && @char.BuffFind(GDEItemKeys.Buff_B_ShadowPriest_7_T))
				{
					(@char.BuffReturn(GDEItemKeys.Buff_B_ShadowPriest_7_T) as B_ShadowPriest_7_T).Damage((int)(base.Usestate_F.GetStat.atk * 0.85f), NoEffect: false);
				}
			}
			return;
		}
		foreach (BattleChar char2 in BattleSystem.instance.EnemyTeam.Chars)
		{
			if (!char2.IsDead && char2.BuffFind(GDEItemKeys.Buff_B_ShadowPriest_7_T))
			{
				(char2.BuffReturn(GDEItemKeys.Buff_B_ShadowPriest_7_T) as B_ShadowPriest_7_T).Damage((int)(base.Usestate_F.GetStat.atk * 0.33f), NoEffect: true);
			}
		}
	}

	public void HPChange1(BattleChar Char, bool Healed, int PreHPNum, int NewHPNum)
	{
		if (!(Char == BChar && Healed) || NewHPNum == PreHPNum)
		{
			return;
		}
		foreach (BattleChar @char in BattleSystem.instance.EnemyTeam.Chars)
		{
			if (!@char.IsDead && @char.BuffFind(GDEItemKeys.Buff_B_ShadowPriest_7_T))
			{
				_ = Time.frameCount;
				B_ShadowPriest_7_T b = @char.BuffReturn(GDEItemKeys.Buff_B_ShadowPriest_7_T) as B_ShadowPriest_7_T;
				BattleSystem.DelayInput(Del(b, (int)(base.Usestate_F.GetStat.atk * 0.33f)));
			}
		}
	}

	private IEnumerator Del(B_ShadowPriest_7_T b, int _damage)
	{
		b.Damage(_damage, NoEffect: true);
		yield break;
	}

	public override void Init()
	{
		base.Init();
	}
}
