using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class P_King : Buff, IP_HPChange, IP_BattleStart_Ones, IP_Dead
{
	public Ai_King MainAI;

	public bool LastAttkacted;

	public bool EndEnable;

	public GameObject KingSwordImage;

	public void BattleStart(BattleSystem Ins)
	{
		BattleSystem.DelayInput(Start());
	}

	public IEnumerator Start()
	{
		if (BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Control) != null)
		{
			BattleSystem.DelayInput(BattleText.InstBattleTextAlly_Co(BattleSystem.instance.AllyList.Find((BattleAlly a) => a.Info.KeyData == GDEItemKeys.Character_Control), new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_NarhanBattle).Name));
		}
		yield return null;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (MainAI == null)
		{
			MainAI = (BChar as BattleEnemy).Ai as Ai_King;
		}
		if (MainAI == null || MainAI.Phase != 1 || BattleSystem.instance.AllyTeam.Skills.Count == 0)
		{
			return;
		}
		bool flag = false;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind("S4_King_Ex_0") != null)
			{
				flag = true;
			}
		}
		if (flag)
		{
			return;
		}
		BattleSystem.instance.AllyTeam.Skills[0].ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_S4_King_Ex_0));
		foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill2 != BattleSystem.instance.AllyTeam.Skills[0] && skill2.ExtendedFind_DataName("S4_King_Ex_0") != null)
			{
				skill2.ExtendedDelete_Dataname("S4_King_Ex_0");
			}
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (MainAI.Phase == 1 && BChar.HP <= 450)
		{
			BChar.Info.Hp = 450;
			BChar.BuffAdd(GDEItemKeys.Buff_B_S4_King_P1_Half, BChar);
			if (MainAI.Phase == 1)
			{
				(BChar as BattleEnemy).ChangeSprite(((BChar as BattleEnemy).MyComponent as C_King).Phase_1_2);
				BChar.UI.CharShake.ShakeEndbled(50f, 20f, 60);
				MasterAudio.PlaySound("Sword Hitting Metal");
				KingSwordImage = Object.Instantiate(((BChar as BattleEnemy).MyComponent as C_King).KingSword, new Vector3(-7.19f, 0f, 20.88f), Quaternion.identity);
			}
		}
		else if (MainAI.Phase == 2 && BChar.HP <= 0 && !LastAttkacted)
		{
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule is SR_LucysAdventure)
			{
				BChar.Dead();
				return;
			}
			BChar.Info.Hp = 1;
			if (BChar.BuffFind(GDEItemKeys.Buff_B_S4_King_Last))
			{
				return;
			}
			BChar.BuffRemove(GDEItemKeys.Buff_B_S4_King_P2Start_S, ForceRemove: true);
			foreach (BattleChar item in BattleSystem.instance.EnemyTeam.AliveChars_Vanish)
			{
				if (item != BChar)
				{
					item.Dead();
				}
			}
			BattleSystem.instance.AutoPosCalculate(0);
			BChar.BuffRemove(GDEItemKeys.Buff_B_S4_King_P2_P);
			BChar.BuffAdd(GDEItemKeys.Buff_B_S4_King_Last, BChar);
			(BChar as BattleEnemy).ChangeSprite(((BChar as BattleEnemy).MyComponent as C_King).Phase_1_2);
		}
		else if (MainAI.Phase == 2 && BChar.HP <= 0 && LastAttkacted)
		{
			BChar.Info.Hp = 1;
			if (!EndEnable)
			{
				EndEnable = true;
				(BChar as BattleEnemy).ChangeSprite(((BChar as BattleEnemy).MyComponent as C_King).Phase_Last);
				(BChar as BattleEnemy).MyUIObject.gameObject.SetActive(value: false);
				MasterAudio.StopAllOfSound("CA_Boss_04_Intro");
				MasterAudio.StopAllOfSound("CA_Boss_04_Loop");
				BattleSystem.DelayInput(BattleEnd());
			}
		}
	}

	public IEnumerator BattleEnd()
	{
		yield return new WaitForSecondsRealtime(2f);
		if (PlayData.TSavedata.SpRule != null)
		{
			PlayData.TSavedata.SpRule.ChellangeClearUnlockAndReward();
		}
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return null;
		}
		UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_King_Sword, codeunlock: false);
		UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_King_Cape, codeunlock: false);
		UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_King_Armor, codeunlock: false);
		UnlockWindow.Unlock(GDEItemKeys.UnlockWindow_Unlock_Ilya, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_Ilya, igdifficulty: true, character: true);
		int[] array = new int[6] { 0, 2, 1, 2, 3, 4 };
		int[] array2 = new int[6] { 2, 3, 2, 3, 5, 6 };
		int[] array3 = new int[6] { 2, 5, 3, 6, 6, 7 };
		if (!PlayData.TSavedata.HopeModeBossCradit)
		{
			List<ItemBase> list = new List<ItemBase>();
			if (SaveManager.NowData.GameOptions.Difficulty == 0)
			{
				if (array2[PlayData.TSavedata.StageNum] != 0)
				{
					list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, array2[PlayData.TSavedata.StageNum]));
				}
			}
			else if (SaveManager.NowData.GameOptions.Difficulty == 1)
			{
				if (array[PlayData.TSavedata.StageNum] != 0)
				{
					list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, array[PlayData.TSavedata.StageNum]));
				}
			}
			else if (SaveManager.NowData.GameOptions.Difficulty == 2)
			{
				list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_TimeMoney, array3[PlayData.TSavedata.StageNum]));
			}
			PlayData.TSavedata.HopeModeBossCradit = true;
			InventoryManager.Reward(list);
		}
		SaveManager.NowData.statistics.BossKIllAdd(BattleSystem.instance.MainQueueData.Key);
		SaveManager.ClearUnlock();
		DataCollectMgr.GameEnd(Win: true);
		BattleSystem.DelayInputAfter(BattleEndafter());
	}

	public IEnumerator BattleEndafter()
	{
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return null;
		}
		UIManager.FieldUIOff();
		yield return new WaitForSecondsRealtime(2f);
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(0.5f));
		yield return new WaitForSecondsRealtime(2f);
		BattleSystem.instance.BattleEnd();
	}

	public void Dead()
	{
		EndEnable = true;
		(BChar as BattleEnemy).MyUIObject.gameObject.SetActive(value: false);
		MasterAudio.StopAllOfSound("CA_Boss_04_Intro");
		MasterAudio.StopAllOfSound("CA_Boss_04_Loop");
		BattleSystem.DelayInput(BattleEnd());
	}
}
