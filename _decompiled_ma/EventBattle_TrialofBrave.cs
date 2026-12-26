using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class EventBattle_TrialofBrave : PassiveBase, IP_BattleStart_UIOnBefore, IP_PlayerTurn, IP_TurnEnd
{
	public int LeftTurn;

	private TextMeshProUGUI LeftTurnText;

	private GameObject MyUI;

	private List<bool> PartyAlive = new List<bool>();

	private List<int> PartyHP = new List<int>();

	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void BattleStartUIOnBefore(BattleSystem Ins)
	{
		Ins.NoTutorial = true;
		BattleSystem.instance.Reward.Clear();
		BattleSystem.DelayInput(UIManager.InstantiateActiveAddressable(UIManager.inst.AR_TrialStartUI, AddressableLoadManager.ManageType.Battle).GetComponent<TrialStartUI>().Init(this));
		LeftTurn = 5;
		PartyAlive.Clear();
		PartyHP.Clear();
		foreach (Character item in PlayData.TSavedata.Party)
		{
			PartyAlive.Add(item.Incapacitated);
			PartyHP.Add(item.Hp);
		}
		LoadUI();
		FieldSystem.instance.BattleAfterDelegate = PartyStatusReset;
	}

	private void LoadUI()
	{
		MyUI = Object.Instantiate(Resources.Load("Prefebs/TrialofBrave") as GameObject, BattleSystem.instance.TrialAlign.transform);
		LeftTurnText = MyUI.transform.Find("TitleImage").Find("LeftTurn").GetComponent<TextMeshProUGUI>();
	}

	public void Turn()
	{
		if (LeftTurn == 5 || LeftTurn == 4 || LeftTurn == 3)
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
	}

	public IEnumerator TrialEnd(bool alive = false)
	{
		yield return new WaitForSecondsRealtime(1f);
		if (alive)
		{
			PlayDataCV_TrialofBrave customValue = PlayData.TSavedata.GetCustomValue<PlayDataCV_TrialofBrave>();
			if (customValue != null)
			{
				string text = "";
				int count = BattleSystem.instance.AllyTeam.AliveChars_Vanish.Count;
				foreach (BattleChar item in BattleSystem.instance.AllyTeam.AliveChars_Vanish)
				{
					foreach (Buff buff in item.Buffs)
					{
						if (buff.BuffData.Debuff)
						{
							item.BuffRemove(buff.BuffData.Key, ForceRemove: true);
						}
					}
				}
				if (PlayData.TSavedata.StageNum >= 3)
				{
					switch (count)
					{
					case 1:
					case 2:
						text = customValue.TrialofBravetier3reward;
						break;
					case 3:
						text = customValue.TrialofBravetier2reward;
						break;
					case 4:
						text = customValue.TrialofBravetier1reward;
						break;
					}
				}
				else
				{
					switch (count)
					{
					case 1:
						text = customValue.TrialofBravetier3reward;
						break;
					case 2:
						text = customValue.TrialofBravetier2reward;
						break;
					case 3:
						text = customValue.TrialofBravetier1reward;
						break;
					}
				}
				if (!string.IsNullOrEmpty(text))
				{
					InventoryManager.Reward(ItemBase.GetItem(text));
				}
			}
		}
		yield return new WaitForSeconds(1f);
		BattleSystem.instance.StartCoroutine(BattleSystem.instance.StepStartEndBattle(BattleSystem.BattleEndType.ClearBattle));
	}

	public void TurnEnd()
	{
		LeftTurn--;
		if (LeftTurn <= 0)
		{
			BattleSystem.DelayInput(TrialEnd(alive: true));
		}
	}

	public void PartyStatusReset()
	{
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			PlayData.TSavedata.Party[i].Incapacitated = PartyAlive[i];
			PlayData.TSavedata.Party[i].Hp = PartyHP[i];
		}
	}
}
