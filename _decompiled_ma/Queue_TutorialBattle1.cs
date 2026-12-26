using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using UnityEngine;

public class Queue_TutorialBattle1 : PassiveBase, IP_PlayerTurn, IP_SkillUse_PlayerTeam_SkillExOnly, IP_PlayerTurn_EnemyAfter, IP_SkillUse_User, IP_BattleStart_UIOnBefore, IP_WaitButton, IP_TurnEndButtonEnemy
{
	public int Step;

	public int TutoDialogue;

	public int Fasthealflag;

	public int Tuto18flag;

	public TutorialBattleUI TBU;

	private bool IsEnd;

	public bool exchangeflag;

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			SaveManager.NowData.GameOptions.Difficulty = 0;
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_DefultSkill_0, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_DefultSkill_0, BattleSystem.instance.AllyTeam.AliveChars[1], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_DefultSkill_0, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam), NotDraw: true);
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_DefultSkill_1, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam);
			skill.ExtendedAdd_Battle(new TutorialFastheal());
			Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_DefultSkill_1, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam);
			skill2.ExtendedAdd_Battle(new TutorialFastheal());
			BattleSystem.instance.AllyTeam.Skills_Deck.Add(skill);
			BattleSystem.instance.AllyTeam.Skills_Deck.Add(skill2);
			BattleSystem.instance.Battledialogue.DialoguePlay(0);
			BattleSystem.DelayInputAfter(Tuto_1());
		}
		if (BattleSystem.instance.TurnNum == 2)
		{
			BattleSystem.instance.CantTurnEnd = true;
			Step = 1;
			BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, Skill.TempSkill(GDEItemKeys.Skill_S_LucyD_0, BattleSystem.instance.AllyTeam.LucyChar));
			BattleSystem.DelayInputAfter(TutoPlay(3));
		}
		if (BattleSystem.instance.TurnNum == 3)
		{
			BattleSystem.instance.CantTurnEnd = true;
		}
		if (BattleSystem.instance.TurnNum == 4)
		{
			Fasthealflag = 0;
			BattleSystem.instance.CantTurnEnd = true;
			foreach (BattleAlly ally in BattleSystem.instance.AllyList)
			{
				ally.MyBasicSkill.buttonData.ExtendedAdd(new SkillExtended_CantUse());
			}
			BattleSystem.DelayInput(NewEnemy());
			BattleSystem.DelayInput(DelSkill());
			BattleSystem.DelayInput(Get4TurnSkill());
		}
		if (BattleSystem.instance.TurnNum == 5)
		{
			BattleSystem.instance.CantTurnEnd = true;
			BattleSystem.instance.Battledialogue.DialoguePlay(15);
			BattleSystem.DelayInput(DelSkill());
			BattleSystem.DelayInput(Get5TurnSkill());
		}
		if (BattleSystem.instance.TurnNum == 6)
		{
			BattleSystem.instance.CantTurnEnd = true;
			BattleSystem.DelayInputAfter(TutoPlay(18));
			BattleSystem.DelayInput(DelSkill());
			BattleSystem.DelayInput(Get6TurnSkill());
		}
		if (BattleSystem.instance.TurnNum == 7)
		{
			BattleSystem.instance.CantTurnEnd = true;
		}
		BattleSystem.DelayInput(TutoNumZero());
	}

	public IEnumerator Tuto_1()
	{
		BattleSystem.instance.Battledialogue.DialoguePlay(1);
		yield return new WaitForFixedUpdate();
	}

	public IEnumerator TutoPlay(int Num)
	{
		yield return new WaitForSecondsRealtime(1.5f);
		BattleSystem.instance.Battledialogue.DialoguePlay(Num);
	}

	public IEnumerator TutoNumZero()
	{
		yield return new WaitForFixedUpdate();
		TutoDialogue = 1;
	}

	public void PlayerTurn_EnemyAfter()
	{
		if (BattleSystem.instance.TurnNum == 3)
		{
			BattleSystem.DelayInputAfter(TutoPlay(11));
			BattleSystem.DelayInput(DelSkill());
			BattleSystem.DelayInput(Get3TurnSkill());
		}
		if (BattleSystem.instance.TurnNum == 4)
		{
			BattleSystem.DelayInput(TutoPlay(12));
		}
		if (BattleSystem.instance.TurnNum == 7)
		{
			BattleSystem.DelayInput(DelSkill());
			BattleSystem.DelayInput(Get7TurnSkill());
			BattleSystem.DelayInputAfter(TutoPlay(19));
			BattleSystem.instance.ActWindow.WaitButton.SetActive(value: true);
		}
	}

	public IEnumerator NewEnemy()
	{
		yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.NewEnemyAutoPos(GDEItemKeys.Enemy_TutorialSandbag_2));
	}

	public IEnumerator DelSkill()
	{
		int num;
		for (num = 0; num < BattleSystem.instance.AllyTeam.Skills.Count; num++)
		{
			BattleSystem.instance.AllyTeam.Skills[num].MyButton.Waste();
			num--;
		}
		BattleSystem.instance.AllyTeam.Skills_Deck.Clear();
		BattleSystem.instance.AllyTeam.Skills_UsedDeck.Clear();
		yield return null;
	}

	public IEnumerator Get3TurnSkill()
	{
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Recovery = aliveChar.GetStat.maxhp;
			aliveChar.HP = aliveChar.GetStat.maxhp;
		}
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Azar_3, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_MissChain_0, BattleSystem.instance.AllyTeam.AliveChars[1], BattleSystem.instance.AllyTeam), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Azar_13_OnlyTutorial, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_0, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_7, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam), NotDraw: true);
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Joey_1, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam);
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		skill.ExtendedAdd(GDEItemKeys.SkillExtended_TutorialTip1_Ex);
		BattleSystem.instance.AllyTeam.Skills_Deck.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_7, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam));
		yield return null;
	}

	public IEnumerator Get4TurnSkill()
	{
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_DefultSkill_0, BattleSystem.instance.AllyTeam.AliveChars[1], BattleSystem.instance.AllyTeam), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_2, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam), NotDraw: true);
		yield return new WaitForFixedUpdate();
		Step = 6;
		yield return null;
	}

	public IEnumerator Get5TurnSkill()
	{
		yield return new WaitForSeconds(1f);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_14, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam), NotDraw: true);
		yield return new WaitForFixedUpdate();
	}

	public IEnumerator Get7TurnSkill()
	{
		yield return new WaitForSeconds(1f);
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Heal(aliveChar, 99f, Cri: false);
		}
	}

	public IEnumerator Get6TurnSkill()
	{
		yield return new WaitForSeconds(1f);
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			aliveChar.Heal(aliveChar, 99f, Cri: false);
		}
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Azar_13_OnlyTutorial, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam);
		skill.ExtendedAdd(new Tutorial_Illusionsword());
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		BattleSystem.instance.AllyTeam.AliveChars[0].BuffAdd(GDEItemKeys.Buff_B_Pierrot_Axe_0_T, BattleSystem.instance.AllyTeam.AliveChars[0], hide: false, 300);
	}

	public IEnumerator GetfasthealSkill()
	{
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Joey_3, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_0, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
		yield return new WaitForFixedUpdate();
		Step = 7;
		yield return null;
	}

	public IEnumerator GetHealingGuageHealskill()
	{
		yield return new WaitForSeconds(1f);
		BattleSystem.instance.AllyTeam.AliveChars[0].HP = 5;
		BattleSystem.instance.AllyTeam.AliveChars[0].Recovery = BattleSystem.instance.AllyTeam.AliveChars[0].GetStat.maxhp;
		BattleSystem.instance.AllyTeam.AliveChars[1].HP = 5;
		BattleSystem.instance.AllyTeam.AliveChars[1].Recovery = 5;
		BattleSystem.instance.AllyTeam.AliveChars[2].Recovery = BattleSystem.instance.AllyTeam.AliveChars[2].GetStat.maxhp;
		BattleSystem.instance.AllyTeam.AliveChars[2].HP = BattleSystem.instance.AllyTeam.AliveChars[2].GetStat.maxhp;
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Public_13, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam);
		skill.ExtendedAdd(new TutorialFastheal());
		Skill skill2 = Skill.TempSkill(GDEItemKeys.Skill_S_Public_13, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam);
		skill2.ExtendedAdd(new TutorialFastheal());
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(skill2, NotDraw: true);
		BattleSystem.DelayInputAfter(Step8());
		yield return null;
	}

	public IEnumerator Step8()
	{
		yield return new WaitForFixedUpdate();
		Step = 8;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (TutoDialogue == 1 && BattleSystem.instance.TurnNum == 1 && BattleSystem.instance.AllyTeam.Skills.Count == 0)
		{
			TutoDialogue = 2;
			BattleSystem.instance.CantTurnEnd = false;
			BattleSystem.instance.Battledialogue.DialoguePlay(2);
		}
		if (Step == 3 && BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.AP <= BattleSystem.instance.AllyTeam.AP) == null)
		{
			foreach (Skill skill2 in BattleSystem.instance.AllyTeam.Skills)
			{
				skill2.ExtendedAdd(GDEItemKeys.SkillExtended_TutorialCantuse_Ex);
			}
			BattleSystem.instance.Battledialogue.DialoguePlay(6);
			BattleSystem.instance.AllyTeam.AP = 2;
			Step = 4;
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_2, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_2, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_6, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_0_Tutorial, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_0_Tutorial, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_0_Tutorial, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
			BattleSystem.DelayInputAfter(TutoPlay(7));
		}
		if (Step == 4 && BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a.AP <= BattleSystem.instance.AllyTeam.AP) == null)
		{
			foreach (Skill skill3 in BattleSystem.instance.AllyTeam.Skills)
			{
				if (skill3.ExtendedFind_DataName(GDEItemKeys.SkillExtended_TutorialCantuse_Ex) == null)
				{
					skill3.ExtendedAdd(GDEItemKeys.SkillExtended_TutorialCantuse_Ex);
				}
			}
			Step = 5;
			BattleSystem.instance.Battledialogue.DialoguePlay(8);
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Public_7, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam);
			skill.ExtendedAdd(new Tutorial_Public7());
			BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
			BattleSystem.DelayInputAfter(TutoPlay(9));
			foreach (BattleAlly ally in BattleSystem.instance.AllyList)
			{
				ally.MyBasicSkill.gameObject.SetActive(value: true);
			}
			BattleSystem.instance.AllyList[2].MyBasicSkill.buttonData.ExtendedAdd(new Tutorial_Basic());
		}
		if (Step == 8 && BattleSystem.instance.AllyTeam.Skills.Count == 0)
		{
			Step = 9;
			BattleSystem.DelayInputAfter(TutoPlay(17));
			BattleSystem.instance.CantTurnEnd = false;
		}
		if (!exchangeflag && BattleSystem.instance.TurnNum == 2 && BattleSystem.instance.AllyTeam.Skills.Count >= 1 && BattleSystem.instance.AllyTeam.Skills[0].MySkill.KeyID == GDEItemKeys.Skill_S_LucyD_0)
		{
			TBU.TextAniChange("TutorialText_Default");
			TBU.AniChange("Tutorial_Off");
			exchangeflag = true;
		}
		if (BattleSystem.instance.TurnNum >= 4)
		{
			BattleSystem.instance.AllyTeam.DiscardCount = 0;
		}
		if (BattleSystem.instance.TurnNum == 6 && Tuto18flag == 1 && BattleSystem.instance.AllyTeam.Skills.Count == 0)
		{
			BattleSystem.instance.CantTurnEnd = false;
			Tuto18flag = 2;
			BattleSystem.DelayInputAfter(TutoPlay(22));
		}
		if (GamepadManager.IsPad && UIManager.inst != null)
		{
			if (!UIManager.GetIsdialogue && !IsEnd)
			{
				GamepadManager.IsLayoutMode = true;
			}
			else
			{
				GamepadManager.IsLayoutMode = false;
			}
		}
	}

	public void SkillUsePlayer_SkillEx(Skill SkillD, List<BattleChar> Targets)
	{
		if (Step == 1 && SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_DefultSkill_1)
		{
			foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
			{
				skill.ExtendedAdd(GDEItemKeys.SkillExtended_TutorialCantuse_Ex);
			}
			Step = 2;
			BattleSystem.DelayInputAfter(TutoPlay(4));
			BattleSystem.instance.ActWindow.TrashButton.SetActive(value: true);
		}
		if (Step == 2 && SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_LucyD_0)
		{
			BattleSystem.DelayInput(TutoPlay(5));
			BattleSystem.DelayInput(TutoPlay5Before());
		}
		if (SkillD.MySkill.KeyID == GDEItemKeys.Skill_S_Joey_3)
		{
			BattleSystem.DelayInput(TutoPlay(14));
			BattleSystem.instance.CantTurnEnd = false;
		}
		if (BattleSystem.instance.TurnNum == 3)
		{
			BattleSystem.instance.CantTurnEnd = false;
		}
	}

	public IEnumerator TutoPlay5Before()
	{
		yield return new WaitForSecondsRealtime(0.5f);
		BattleSystem.instance.AllyTeam.AP++;
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_1, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_3, BattleSystem.instance.AllyTeam.AliveChars[0], BattleSystem.instance.AllyTeam), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_1, BattleSystem.instance.AllyTeam.AliveChars[1], BattleSystem.instance.AllyTeam), NotDraw: true);
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Public_26, BattleSystem.instance.AllyTeam.AliveChars[2], BattleSystem.instance.AllyTeam), NotDraw: true);
		yield return new WaitForSecondsRealtime(0.5f);
		Step = 3;
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
	}

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		MasterAudio.PlaySound("04 Hope for Existence (Boss intro)");
		foreach (BattleAlly ally in Ins.AllyList)
		{
			ally.MyBasicSkill.gameObject.SetActive(value: false);
		}
		Ins.CantTurnEnd = true;
		Ins.ActWindow.TrashButton.SetActive(value: false);
		Ins.ActWindow.WaitButton.SetActive(value: false);
		UIManager.inst.PartyInven.gameObject.SetActive(value: false);
		Object.Instantiate(Resources.Load("BattleEnemy/PhoenixTuto"));
		TBU = Ins.Battledialogue.GetComponent<TutorialBattleUI>();
	}

	public void UseWaitButton()
	{
		if (BattleSystem.instance.TurnNum == 7)
		{
			TBU.TextAniChange("TutorialText_Default");
			TBU.AniChange("Tutorial_Off");
			BattleSystem.instance.StartCoroutine(BattleendStart());
			IsEnd = true;
		}
	}

	public IEnumerator BattleendStart()
	{
		yield return new WaitForSecondsRealtime(2f);
		BattleSystem.DelayInputAfter(TutoPlay(20));
		BattleSystem.DelayInputAfter(Battleend());
	}

	public IEnumerator Battleend()
	{
		yield return new WaitForSecondsRealtime(2f);
		yield return UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_Out(0.5f));
		yield return new WaitForSecondsRealtime(2f);
		BattleSystem.instance.BattleEnd();
		PlayData.TSavedata.Party.Clear();
	}

	public void TurnEndButtonEnemy()
	{
		TBU.TextAniChange("TutorialText_Default");
		TBU.AniChange("Tutorial_Off");
	}
}
