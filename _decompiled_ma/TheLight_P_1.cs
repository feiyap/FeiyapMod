using System.Collections;
using GameDataEditor;
using UnityEngine;

public class TheLight_P_1 : Buff, IP_PlayerTurn, IP_TurnEnd, IP_BattleStart_Ones, IP_Dead
{
	public BattleEnemy Cross1Main;

	public BattleEnemy Cross2Main;

	public BattleEnemy Cross3Main;

	public BattleEnemy Cross4Main;

	private bool stigmatext;

	public void BattleStart(BattleSystem Ins)
	{
		BattleSystem.DelayInput(Start());
	}

	public IEnumerator Start()
	{
		yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_0).Name, targetlook: true, -1);
	}

	public IEnumerator DEAD()
	{
		BattleAlly battleAlly = BChar.BattleInfo.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Priest);
		if (battleAlly != null)
		{
			yield return BattleText.InstBattleTextAlly_Co(battleAlly, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_PresselEnd).Name, Event: true);
			yield return new WaitForSecondsRealtime(1f);
		}
	}

	public IEnumerator Start1()
	{
		yield return BattleText.InstBattleText_Co(BChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_1).Name, targetlook: true, -1);
		BattleAlly battleAlly = BChar.BattleInfo.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Phoenix);
		if (battleAlly != null)
		{
			yield return BattleText.InstBattleTextAlly_Co(battleAlly, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_TheLight_1_Phoenix).Name, Event: true);
			yield return new WaitForSecondsRealtime(1f);
		}
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void Turn()
	{
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_TheLight_P_0))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_TheLight_P_0, BChar);
		}
		if (Cross1Main == null || Cross1Main.IsDead)
		{
			Cross1Main = BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_S3_Boss_TheLight_Cross, new Vector3(-4.5f, 4.15f, -2.64f), CustomPos: true);
		}
		else if (Cross2Main == null || Cross2Main.IsDead)
		{
			Cross2Main = BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_S3_Boss_TheLight_Cross, new Vector3(4.5f, 4.15f, -2.64f), CustomPos: true);
		}
		else if (Cross3Main == null || Cross3Main.IsDead)
		{
			Cross3Main = BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_S3_Boss_TheLight_Cross, new Vector3(-8.6f, 4.15f, -2.64f), CustomPos: true);
		}
		else if (Cross4Main == null || Cross4Main.IsDead)
		{
			Cross4Main = BattleSystem.instance.CreatEnemy(GDEItemKeys.Enemy_S3_Boss_TheLight_Cross, new Vector3(8.6f, 4.15f, -2.64f), CustomPos: true);
		}
		BattleSystem.instance.EnemyTeam.UpdateEnemyList();
		if (!stigmatext)
		{
			stigmatext = true;
			BattleSystem.DelayInput(Start1());
		}
	}

	public void TurnEnd()
	{
	}

	public void Dead()
	{
		BattleSystem.DelayInputAfter(DEAD());
	}
}
