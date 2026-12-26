using System.Collections;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class B_TW_Red_3_T : Buff, IP_BuffAdd
{
	private int Max;

	public override void Init()
	{
		base.Init();
		if (BattleSystem.instance != null && BattleSystem.instance.AllyList.Any((BattleAlly i) => i.BuffFind("B_TW_Red_R2_S")))
		{
			BuffData.MaxStack = 3;
		}
		else
		{
			BuffData.MaxStack = 2;
		}
	}

	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(base.Usestate_F.GetStat.atk * 0.18f * (float)base.StackNum)).ToString()).Replace("&b", ((int)(base.Usestate_F.GetStat.atk * 0.7f) * base.StackNum).ToString());
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		Max = 0;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if ((!addedbuff.IsHide && Max <= 1) || addedbuff.BuffData.Key == GDEItemKeys.Buff_B_TW_Blue_2_T)
		{
			if (addedbuff.BuffData.Key == GDEItemKeys.Buff_B_TW_Blue_2_T)
			{
				BattleSystem.DelayInput(Damage((int)(base.Usestate_F.GetStat.atk * 0.7f) * base.StackNum));
			}
			else if (BuffTaker.Info.Ally && !BuffTaker.IsLucyNoC && !addedbuff.BuffData.Debuff)
			{
				BattleSystem.DelayInput(Damage((int)(base.Usestate_F.GetStat.atk * 0.18f) * base.StackNum));
				Max++;
			}
		}
	}

	public IEnumerator Damage(int damage)
	{
		yield return new WaitForSecondsRealtime(0.1f);
		AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_TW_Red_SunfireEffect).Gameobject_Path, AddressableLoadManager.ManageType.Character).transform.position = BChar.GetTopPos();
		BChar.Damage(BattleSystem.instance.DummyChar, damage, Cri: false, Pain: true);
	}
}
