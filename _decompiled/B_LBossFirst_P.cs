using System;
using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class B_LBossFirst_P : Buff, IP_PlayerTurn, IP_HPChange, IP_PlayerTurn_1, IP_Dead, IP_EnemyAttackScene, IP_BattleStart_Ones
{
	public List<string> CantBuff = new List<string>();

	public int Phase = 1;

	public bool PhaseEnd;

	public int DummyNum;

	public bool Phase2Upfirst;

	public int Talk;

	public bool UsedPhase2Attack;

	public GameObject Wing;

	public List<string> CantBuffPhase2 = new List<string>();

	private bool Phase1Scene;

	public int Phase3AttackSkill = 1;

	public bool CutDownDialogue;

	public override void Init()
	{
		base.Init();
		Phase = 1;
		AddressableLoadManager.LoadManagedAsset<GameObject>("Assets/Resources_moved/Particle/LastBoss/LastBoss_Phase2.prefab", AddressableLoadManager.ManageType.Battle);
		AddressableLoadManager.LoadManagedAsset<GameObject>("Assets/Resources_moved/Particle/LastBoss/LBossPhase2SwordWing.prefab", AddressableLoadManager.ManageType.Battle);
		AddressableLoadManager.LoadManagedAsset<GameObject>("Assets/Resources_moved/Particle/LastBoss/LastBoss_P3Start.prefab", AddressableLoadManager.ManageType.Battle);
		AddressableLoadManager.LoadManagedAsset<GameObject>("Assets/Resources_moved/Particle/LastBoss/LastBossP3NextScene/AzarPhase3Swords.prefab", AddressableLoadManager.ManageType.Battle);
	}

	public IEnumerator dummyAdd()
	{
		yield return new WaitForFixedUpdate();
		if (BattleSystem.instance.AllyTeam.Skills.Count < 8)
		{
			if (DummyNum >= BattleSystem.instance.AllyTeam.AliveChars.Count)
			{
				DummyNum = 0;
			}
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_DummyCard, BattleSystem.instance.AllyTeam.AliveChars[DummyNum], BattleSystem.instance.AllyTeam), NotDraw: true);
			DummyNum++;
		}
	}

	public IEnumerator GuardAdd()
	{
		yield return new WaitForFixedUpdate();
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Block, BattleSystem.instance.AllyTeam.LucyAlly, BattleSystem.instance.AllyTeam), NotDraw: true);
	}

	public IEnumerator Phase2Start()
	{
		GameObject gameObject = AddressableLoadManager.Instantiate("Assets/Resources_moved/Particle/LastBoss/LastBoss_Phase2.prefab", AddressableLoadManager.ManageType.Battle);
		Wing = AddressableLoadManager.Instantiate("Assets/Resources_moved/Particle/LastBoss/LBossPhase2SwordWing.prefab", AddressableLoadManager.ManageType.Battle, (BChar as BattleEnemy).Monsmap.MainSprite.transform);
		gameObject.transform.position = BChar.GetTopPos();
		gameObject.GetComponent<SkillParticle>().init(null, BChar, BChar);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, 0.1f, gameObject.transform.position.z);
		(BChar as BattleEnemy).ChangeSprite(((BChar as BattleEnemy).MyComponent as C_LastBoss).Phase2);
		Phase = 2;
		BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase2Change, BChar);
		PhaseEnd = false;
		if (UnityEngine.Random.Range(0, 2) == 0)
		{
			Phase2Upfirst = true;
		}
		BChar.HP = BChar.GetStat.maxhp;
		yield return null;
	}

	public void Turn()
	{
		if (Phase != 2 || !PhaseEnd)
		{
			return;
		}
		GameObject gameObject = AddressableLoadManager.Instantiate("Assets/Resources_moved/Particle/LastBoss/LastBoss_P3Start.prefab", AddressableLoadManager.ManageType.Battle);
		gameObject.transform.position = BChar.GetTopPos();
		gameObject.GetComponent<SkillParticle>().init(null, BChar, BChar);
		gameObject.transform.position = new Vector3(gameObject.transform.position.x, 0.1f, gameObject.transform.position.z);
		AddressableLoadManager.Instantiate("Assets/Resources_moved/Particle/LastBoss/LastBossP3NextScene/AzarPhase3Swords.prefab", AddressableLoadManager.ManageType.Battle).transform.position = new Vector3(7f, 9.8f, 52.3f);
		(BChar as BattleEnemy).ChangeSprite(((BChar as BattleEnemy).MyComponent as C_LastBoss).Phase3);
		Phase = 3;
		BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_Main, BChar);
		BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_AttackBuff, BChar);
		PhaseEnd = false;
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.EnemyTeam.AliveChars);
		if (BattleSystem.instance.EnemyTeam.AliveChars.Count < 4)
		{
			return;
		}
		int num = BattleSystem.instance.EnemyTeam.AliveChars.Count - 3;
		int num2 = 0;
		for (int i = 0; i < list.Count; i++)
		{
			if (BattleSystem.instance.EnemyTeam.AliveChars[i].Info.KeyData != GDEItemKeys.Enemy_LBossFirst)
			{
				BattleSystem.instance.EnemyTeam.AliveChars[i].Dead();
				num2++;
				if (num2 >= num)
				{
					break;
				}
			}
		}
	}

	public IEnumerator Phase1End()
	{
		yield return new WaitForSecondsRealtime(0.1f);
		BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(Skill.TempSkill(GDEItemKeys.Skill_S_ProgramMaster_LucyAttack_2, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), BChar);
		BattleSystem.DelayInputAfter(Phase1End2());
	}

	public IEnumerator Phase1End2()
	{
		yield return new WaitForSecondsRealtime(0.2f);
		BattleSystem.instance.AllyTeam.LucyChar.ParticleOut(Skill.TempSkill(GDEItemKeys.Skill_S_LbossFirst_NextPhase_Lucy, BChar, BChar.MyTeam), BChar);
		Phase = 2;
		PhaseEnd = false;
		BChar.HP = BChar.GetStat.maxhp;
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (Phase == 1 && BChar.HP <= 0)
		{
			BChar.Info.Hp = 1;
			if (!PhaseEnd && !Phase1Scene)
			{
				Phase1Scene = true;
				BattleSystem.DelayInputAfter(Phase1End());
			}
		}
		else
		{
			if (Phase != 2 || BChar.HP > 0)
			{
				return;
			}
			BChar.Info.Hp = 1;
			if (!BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Phase2Change) && !PhaseEnd && !BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Phase1EndBarriar))
			{
				if (Wing.gameObject != null)
				{
					UnityEngine.Object.Destroy(Wing.gameObject);
				}
				BChar.BuffRemove(GDEItemKeys.Buff_B_LBossFirst_P_Blast, ForceRemove: true);
				BChar.BuffRemove(GDEItemKeys.Buff_B_LBossFirst_P_Blast_buff, ForceRemove: true);
				BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase1EndBarriar, BChar);
			}
		}
	}

	public void Turn1()
	{
		if (Phase == 2)
		{
			if (!PhaseEnd && BChar.BuffFind(GDEItemKeys.Buff_B_LBossFirst_Phase1EndBarriar))
			{
				BChar.BuffRemove(GDEItemKeys.Buff_B_LBossFirst_P_Blast, ForceRemove: true);
				BChar.BuffRemove(GDEItemKeys.Buff_B_LBossFirst_P_Blast_buff, ForceRemove: true);
				BChar.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase1EndBarriar, BChar);
			}
			if (BattleSystem.instance.AllyTeam.Skills.Count < 8)
			{
				int num = 7 - BattleSystem.instance.AllyTeam.Skills.Count;
				for (int i = 0; i < num; i++)
				{
					BattleSystem.DelayInput(dummyAdd());
				}
			}
			BattleSystem.DelayInput(GuardAdd());
		}
		if (Phase != 3)
		{
			return;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.EnemyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData == GDEItemKeys.Enemy_LBossFirst_Summons_1)
			{
				return;
			}
		}
		if (BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_Phase3_LastAttack) == null)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Phase3_LastAttack, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleEvent_LBFirst.StopBattle = true;
		}
	}

	public void Dead()
	{
		BattleSystem.DelayInput(BattleEnd());
	}

	private IEnumerator BattleEnd()
	{
		yield return new WaitForSecondsRealtime(2f);
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			ally.Info.Hp = ally.Recovery;
			ally.MyBasicSkill.MainAni.SetBool("Using", value: false);
			if (ally.Info.Hp <= 0 && ally.Info.GetData.Key != GDEItemKeys.Character_Phoenix)
			{
				ally.IsDead = true;
			}
			if (ally.IsDead)
			{
				ally.Info.Hp = 0;
			}
		}
		if (PlayData.TSavedata.SpRule != null)
		{
			PlayData.TSavedata.SpRule.ChellangeClearUnlockAndReward();
		}
		while ((bool)GameObject.FindGameObjectWithTag("BattleStop"))
		{
			yield return null;
		}
		Action completionCallback = delegate
		{
			MasterAudio.StopBus("BGM");
			MasterAudio.StopBus("BGM");
			MasterAudio.StopBus("BGM");
			MasterAudio.StopBus("StoryBGM");
		};
		MasterAudio.FadeBusToVolume("BGM", 0f, 0.5f, completionCallback, willStopAfterFade: true, willResetVolumeAfterFade: true);
		MasterAudio.PlaySound("Clear");
		int[] array = new int[6] { 0, 2, 1, 2, 3, 4 };
		int[] array2 = new int[6] { 2, 3, 2, 3, 5, 6 };
		int[] array3 = new int[6] { 2, 5, 3, 6, 6, 7 };
		List<ItemBase> list = new List<ItemBase>();
		if (!PlayData.TSavedata.HopeModeBossCradit)
		{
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
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_EquipPouch));
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_EquipPouch));
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookLucy_Rare));
			list.Add(ItemBase.GetItem(GDEItemKeys.Item_Misc_Soul, 5));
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
		yield return new WaitForSecondsRealtime(2f);
		BattleSystem.instance.BattleEnd();
	}

	public IEnumerator EnemyAttackScene(Skill UseSkill, List<BattleChar> Targets)
	{
		if (UseSkill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_CutDown && PlayData.TSavedata.NowPlayMode == EPlayMode.StoryMode && !CutDownDialogue)
		{
			((BChar as BattleEnemy).MyComponent as C_LastBoss).Phase2AttackDIalogue.DialogueEnd.AddListener(delegate
			{
				CutDownDialogue = true;
			});
			((BChar as BattleEnemy).MyComponent as C_LastBoss).Phase2AttackDIalogue.Activate();
		}
		yield return null;
	}

	public void BattleStart(BattleSystem Ins)
	{
		Ins.BattleExtended.Add(new BattleEvent_LBFirst());
		BattleEvent_LBFirst.Boss = BChar;
		BattleEvent_LBFirst.MainP = this;
	}
}
