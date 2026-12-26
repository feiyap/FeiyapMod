using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_Ilya_4_T : Buff, IP_BuffAdd
{
	public override string DescInit()
	{
		if (base.StackNum == 2)
		{
			return base.DescInit().Replace("&a", ((int)(base.Usestate_F.GetStat.atk * 0.4f)).ToString());
		}
		return base.DescInit().Replace("&a", ((int)(base.Usestate_F.GetStat.atk * 0.25f)).ToString());
	}

	public IEnumerator Damage(int damage)
	{
		yield return new WaitForSeconds(0.07f);
		AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_Ilya_SnowFlakeEffect).Gameobject_Path, AddressableLoadManager.ManageType.Character).transform.position = BChar.GetTopPos();
		BChar.Damage(base.Usestate_F, damage, Cri: false, Pain: true);
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (BuffTaker == BChar && addedbuff.BuffData.Debuff)
		{
			if (base.StackNum == 2)
			{
				BattleSystem.DelayInput(Damage((int)(base.Usestate_F.GetStat.atk * 0.4f)));
			}
			else
			{
				BattleSystem.DelayInput(Damage((int)(base.Usestate_F.GetStat.atk * 0.25f)));
			}
		}
	}
}
