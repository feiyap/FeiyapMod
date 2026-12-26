using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;

public class EventBattle_TrialofStrength : PassiveBase, IP_TurnEnd, IP_BattleStart_UIOnBefore, IP_PlayerTurn
{
	public int TotalDamage;

	public int TargetDamage;

	public int T2Damage;

	public int T1Damage;

	private GameObject MyUI;

	private TextMeshProUGUI LeftTurnText;

	private TextMeshProUGUI TotalDamageText;

	private TextMeshProUGUI TargetDamageText;

	private GameObject PassIcon;

	private GameObject NonPassIcon;

	private List<bool> PartyAlive = new List<bool>();

	private List<int> PartyHP = new List<int>();

	public int LeftTurn;

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	private void LoadUI()
	{
		MyUI = Object.Instantiate(Resources.Load("Prefebs/TrialOfStrength") as GameObject, BattleSystem.instance.TrialAlign.transform);
		TotalDamageText = MyUI.transform.Find("TotalDamage").GetComponent<TextMeshProUGUI>();
		TargetDamageText = MyUI.transform.Find("TargetDamage").GetComponent<TextMeshProUGUI>();
		LeftTurnText = MyUI.transform.Find("TitleImage").Find("LeftTurn").GetComponent<TextMeshProUGUI>();
		PassIcon = MyUI.transform.Find("PassIcon").gameObject;
		NonPassIcon = MyUI.transform.Find("NonPassIcon").gameObject;
	}

	public void TurnEnd()
	{
		if (BattleSystem.instance.TurnNum >= 4)
		{
			BattleSystem.DelayInput(TrialEnd());
		}
	}

	public IEnumerator TrialEnd()
	{
		TotalDamageText.gameObject.SetActive(value: true);
		TotalDamageText.text = ScriptLocalization.UI_RandomEventUI_Trial_Strength.TotalDamage + TotalDamage;
		if (TotalDamage >= TargetDamage)
		{
			TotalDamageText.color = new Color(0.69f, 0.92f, 0.27f);
			PassIcon.SetActive(value: true);
		}
		else
		{
			TotalDamageText.color = new Color(0.73f, 0.094f, 0f);
			NonPassIcon.SetActive(value: true);
		}
		yield return new WaitForSecondsRealtime(1f);
		PlayDataCV_TrialofStrength customValue = PlayData.TSavedata.GetCustomValue<PlayDataCV_TrialofStrength>();
		if (customValue != null)
		{
			if (TotalDamage >= T1Damage)
			{
				InventoryManager.Reward(ItemBase.GetItem(customValue.TrialofStrangthtier1reward));
			}
			else if (TotalDamage >= T2Damage)
			{
				InventoryManager.Reward(ItemBase.GetItem(customValue.TrialofStrangthtier2reward));
			}
			else if (TotalDamage >= TargetDamage)
			{
				InventoryManager.Reward(ItemBase.GetItem(customValue.TrialofStrangthtier3reward));
			}
			PlayData.TSavedata.CustomValues.Remove(customValue);
		}
		yield return new WaitForSeconds(1f);
		BattleSystem.instance.StartCoroutine(BattleSystem.instance.StepStartEndBattle(BattleSystem.BattleEndType.ClearBattle));
	}

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		Ins.NoTutorial = true;
		BattleSystem.instance.Reward.Clear();
		BattleSystem.DelayInput(UIManager.InstantiateActiveAddressable(UIManager.inst.AR_TrialStartUI, AddressableLoadManager.ManageType.Battle).GetComponent<TrialStartUI>().Init(this));
		LeftTurn = 4;
		if (PlayData.TSavedata.StageNum == 1)
		{
			TargetDamage = 160;
			T2Damage = 190;
			T1Damage = 230;
		}
		if (PlayData.TSavedata.StageNum == 2)
		{
			TargetDamage = 250;
			T2Damage = 300;
			T1Damage = 350;
		}
		if (PlayData.TSavedata.StageNum == 3)
		{
			TargetDamage = 300;
			T2Damage = 350;
			T1Damage = 400;
		}
		if (PlayData.TSavedata.StageNum == 4)
		{
			TargetDamage = 600;
			T2Damage = 650;
			T1Damage = 700;
		}
		PartyAlive.Clear();
		foreach (Character item in PlayData.TSavedata.Party)
		{
			PartyHP.Add(item.Hp);
			PartyAlive.Add(item.Incapacitated);
		}
		foreach (BattleChar aliveChar in Ins.AllyTeam.AliveChars)
		{
			aliveChar.BuffAdd(GDEItemKeys.Buff_B_TrialofStrength_Ally, aliveChar);
		}
		LoadUI();
		FieldSystem.instance.BattleAfterDelegate = PartyStatusReset;
		TargetDamageText.text = ScriptLocalization.UI_RandomEventUI_Trial_Strength.TargetDamage + TargetDamage;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 1 && BattleSystem.instance.EnemyTeam.AliveChars.Count >= 2)
		{
			BattleChar battleChar = BattleSystem.instance.EnemyTeam.AliveChars.Random(BattleRandom.Main);
			battleChar.BuffAdd(GDEItemKeys.Buff_B_TrialofStrength_TauntEnemy, battleChar);
			battleChar.BuffAdd(GDEItemKeys.Buff_B_EnemyTaunt, battleChar);
		}
		if (LeftTurn == 4 || LeftTurn == 3)
		{
			LeftTurnText.color = new Color(0.44f, 0.11f, 0.06f);
		}
		if (LeftTurn == 2)
		{
			LeftTurnText.color = new Color(0.64f, 0.17f, 0.1f);
		}
		if (LeftTurn == 1)
		{
			LeftTurnText.color = new Color(0.93f, 0.16f, 0.04f);
		}
		if (LeftTurn == 0)
		{
			LeftTurnText.color = new Color(0.93f, 0.16f, 0.04f);
		}
		LeftTurnText.GetComponent<Animator>().Rebind();
		LeftTurnText.GetComponent<Animator>().Play("Change");
		LeftTurnText.text = LeftTurn.ToString();
		LeftTurn--;
	}

	public void PartyStatusReset()
	{
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			PlayData.TSavedata.Party[i].Incapacitated = PartyAlive[i];
			if (PlayData.TSavedata.Party[i].Hp < PartyHP[i])
			{
				PlayData.TSavedata.Party[i].Hp = PartyHP[i];
			}
		}
	}
}
