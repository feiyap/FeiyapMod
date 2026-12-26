using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace EItem;

public class PrismStick : EquipBase, IP_BuffAdd
{
	public override void Init()
	{
		base.Init();
		PlusStat.HIT_CC = 20f;
		PlusStat.hit = 5f;
		PlusStat.HEALTaken = 20f;
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (BuffTaker != null && !BuffTaker.Dummy && BuffUser == BChar && !BuffTaker.Info.Ally && addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_CrowdControl)
		{
			BattleSystem.DelayInputAfter(Damage(BuffUser, BuffTaker));
		}
	}

	public IEnumerator Damage(BattleChar BuffUser, BattleChar BuffTaker)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		AddressableLoadManager.Instantiate(new GDEGameobjectDatasData(GDEItemKeys.GameobjectDatas_TW_Red_SunfireEffect).Gameobject_Path, AddressableLoadManager.ManageType.Character).transform.position = BuffTaker.GetTopPos();
		BuffTaker.Damage(BuffUser, (int)((float)BuffUser.GetStat.maxhp * 0.4f), BuffUser.GetCri());
	}
}
