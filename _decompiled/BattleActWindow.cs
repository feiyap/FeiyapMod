using System.Collections;
using System.Collections.Generic;
using System.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BattleActWindow : MonoBehaviour
{
	public SkillWindow Window;

	public TextMeshProUGUI MP;

	public Transform ItemSkillView;

	public GameObject APObject;

	public GameObject APGroup;

	public GameObject CastingGroup;

	public TrashButton WasteButton;

	public TextMeshProUGUI DeckNum;

	public TextMeshProUGUI TrashNum;

	public Animator Ani;

	public Animator[] Crystals;

	public EnemyStatView Enemystatv;

	public SkillTargetTooltip STT;

	public GameObject TargetSelectText;

	public GameObject CountLine;

	public ScrollRect CountSkillSR;

	public PadScrollView CountSkillPSV;

	public VerticalLayoutGroup CountSkillVL;

	public GameObject SkipButton;

	public GameObject TrashButton;

	public GameObject WaitButton;

	private bool _On;

	public bool Cast;

	public WaitButton Wait;

	public TextMeshProUGUI Debug;

	public float CheckTime;

	public bool CanAnyMove;

	public Gamepad_HoldKey Pad_TurnEndKeyHold;

	public GameObject PadChangeXKey;

	public GameObject PadChangeAKey;

	public GameObject PadChangeBKey;

	public SkillWindow Skillwin;

	public bool TurnEndFlag;

	public Animator CastlistAni;

	public IEnumerator drawco;

	private int beforedecknum;

	private int BeforeTrashNum;

	private Animator CountLineAni;

	public bool On
	{
		get
		{
			if (BattleSystem.instance == null)
			{
				return false;
			}
			if (BattleSystem.instance.EnemyCheck || BattleSystem.instance.BattleEndBool || TurnEndFlag)
			{
				Ani.ResetTrigger("On");
				Ani.ResetTrigger("Off");
				Ani.SetTrigger("Off");
				WasteButton.Quit();
				return false;
			}
			return _On;
		}
		set
		{
			_On = value;
		}
	}

	public void SetPadChangeKey(string key)
	{
		PadChangeXKey.SetActive(key == "X");
		PadChangeAKey.SetActive(key == "A");
		PadChangeBKey.SetActive(key == "B");
	}

	public void SetCountSkillVL(int val)
	{
		CountSkillVL.padding.left = val;
	}

	private void Start()
	{
		DeckNum.text = BattleSystem.instance.AllyTeam.Skills_Deck.Count.ToString();
		TrashNum.text = "0";
		StartCoroutine(StopCheck());
	}

	public IEnumerator StopCheck()
	{
		CheckTime = 0f;
		while (true)
		{
			if (CheckTime >= 7f)
			{
				BattleSystem.instance.EnemyCheck = false;
				On = true;
				TurnEndFlag = false;
				CheckTime = 0f;
			}
			if (BattleSystem.instance != null && (BattleSystem.instance.DelayWait || BattleSystem.instance.Particles.Count != 0))
			{
				CheckTime = 0f;
			}
			else if (!On)
			{
				CheckTime += 0.5f;
			}
			else
			{
				CheckTime = 0f;
			}
			yield return new WaitForSecondsRealtime(0.5f);
			Debug.text = CheckTime.ToString();
		}
	}

	private void Update()
	{
		if (BattleSystem.instance == null)
		{
			return;
		}
		if (GamepadManager.IsPad)
		{
			if (!Pad_TurnEndKeyHold.gameObject.activeSelf)
			{
				Pad_TurnEndKeyHold.gameObject.SetActive(value: true);
			}
			CountSkillPSV.enabled = true;
		}
		else
		{
			if (Pad_TurnEndKeyHold.gameObject.activeSelf)
			{
				Pad_TurnEndKeyHold.gameObject.SetActive(value: false);
			}
			CountSkillPSV.enabled = false;
		}
		if (beforedecknum != BattleSystem.instance.AllyTeam.Skills_Deck.Count)
		{
			DeckNum.text = BattleSystem.instance.AllyTeam.Skills_Deck.Count.ToString();
		}
		if (BeforeTrashNum != BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count)
		{
			TrashNum.text = BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count.ToString();
		}
		beforedecknum = BattleSystem.instance.AllyTeam.Skills_Deck.Count;
		BeforeTrashNum = BattleSystem.instance.AllyTeam.Skills_UsedDeck.Count;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i].MyButton != null)
			{
				BattleSystem.instance.AllyTeam.Skills[i].MyButton.isBattleMainSkills = true;
			}
		}
		if (SaveManager.NowData.GameOptions.ViewSkillNum)
		{
			for (int j = 0; j < BattleSystem.instance.AllyTeam.Skills.Count; j++)
			{
				if (BattleSystem.instance.AllyTeam.Skills[j] != null && BattleSystem.instance.AllyTeam.Skills[j].MyButton != null && BattleSystem.instance.AllyTeam.Skills[j].MyButton.MainButton != null)
				{
					BattleSystem.instance.AllyTeam.Skills[j].MyButton.MainButton.SkillNum.gameObject.SetActive(value: true);
					if (j == 9)
					{
						BattleSystem.instance.AllyTeam.Skills[j].MyButton.MainButton.SkillNum.text = "0";
					}
					else
					{
						BattleSystem.instance.AllyTeam.Skills[j].MyButton.MainButton.SkillNum.text = (j + 1).ToString();
					}
				}
			}
		}
		else
		{
			for (int k = 0; k < BattleSystem.instance.AllyTeam.Skills.Count; k++)
			{
				if (BattleSystem.instance.AllyTeam.Skills[k] != null && BattleSystem.instance.AllyTeam.Skills[k].MyButton != null && BattleSystem.instance.AllyTeam.Skills[k].MyButton.MainButton != null)
				{
					BattleSystem.instance.AllyTeam.Skills[k].MyButton.MainButton.SkillNum.gameObject.SetActive(value: false);
				}
			}
		}
		bool value = BattleSystem.instance.CastSkills.Any((CastingSkill v) => v.CastButton != null) || BattleSystem.instance.EnemyCastSkills.Any((CastingSkill v) => v.CastButton != null);
		CastlistAni.SetBool("On", value);
		if (!BattleSystem.instance.DelayWait && On && Misc.NullCheck(UIManager.NowActiveUI))
		{
			CanAnyMove = true;
			Ani.ResetTrigger("On");
			Ani.ResetTrigger("Off");
			Ani.SetTrigger("On");
			foreach (BattleChar item in BattleSystem.instance.AllyTeam.AliveChars_Vanish)
			{
				item.UI.BasicSkillCanvas.SetBool("On", value: true);
			}
			if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
			{
				if (Input.GetKeyDown(KeyCode.Q))
				{
					BattleSystem.instance.TurnEnd();
				}
				if (Input.GetKeyDown(KeyCode.Tab))
				{
					UIManager.CharstatOpen();
				}
				for (int num = 0; num < 10; num++)
				{
					if (Input.GetKeyDown(num.ToString()))
					{
						KeySkillUse(num.ToString());
					}
				}
				if (Input.GetKeyDown(KeyCode.F1) && BattleSystem.instance.AllyList[0] != null)
				{
					BattleSystem.instance.AllyList[0].MyBasicSkill.Click();
				}
				if (Input.GetKeyDown(KeyCode.F2) && BattleSystem.instance.AllyList[1] != null)
				{
					BattleSystem.instance.AllyList[1].MyBasicSkill.Click();
				}
				if (Input.GetKeyDown(KeyCode.F3) && BattleSystem.instance.AllyList[2] != null)
				{
					BattleSystem.instance.AllyList[2].MyBasicSkill.Click();
				}
				if (Input.GetKeyDown(KeyCode.F4) && BattleSystem.instance.AllyList[3] != null)
				{
					BattleSystem.instance.AllyList[3].MyBasicSkill.Click();
				}
			}
			else
			{
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[8]))
				{
					UIManager.CharstatOpen();
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[9]))
				{
					BattleSystem.instance.TurnEnd();
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[10]) && BattleSystem.instance.AllyList[0] != null)
				{
					BattleSystem.instance.AllyList[0].MyBasicSkill.Click();
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[11]) && BattleSystem.instance.AllyList[1] != null)
				{
					BattleSystem.instance.AllyList[1].MyBasicSkill.Click();
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[12]) && BattleSystem.instance.AllyList[2] != null)
				{
					BattleSystem.instance.AllyList[2].MyBasicSkill.Click();
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[13]) && BattleSystem.instance.AllyList[3] != null)
				{
					BattleSystem.instance.AllyList[3].MyBasicSkill.Click();
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[14]))
				{
					KeySkillUse("1");
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[15]))
				{
					KeySkillUse("2");
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[16]))
				{
					KeySkillUse("3");
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[17]))
				{
					KeySkillUse("4");
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[18]))
				{
					KeySkillUse("5");
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[19]))
				{
					KeySkillUse("6");
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[20]))
				{
					KeySkillUse("7");
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[21]))
				{
					KeySkillUse("8");
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[22]))
				{
					KeySkillUse("9");
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[23]))
				{
					KeySkillUse("0");
				}
			}
			if (UIManager.inst.CharstatUI.activeSelf || GamepadManager.LayoutStop)
			{
				return;
			}
			Pad_TurnEndKeyHold.Disable = false;
			if (Pad_TurnEndKeyHold.GetHoldKeyDown())
			{
				BattleSystem.instance.TurnEnd();
				if (BattleSystem.instance.IsStatusLayout)
				{
					BattleSystem.instance.ChangeLayout();
				}
			}
			else if (Input.GetKeyUp(GamepadManager.XBOX_X_KEY))
			{
				BattleSystem.instance.ChangeLayout();
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY))
			{
				UIManager.CharstatOpen();
			}
			return;
		}
		Pad_TurnEndKeyHold.Disable = true;
		CanAnyMove = false;
		foreach (BattleChar item2 in BattleSystem.instance.AllyTeam.AliveChars_Vanish)
		{
			item2.UI.BasicSkillCanvas.SetBool("On", value: false);
		}
		Ani.ResetTrigger("On");
		Ani.ResetTrigger("Off");
		Ani.SetTrigger("Off");
		WasteButton.Quit();
		if (!BattleSystem.instance.TargetSelecting)
		{
			BattleSystem.instance.ActionAlly = null;
			BattleSystem.instance.SelectedSkill = null;
			BattleSystem.instance.UseingItem = null;
		}
		if (!Cast && !BattleSystem.instance.TargetSelecting)
		{
			ChildClear.Clear(BattleSystem.instance.ActWindow.ItemSkillView);
		}
		BattleSystem.instance.ScriptOut.WaitTimeInit();
	}

	public void KeySkillUse(string key)
	{
		if (key == "0")
		{
			key = "10";
		}
		key = (int.Parse(key) - 1).ToString();
		if (BattleSystem.instance.AllyTeam.Skills.Count < int.Parse(key) + 1)
		{
			return;
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKey(KeyCode.LeftShift) && !BattleSystem.instance.TargetSelecting)
			{
				if (BattleSystem.instance.AllyTeam.DiscardCount > 0 && BattleSystem.instance.AllyTeam.Skills[int.Parse(key)].MyButton.CanWaste)
				{
					BattleSystem.instance.AllyTeam.Skills[int.Parse(key)].MyButton.ClickWaste();
				}
			}
			else
			{
				BattleSystem.instance.AllyTeam.Skills[int.Parse(key)].MyButton.Click();
			}
		}
		else if (Input.GetKey((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[6]) && !BattleSystem.instance.TargetSelecting)
		{
			if (BattleSystem.instance.AllyTeam.DiscardCount > 0 && BattleSystem.instance.AllyTeam.Skills[int.Parse(key)].MyButton.CanWaste)
			{
				BattleSystem.instance.AllyTeam.Skills[int.Parse(key)].MyButton.ClickWaste();
			}
		}
		else
		{
			BattleSystem.instance.AllyTeam.Skills[int.Parse(key)].MyButton.Click();
		}
	}

	public void Init(BattleTeam Team)
	{
		MP.text = Team.AP.ToString();
		for (int i = 0; i < Crystals.Length; i++)
		{
			if (Team.MAXAP <= i)
			{
				Crystals[i].SetBool("Lock", value: true);
			}
			else
			{
				Crystals[i].SetBool("Lock", value: false);
			}
			if (Team.AP <= i)
			{
				Crystals[i].SetBool("On", value: false);
			}
			else
			{
				Crystals[i].SetBool("On", value: true);
			}
		}
	}

	public void CountSkillPointEnter(Skill CastPreview)
	{
		if (CastingGroup.transform.childCount == 0)
		{
			return;
		}
		CountLine.transform.SetParent(CastingGroup.transform);
		CountLine.SetActive(value: true);
		CountLine.GetComponent<Animator>().Play("SkillButton_LineDraw");
		CountLine.GetComponent<Animator>().Play("SkillButton_LineIdle");
		List<CastingSkill> list = new List<CastingSkill>();
		list.AddRange(BattleSystem.instance.CastSkills);
		CastingSkill castingSkill = new CastingSkill();
		castingSkill.skill = CastPreview;
		castingSkill._CastSpeed = castingSkill.skill.Counting;
		if (!castingSkill.skill.NotCount)
		{
			castingSkill._CastSpeed++;
		}
		list.Add(castingSkill);
		list.AddRange(BattleSystem.instance.EnemyCastSkills);
		list.AddRange(BattleSystem.instance.SaveSkill);
		list = list.OrderBy((CastingSkill x) => x.CastSpeed).ToList();
		for (int num = 0; num < list.Count; num++)
		{
			if (CastPreview == list[num].skill)
			{
				CountLine.transform.SetAsLastSibling();
				continue;
			}
			SkillButton[] componentsInChildren = CastingGroup.GetComponentsInChildren<SkillButton>();
			foreach (SkillButton skillButton in componentsInChildren)
			{
				if (list[num].CastButton != null && skillButton == list[num].CastButton)
				{
					skillButton.transform.parent.SetAsLastSibling();
					break;
				}
			}
		}
	}

	public void CountSkillPointExit()
	{
		if (CountLineAni == null)
		{
			CountLineAni = CountLine.GetComponent<Animator>();
		}
		if (CountLine.activeInHierarchy)
		{
			CountLineAni.Play("SkillButton_WasteLine");
		}
	}

	public void Draw(BattleTeam Team, bool itsdraw)
	{
		if (drawco != null)
		{
			StopCoroutine(drawco);
		}
		drawco = Window.SkillInstantiate(Team, itsdraw);
		if (base.gameObject.activeInHierarchy)
		{
			StartCoroutine(drawco);
		}
		BattleSystem.GetStatUpdate();
	}

	public void CastingWaste(CastingSkill cast)
	{
		Skill skill = cast.skill;
		SkillButton[] componentsInChildren = CastingGroup.GetComponentsInChildren<SkillButton>();
		SkillButton skillButton = null;
		SkillButton[] array = componentsInChildren;
		foreach (SkillButton skillButton2 in array)
		{
			if (skillButton2.Myskill == skill)
			{
				skillButton = skillButton2;
				break;
			}
		}
		foreach (IP_SkillCastingQuit item in cast.skill.IReturn<IP_SkillCastingQuit>())
		{
			item?.SkillCastingQuit(cast);
		}
		if (skillButton != null)
		{
			skillButton.UseWaste();
		}
		SetCountSkillVL((CastingGroup.GetComponentsInChildren<SkillButton>().Length >= 13) ? 30 : 45);
	}

	public void CastingWaste(BattleChar Character)
	{
		SkillButton[] componentsInChildren = CastingGroup.GetComponentsInChildren<SkillButton>();
		List<SkillButton> list = new List<SkillButton>();
		SkillButton[] array = componentsInChildren;
		foreach (SkillButton skillButton in array)
		{
			if (skillButton.CharData == Character)
			{
				list.Add(skillButton);
			}
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (SkillButton i2 in list)
		{
			if (!(i2 != null))
			{
				continue;
			}
			CastingSkill castingSkill = BattleSystem.instance.CastSkills.FirstOrDefault((CastingSkill x) => x.skill == i2.Myskill);
			if (castingSkill == null)
			{
				castingSkill = BattleSystem.instance.SaveSkill.FirstOrDefault((CastingSkill x) => x.skill == i2.Myskill);
			}
			if (castingSkill != null)
			{
				foreach (IP_SkillCastingQuit item in castingSkill.skill.IReturn<IP_SkillCastingQuit>())
				{
					item?.SkillCastingQuit(castingSkill);
				}
			}
			i2.UseWaste();
		}
	}
}
