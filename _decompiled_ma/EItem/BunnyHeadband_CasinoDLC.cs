using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace EItem;

public class BunnyHeadband_CasinoDLC : EquipBase, IP_DamageTake
{
	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Dmg >= 1)
		{
			Buff buff = BChar.BuffAdd(GDEItemKeys.Buff_B_BunnyHeadband_0, BChar);
			if (buff != null && buff.StackNum >= 6)
			{
				BattleSystem.DelayInput(Del());
				BChar.BuffRemove(GDEItemKeys.Buff_B_BunnyHeadband_0, ForceRemove: true);
				BChar.BuffAdd(GDEItemKeys.Buff_B_BunnyHeadband_Damage, BChar);
			}
		}
	}

	private IEnumerator Del()
	{
		yield return new WaitForFixedUpdate();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_BunnyHeadband_Sheild, BChar);
		}
	}

	public override void Init()
	{
		base.Init();
		PlusPerStat.MaxHP = 15;
		PlusStat.atk = 1f;
		PlusStat.HEALTaken = 20f;
	}
}
