using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class B_CasinoGame : Buff, IP_Draw, IP_Awake, IP_SkillUseHand_Team, IP_Discard, IP_PotionUse, IP_ChangeCantDraw, IP_CantDrawAfter, IP_UsedDeckToDeck, IP_SomeOneDead
{
	public static B_CasinoGame instance;

	public int Wager;

	private int _UsedHitNum;

	private List<Skill> SaveList = new List<Skill>();

	private List<Skill> SaveDeckList = new List<Skill>();

	private List<Skill> SaveUsedDeckList = new List<Skill>();

	private CasinoBossUI ScoreUI;

	public int JACK;

	public static List<string> SpecialCard = new List<string>
	{
		GDEItemKeys.Skill_S_BlackJack_Stand,
		GDEItemKeys.Skill_S_BlackJack_Raise,
		GDEItemKeys.Skill_S_BlackJack_CheckDeck,
		GDEItemKeys.Skill_S_BlackJack_Hit,
		GDEItemKeys.Skill_S_LBossFirst_DummyCard_Onlydefeat
	};

	private bool flag;

	private bool PlayerBust_flag;

	private int WinFlag = 1412;

	private bool TurnBackCard_flag;

	private int _num;

	private int pre_ApCount;

	private float waitTime;

	private int EnemyShuffleTimes;

	private int dummyadd_times;

	private static BattleChar _functionCardMaster;

	public int UsedHitNum
	{
		get
		{
			return _UsedHitNum;
		}
		set
		{
			if (value >= 2)
			{
				BattleSystem.instance.AllyTeam.Skills.Find((Skill i) => i.MySkill.KeyID == GDEItemKeys.Skill_S_BlackJack_Raise)?.Delete();
			}
			_UsedHitNum = value;
		}
	}

	public bool PlayerTurn { get; private set; }

	public bool EnemyTurn { get; private set; }

	public int PlayerApCount { get; private set; }

	public int EnemyApCount { get; private set; }

	public void Awake()
	{
		OnePassive = true;
		instance = this;
		BattleSystem.instance.AllyTeam.NeedCantDrawCheck = true;
		BattleSystem.DelayInput(BlackJack_Start());
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	private IEnumerator BlackJack_Start()
	{
		BattleSystem.instance.CantTurnEnd = true;
		PlayerTurn = false;
		EnemyTurn = false;
		BattleSystem.instance.Aleart(ScriptLocalization.Chartext_Enemy_Casino.AleartUI_StartGamble);
		MasterAudio.FadeBusToVolume("StoryBGM", 1f, 1f);
		MasterAudio.FadeBusToVolume("BGM", 0f, 1f);
		MasterAudio.PlaySound("CasinoBattleCheering");
		MasterAudio.PlaySound("CasinoBoss_Gamble");
		BattleSystem.instance.MapObject.GetComponentInChildren<Animator>().SetBool("Gamble", value: true);
		JACK = 12 + RandomManager.RandomInt(BChar.GetRandomClass().Main, 0, 4);
		SaveList.Clear();
		SaveDeckList.Clear();
		SaveUsedDeckList.Clear();
		yield return new WaitForFixedUpdate();
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			SaveDeckList.Add(item);
		}
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
		{
			SaveUsedDeckList.Add(item2);
		}
		for (int num = BattleSystem.instance.AllyTeam.Skills.Count - 1; num >= 0; num--)
		{
			Skill skill = BattleSystem.instance.AllyTeam.Skills[num];
			SaveList.Add(skill);
			skill.Remove();
		}
		SaveList.Reverse();
		yield return new WaitForFixedUpdate();
		yield return new WaitForSeconds(0.2f);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_Stand, FindFunctionCardMaster(), BattleSystem.instance.AllyTeam), NotDraw: true);
		yield return new WaitForSeconds(0.4f);
		if (PlayData.TSavedata._Gold >= 500)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_Raise, FindFunctionCardMaster(), BattleSystem.instance.AllyTeam), NotDraw: true);
		}
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_CheckDeck, FindFunctionCardMaster(), BattleSystem.instance.AllyTeam), NotDraw: true);
		PlayerTurn = true;
		EnemyTurn = false;
		BattleSystem.instance.AllyTeam.Draw(2);
		yield return new WaitForFixedUpdate();
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_Hit, FindFunctionCardMaster(), BattleSystem.instance.AllyTeam), NotDraw: true);
		if (ScoreUI == null)
		{
			ScoreUI = Object.Instantiate((BChar as BattleEnemy).MyUIObject.custom.miscObject[0].GetComponent<CasinoBossUI>(), BattleSystem.instance.MainUICanvas.transform);
			ScoreUI.transform.SetAsFirstSibling();
			yield return ScoreUI.Co_SetActive(b: true);
		}
		else
		{
			yield return ScoreUI.Co_SetActive(b: true);
		}
		ScoreUI.JACK = JACK;
		if (P_TheDealer.instance.isBlackJackFirst)
		{
			P_TheDealer.instance.isBlackJackFirst = false;
			BattleSystem.DelayInputAfter(Co_TextOut(0, true, ScriptLocalization.Chartext_Enemy_Casino.GambleStart_0));
		}
		else
		{
			BattleSystem.DelayInputAfter(Co_TextOut(0, true, ScriptLocalization.Chartext_Enemy_Casino.GambleStart_1, ScriptLocalization.Chartext_Enemy_Casino.GambleStart_2));
		}
	}

	public void BlackJack_EnemyTurn()
	{
		EnemyTurn = true;
		PlayerTurn = false;
		ScoreUI.MyAni.Play("ChangeToBoss");
		MasterAudio.PlaySound("CasinoNarhan_GambleNarhanTurn");
		for (int num = BattleSystem.instance.AllyTeam.Skills.Count - 1; num >= 0; num--)
		{
			Skill skill = BattleSystem.instance.AllyTeam.Skills[num];
			if (SpecialCard.Contains(skill.MySkill.KeyID))
			{
				skill.Delete();
			}
			else
			{
				skill.Remove();
			}
		}
		BattleSystem.instance.AllyTeam.Draw();
	}

	public override void SelfdestroyPlus()
	{
		base.SelfdestroyPlus();
		BattleSystem.DelayInputAfter(DeleteExtended());
		instance = null;
	}

	private IEnumerator DeleteExtended()
	{
		yield return new WaitForFixedUpdate();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_BlackJackGame) != null)
			{
				skill.ExtendedDelete_Dataname(GDEItemKeys.SkillExtended_Ex_BlackJackGame);
			}
			if (skill.ExtendedFind<Ex_BlackJackGame_PlusAP>() != null)
			{
				skill.ExtendedDelete<Ex_BlackJackGame_PlusAP>();
			}
		}
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_BlackJackGame) != null)
			{
				item.ExtendedDelete_Dataname(GDEItemKeys.SkillExtended_Ex_BlackJackGame);
			}
			if (item.ExtendedFind<Ex_BlackJackGame_PlusAP>() != null)
			{
				item.ExtendedDelete<Ex_BlackJackGame_PlusAP>();
			}
		}
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
		{
			if (item2.ExtendedFind_DataName(GDEItemKeys.SkillExtended_Ex_BlackJackGame) != null)
			{
				item2.ExtendedDelete_Dataname(GDEItemKeys.SkillExtended_Ex_BlackJackGame);
			}
			if (item2.ExtendedFind<Ex_BlackJackGame_PlusAP>() != null)
			{
				item2.ExtendedDelete<Ex_BlackJackGame_PlusAP>();
			}
		}
		yield return new WaitForFixedUpdate();
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (PlayerTurn || EnemyTurn)
		{
			if (Drawskill != null && !SpecialCard.Contains(Drawskill.MySkill.KeyID) && Drawskill.ExtendedFind(GDEItemKeys.SkillExtended_Ex_BlackJackGame) == null)
			{
				Drawskill.ExtendedAdd(GDEItemKeys.SkillExtended_Ex_BlackJackGame);
			}
			yield return new WaitForFixedUpdate();
			yield return CheckTotalNumber();
		}
	}

	private void AddPlusExtend()
	{
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind<Ex_BlackJackGame>() == null && !SpecialCard.Contains(skill.MySkill.KeyID))
			{
				skill.ExtendedAdd_Battle(new Ex_BlackJackGame());
			}
		}
		foreach (Skill item in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item.ExtendedFind<Ex_BlackJackGame>() == null && !SpecialCard.Contains(item.MySkill.KeyID))
			{
				item.ExtendedAdd_Battle(new Ex_BlackJackGame());
			}
		}
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_UsedDeck)
		{
			if (item2.ExtendedFind<Ex_BlackJackGame>() == null && !SpecialCard.Contains(item2.MySkill.KeyID))
			{
				item2.ExtendedAdd_Battle(new Ex_BlackJackGame());
			}
		}
	}

	private IEnumerator CheckTotalNumber()
	{
		if (flag)
		{
			yield break;
		}
		flag = true;
		if (PlayerTurn)
		{
			PlayerApCount = 0;
			AddPlusExtend();
			yield return new WaitForFixedUpdate();
			foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
			{
				if (skill.ExtendedFind(GDEItemKeys.SkillExtended_Ex_BlackJackGame) != null || skill.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_DummyCard_Onlydefeat)
				{
					PlayerApCount += skill.AP;
				}
			}
			ScoreUI.SetNum("Lucy", PlayerApCount.ToString());
			ScoreUI.SetNum("Boss", "0");
			ScoreUI.SetNum("Gold", Wager.ToString());
			yield return new WaitForFixedUpdate();
			if (PlayerApCount > JACK)
			{
				BattleSystem.DelayInputAfter(PlayerBust_Check());
			}
		}
		else if (EnemyTurn)
		{
			EnemyApCount = 0;
			AddPlusExtend();
			yield return new WaitForFixedUpdate();
			foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
			{
				if (skill2.ExtendedFind(GDEItemKeys.SkillExtended_Ex_BlackJackGame) != null || skill2.MySkill.KeyID == GDEItemKeys.Skill_S_LBossFirst_DummyCard_Onlydefeat)
				{
					EnemyApCount += skill2.AP;
				}
			}
			ScoreUI.SetNum("Lucy", PlayerApCount.ToString());
			ScoreUI.SetNum("Boss", EnemyApCount.ToString());
			ScoreUI.SetNum("Gold", Wager.ToString());
			yield return new WaitForFixedUpdate();
			if (EnemyApCount > JACK)
			{
				yield return EnemyBust();
				flag = false;
				yield break;
			}
			if (EnemyApCount <= PlayerApCount && EnemyApCount < JACK)
			{
				yield return new WaitForFixedUpdate();
				yield return new WaitForSeconds(0.5f);
				if (dummyadd_times > 20)
				{
					yield return PlayerDraw();
					yield break;
				}
				yield return BattleSystem.instance.AllyTeam._Draw();
				yield return new WaitForSeconds(0.1f);
			}
			else
			{
				yield return CheckWin();
			}
		}
		flag = false;
	}

	private IEnumerator CheckWin()
	{
		if (PlayerApCount > EnemyApCount)
		{
			MasterAudio.StopAllOfSound("CasinoNarhan_GambleNarhanTurn");
			yield return PlayerWin();
		}
		else if (PlayerApCount == EnemyApCount)
		{
			MasterAudio.StopAllOfSound("CasinoNarhan_GambleNarhanTurn");
			yield return Co_TextOut(0, false, ScriptLocalization.Chartext_Enemy_Casino.GambleDraw_0);
			BattleSystem.instance.Aleart(ScriptLocalization.Chartext_Enemy_Casino.AleartUI_Draw);
			yield return PlayerDraw();
		}
		else
		{
			BattleSystem.instance.Aleart(ScriptLocalization.Chartext_Enemy_Casino.AleartUI_Lose);
			MasterAudio.StopAllOfSound("CasinoNarhan_GambleNarhanTurn");
			yield return new WaitForSeconds(0.8f);
			yield return PlayerLost();
			yield return new WaitForSecondsRealtime(0.5f);
			yield return Co_TextOut(0, false, ScriptLocalization.Chartext_Enemy_Casino.GambleLose_0, ScriptLocalization.Chartext_Enemy_Casino.GambleLose_1);
		}
	}

	private IEnumerator PlayerBust()
	{
		yield return new WaitForSeconds(0.2f);
		yield return Co_TextOut(0, false, ScriptLocalization.Chartext_Enemy_Casino.GambleBurst_0, ScriptLocalization.Chartext_Enemy_Casino.GambleBurst_1);
		yield return new WaitForSeconds(0.8f);
		BattleSystem.instance.Aleart(ScriptLocalization.Chartext_Enemy_Casino.AleartUI_Burst);
		yield return PlayerLost();
	}

	private IEnumerator EnemyBust()
	{
		yield return new WaitForSeconds(0.5f);
		yield return PlayerWin();
	}

	private IEnumerator PlayerBust_Check()
	{
		if (PlayerBust_flag)
		{
			yield break;
		}
		PlayerBust_flag = true;
		yield return new WaitForFixedUpdate();
		yield return new WaitForSeconds(0.2f);
		PlayerApCount = 0;
		yield return new WaitForFixedUpdate();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.ExtendedFind(GDEItemKeys.SkillExtended_Ex_BlackJackGame) != null)
			{
				PlayerApCount += skill.AP;
			}
		}
		yield return new WaitForFixedUpdate();
		if (PlayerApCount > JACK)
		{
			yield return PlayerBust();
		}
		PlayerBust_flag = false;
	}

	private IEnumerator PlayerDraw()
	{
		if (WinFlag != 0)
		{
			MasterAudio.StopAllOfSound("CasinoNarhan_GambleNarhanTurn");
			WinFlag = 0;
			PlayerTurn = false;
			EnemyTurn = false;
			Debug.Log("PlayerDraw");
			if (Wager > 0)
			{
				InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, Wager));
				Wager = 0;
			}
			yield return new WaitForFixedUpdate();
			CloseUI();
			yield return new WaitForSecondsRealtime(0.2f);
			yield return TurnBackCard();
		}
	}

	private IEnumerator PlayerWin()
	{
		if (WinFlag == 1)
		{
			yield break;
		}
		BattleSystem.instance.Aleart(ScriptLocalization.Chartext_Enemy_Casino.AleartUI_Win);
		WinFlag = 1;
		PlayerTurn = false;
		EnemyTurn = false;
		Debug.Log("PlayerWin");
		MasterAudio.StopAllOfSound("CasinoNarhan_GambleNarhanTurn");
		Object.Instantiate((BChar as BattleEnemy).MyUIObject.custom.miscObject[1], new Vector3(0f, 0f, 14f), Quaternion.identity, BattleSystem.instance.MapObject.transform);
		if (Wager > 0)
		{
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, Wager * 2));
			Wager = 0;
		}
		if (BattleSystem.instance.AllyTeam.AP < BattleSystem.instance.AllyTeam.MAXAP)
		{
			BattleSystem.instance.AllyTeam.AP = BattleSystem.instance.AllyTeam.MAXAP;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Overload = 0;
		}
		BattleSystem.instance.AllyTeam.LucyChar.Overload = 0;
		BChar.BuffAdd(GDEItemKeys.Buff_B_BlackJack_BlockDamage, BChar, hide: false, 9999);
		yield return new WaitForFixedUpdate();
		CloseUI();
		yield return new WaitForSecondsRealtime(0.2f);
		yield return TurnBackCard();
	}

	private void CloseUI()
	{
		BattleSystem.instance.MapObject.GetComponentInChildren<Animator>().SetBool("Gamble", value: false);
		BattleSystem.instance.StartCoroutine(ScoreUI.Co_SetActive(b: false));
	}

	private IEnumerator PlayerLost()
	{
		if (WinFlag == -1)
		{
			yield break;
		}
		MasterAudio.StopAllOfSound("CasinoNarhan_GambleNarhanTurn");
		WinFlag = -1;
		PlayerTurn = false;
		EnemyTurn = false;
		Debug.Log("PlayerLost");
		MasterAudio.PlaySound("CasinoNarhan_Gameover");
		AddressableLoadManager.Instantiate("Assets/GDEDatas/Particle/Enemy/Boss/Casino/DLC_NarhanBoss_Ani.prefab", AddressableLoadManager.ManageType.Character).transform.position = new Vector3(0f, 4f, 13f);
		yield return new WaitForFixedUpdate();
		yield return new WaitForSecondsRealtime(2f);
		CloseUI();
		yield return new WaitForSecondsRealtime(0.27f);
		BattleSystem.instance.StartCoroutine(TurnBackCard());
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Damage(BChar, 10, Cri: false);
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_TheDealer_1, BChar, hide: false, 9999);
		}
		if (SaveManager.Difficalty == 2)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_TheDealer_2, BChar);
		}
	}

	private IEnumerator TurnBackCard()
	{
		if (TurnBackCard_flag || DestroyBuff)
		{
			yield break;
		}
		TurnBackCard_flag = true;
		for (int num = BattleSystem.instance.AllyTeam.Skills.Count - 1; num >= 0; num--)
		{
			if (num >= 0 && num < BattleSystem.instance.AllyTeam.Skills.Count)
			{
				Skill skill = BattleSystem.instance.AllyTeam.Skills[num];
				if (SpecialCard.Contains(skill.MySkill.KeyID))
				{
					skill.Delete();
				}
				else
				{
					skill.Remove();
				}
			}
		}
		yield return new WaitForFixedUpdate();
		BattleSystem.instance.AllyTeam.Skills_Deck.Clear();
		BattleSystem.instance.AllyTeam.Skills_Deck.AddRange(SaveDeckList);
		BattleSystem.instance.AllyTeam.Skills_UsedDeck.Clear();
		BattleSystem.instance.AllyTeam.Skills_UsedDeck.AddRange(SaveUsedDeckList);
		yield return new WaitForFixedUpdate();
		int total_num = SaveList.Count;
		foreach (Skill temp in SaveList)
		{
			yield return new WaitForFixedUpdate();
			if (temp != null && !temp.Master.NullCheck())
			{
				yield return BattleSystem.instance.AllyTeam._Add(temp, NotDraw: true);
				yield return new WaitForFixedUpdate();
				total_num--;
			}
		}
		switch (WinFlag)
		{
		case 0:
			yield return new WaitForFixedUpdate();
			if (BattleSystem.instance.AllyTeam.Skills.Count < 10)
			{
				BattleSystem.instance.AllyTeam.Draw();
			}
			break;
		case 1:
		{
			for (int i = 0; i < 2; i++)
			{
				yield return new WaitForFixedUpdate();
				if (BattleSystem.instance.AllyTeam.Skills.Count < 10)
				{
					BattleSystem.instance.AllyTeam.Draw();
				}
			}
			break;
		}
		}
		if (total_num > 0)
		{
			BattleSystem.instance.AllyTeam.Draw(total_num);
		}
		SelfDestroy();
		MasterAudio.FadeBusToVolume("StoryBGM", 0f, 1f, null, willStopAfterFade: true);
		MasterAudio.FadeBusToVolume("BGM", 1f, 1f);
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (PlayerTurn)
		{
			BattleSystem.DelayInput(CheckTotalNumber());
		}
		waitTime = 0f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (PlayerTurn && !BattleSystem.instance.DelayWait && BattleSystem.instance.ActWindow.On)
		{
			waitTime += Time.deltaTime;
			if (waitTime >= 25f)
			{
				TextOut_NoDealy(0, ScriptLocalization.Chartext_Enemy_Casino.Gambleidle_0, ScriptLocalization.Chartext_Enemy_Casino.Gambleidle_1);
				waitTime = 0f;
			}
			_num++;
			if (_num > 4)
			{
				_num = 0;
				int num = 0;
				foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
				{
					if (skill.ExtendedFind(GDEItemKeys.SkillExtended_Ex_BlackJackGame) != null)
					{
						num += skill.AP;
					}
				}
				if (num != pre_ApCount)
				{
					BattleSystem.DelayInput(CheckTotalNumber());
				}
				pre_ApCount = num;
			}
		}
		if (!EnemyTurn)
		{
			return;
		}
		waitTime = 0f;
		if (!flag)
		{
			_num++;
			if (_num >= 4)
			{
				_num = 0;
				BattleSystem.DelayInput(CheckTotalNumber());
			}
		}
		else
		{
			_num = 0;
		}
	}

	public void Discard(bool Click, Skill skill, bool HandFullWaste)
	{
		if (PlayerTurn)
		{
			BattleSystem.DelayInput(CheckTotalNumber());
		}
	}

	public void PotionUse()
	{
		if (PlayerTurn)
		{
			BattleSystem.DelayInput(CheckTotalNumber());
		}
		waitTime = 0f;
	}

	public IEnumerator UsedDeckToDeck()
	{
		if (EnemyTurn)
		{
			EnemyShuffleTimes++;
		}
		yield break;
	}

	private void TextOut(int y, params string[] desc)
	{
		BattleSystem.DelayInput(Co_TextOut(y, false, desc.ToList().Random()));
	}

	private void TextOut_NoDealy(int y, params string[] desc)
	{
		BattleSystem.instance.StartCoroutine(Co_TextOut(y, true, desc.ToList().Random()));
	}

	private IEnumerator Co_TextOut(int y, bool NoWait, params string[] desc)
	{
		yield return BattleText.InstBattleText_Co(BChar, desc.ToList().Random(), targetlook: false, y, 0f, NoWait);
	}

	public void ChangeCantDraw(ref bool CantDraw)
	{
		if (EnemyTurn && EnemyShuffleTimes >= 2)
		{
			CantDraw = true;
		}
	}

	public IEnumerator AfterCantDraw(bool EmptyDraw)
	{
		if (EnemyTurn)
		{
			dummyadd_times++;
		}
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_DummyCard_Onlydefeat, FindFunctionCardMaster(), BattleSystem.instance.AllyTeam);
		int aP = RandomManager.RandomInt(BChar.GetRandomClass().Main, 1, 5);
		skill.NotCount = true;
		skill._AP = aP;
		yield return BattleSystem.instance.AllyTeam._Add(skill, NotDraw: true);
	}

	public static BattleChar FindFunctionCardMaster(BattleChar bc = null)
	{
		if (!bc.NullCheck())
		{
			return bc;
		}
		BattleChar battleChar = BattleSystem.instance.AllyTeam.Chars.Find((BattleChar i) => i.Info.KeyData == GDEItemKeys.Character_LucyC);
		if (battleChar != null && battleChar.IsDead)
		{
			if (_functionCardMaster == null)
			{
				_functionCardMaster = BattleSystem.instance.AllyTeam.AliveChars_Vanish.Random(BattleRandom.AllyBase);
			}
			if (_functionCardMaster.IsDead)
			{
				_functionCardMaster = BattleSystem.instance.AllyTeam.AliveChars_Vanish.Random(BattleRandom.AllyBase);
			}
			return _functionCardMaster;
		}
		return BattleSystem.instance.AllyTeam.LucyChar;
	}

	public void SomeOneDead(BattleChar DeadChar)
	{
		if (DeadChar.Info.Ally)
		{
			BattleSystem.DelayInputAfter(SomeOneDead_Check());
		}
	}

	private IEnumerator SomeOneDead_Check()
	{
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		if (!BattleSystem.instance.AllyTeam.Skills.Any((Skill i) => i.MySkill.KeyID == GDEItemKeys.Skill_S_BlackJack_Hit))
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_Hit, FindFunctionCardMaster(), BattleSystem.instance.AllyTeam), NotDraw: true);
		}
		if (!BattleSystem.instance.AllyTeam.Skills.Any((Skill i) => i.MySkill.KeyID == GDEItemKeys.Skill_S_BlackJack_Raise) && PlayerTurn && UsedHitNum < 2 && PlayData.TSavedata._Gold >= 500 && Wager < 1500)
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_Raise, FindFunctionCardMaster(), BattleSystem.instance.AllyTeam), NotDraw: true);
		}
		if (!BattleSystem.instance.AllyTeam.Skills.Any((Skill i) => i.MySkill.KeyID == GDEItemKeys.Skill_S_BlackJack_Stand))
		{
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_BlackJack_Stand, FindFunctionCardMaster(), BattleSystem.instance.AllyTeam), NotDraw: true);
		}
	}
}
