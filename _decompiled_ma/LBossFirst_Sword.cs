using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using UnityEngine;

public class LBossFirst_Sword : Skill_Extended
{
	public override void SkillUseHand(BattleChar Target)
	{
		BattleSystem.DelayInputAfter(MakeNewSword());
	}

	public override void DiscardSingle(bool Click)
	{
		BattleSystem.DelayInputAfter(MakeNewSword());
	}

	public static IEnumerator MakeNewSword()
	{
		yield return new WaitForFixedUpdate();
		if (BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count < 5 && !BattleEvent_LBFirst.StopBattle)
		{
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemy(GDEItemKeys.Enemy_LBossFirst_Summons_0, SwordPosSet(GDEItemKeys.Enemy_LBossFirst_Summons_0), PositionChange));
		}
	}

	public static void PositionChange(BattleChar Input)
	{
		BattleSystem.DelayInputAfter(Del());
		static IEnumerator Del()
		{
			if (BattleEvent_LBFirst.Boss != null && BattleEvent_LBFirst.MainP != null)
			{
				List<BattleEnemy> list = BattleSystem.instance.EnemyList.FindAll((BattleEnemy i) => i.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_0);
				if (BattleEvent_LBFirst.MainP.Phase == 3)
				{
					List<BattleChar> list2 = BattleSystem.instance.EnemyTeam.AliveChars_Vanish.FindAll((BattleChar i) => i.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1 || i.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1_0);
					if (list2 != null && list2.Count > 0)
					{
						for (int num = 0; num < list2.Count; num++)
						{
							try
							{
								(list2[num] as BattleEnemy).PosObject.GetComponent<SmoothMove>().Move(LbossFirst_Position.Position_List1[num]);
								(list2[num] as BattleEnemy).PosObject.GetComponent<SmoothMove>().enabled = true;
							}
							catch (Exception message)
							{
								Debug.LogError(message);
							}
						}
					}
					if (list != null && list.Count > 0)
					{
						for (int num2 = 0; num2 < list.Count; num2++)
						{
							try
							{
								list[num2].PosObject.GetComponent<SmoothMove>().Move(LbossFirst_Position.Position_List2[num2]);
								list[num2].PosObject.GetComponent<SmoothMove>().enabled = true;
							}
							catch (Exception message2)
							{
								Debug.LogError(message2);
							}
						}
					}
				}
				else if (list != null && list.Count > 0)
				{
					for (int num3 = 0; num3 < list.Count; num3++)
					{
						list[num3].PosObject.GetComponent<SmoothMove>().Move(LbossFirst_Position.Position_List[num3]);
						list[num3].PosObject.GetComponent<SmoothMove>().enabled = true;
					}
				}
			}
			yield break;
		}
	}

	public static Vector3 SwordPosSet(string MobName)
	{
		if (BattleEvent_LBFirst.MainP != null && BattleEvent_LBFirst.MainP.Phase != 3)
		{
			int num = 0;
			for (num = 0; BattleEvent_LBFirst.occupiedPositions.Any((LbossFirst_Position i) => i.PosNum == num); num++)
			{
			}
			return LbossFirst_Position.Position_List[num];
		}
		if (MobName == GDEItemKeys.Enemy_LBossFirst_Summons_0)
		{
			int num2 = 0;
			for (num2 = 0; BattleEvent_LBFirst.occupiedPositions2.Any((LbossFirst_Position i) => i.PosNum == num2); num2++)
			{
			}
			return LbossFirst_Position.Position_List2[num2];
		}
		if (MobName == GDEItemKeys.Enemy_LBossFirst_Summons_1 || MobName == GDEItemKeys.Enemy_LBossFirst_Summons_1_0)
		{
			int num3 = 0;
			for (num3 = 0; BattleEvent_LBFirst.occupiedPositions1.Any((LbossFirst_Position i) => i.PosNum == num3); num3++)
			{
			}
			return LbossFirst_Position.Position_List1[num3];
		}
		return Vector3.zero;
	}
}
