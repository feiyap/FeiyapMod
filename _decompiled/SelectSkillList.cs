using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SelectSkillList : UI
{
	public static List<Skill> ButtonList = new List<Skill>();

	public GameObject Align;

	public GameObject Skill;

	public GameObject Backbutton;

	public Button BackUI;

	public TextMeshProUGUI Text;

	public CanvasGroup MainCanvasGroup;

	public GameObject ViewPort;

	public GameObject HideButtonobj;

	public GameObject ShowSkillBtn;

	public GameObject HideBtn_Pad;

	public GameObject ShowSkillBtn_Pad;

	public GameObject Backbutton_Pad;

	public HorizontalLayoutGroup PadKeyLayout;

	public ScrollRect Scroll;

	[HideInInspector]
	public GameObject BeforeObj;

	public bool Hide;

	public bool IsMySkillBtn;

	public bool IsShowFace;

	private int PadIndex;

	public PadScrollView PSV;

	private PadBox _PadBox;

	public PadLayout SkillLayout = new PadLayout();

	private int frameCount;

	public static SelectSkillList NewSelectSkillList(bool back, string Desc, List<Skill> Skills, SkillButton.SkillClickDel Delegate, bool ManaView = true, bool HideButtonView = true, bool IsShowMySkill = false, bool ShowFace = true)
	{
		SelectSkillList component = UIManager.InstantiateActive(UIManager.inst.SelectSkillList).GetComponent<SelectSkillList>();
		ButtonList = Skills;
		component.IsShowFace = ShowFace;
		component.IsMySkillBtn = IsShowMySkill;
		component.DisableBack = !back;
		component.Text.text = Desc;
		component.Hide = false;
		component.Align.GetComponent<GridLayoutGroup>().enabled = false;
		if (HideButtonView && SceneManager.GetActiveScene().name == "Field")
		{
			HideButtonView = false;
		}
		if (!HideButtonView)
		{
			component.HideButtonobj.SetActive(value: false);
			component.HideBtn_Pad.SetActive(value: false);
		}
		component.BackUI = component.Backbutton.GetComponent<Button>();
		if (!back)
		{
			component.Backbutton.SetActive(value: false);
			component.Backbutton_Pad.SetActive(value: false);
		}
		ChildClear.Clear(component.Align.transform);
		SkillButton.SkillClickDel b = component.DeleteDel;
		SkillButton.SkillClickDel b2 = component.AddCollectionDel;
		List<GameObject> list = new List<GameObject>();
		foreach (Skill Skill in Skills)
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(component.Skill);
			gameObject.transform.SetParent(component.Align.transform);
			Misc.UIInit(gameObject);
			gameObject.GetComponent<SkillButtonMain>().Skillbutton.gameObject.SetActive(value: false);
			gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig.gameObject.SetActive(value: true);
			gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig.InputData(Skill, null, IsUseMain: true);
			SkillButton skillbuttonBig = gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig;
			skillbuttonBig.ClickDelegate = (SkillButton.SkillClickDel)System.Delegate.Combine(skillbuttonBig.ClickDelegate, b);
			SkillButton skillbuttonBig2 = gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig;
			skillbuttonBig2.ClickDelegate = (SkillButton.SkillClickDel)System.Delegate.Combine(skillbuttonBig2.ClickDelegate, Delegate);
			SkillButton skillbuttonBig3 = gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig;
			skillbuttonBig3.ClickDelegate = (SkillButton.SkillClickDel)System.Delegate.Combine(skillbuttonBig3.ClickDelegate, b2);
			if (gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig.GetComponent<ScrollEvent>() == null)
			{
				gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig.gameObject.AddComponent<ScrollEvent>();
			}
			gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig.GetComponent<ScrollEvent>().SR = component.Scroll;
			if (component.IsShowFace)
			{
				gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig.FaceBackPos.gameObject.SetActive(value: true);
			}
			else
			{
				gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig.FaceBackPos.gameObject.SetActive(value: false);
			}
			if (!ManaView)
			{
				gameObject.GetComponent<SkillButtonMain>().SkillbuttonBig.ManaView = false;
			}
			list.Add(gameObject);
		}
		component.PSV.MainList = list.Cast<object>().ToList();
		if (Skills.Count < 5)
		{
			component.Align.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		}
		component.PadIndex = GamepadManager.GetTargetIndex();
		component.SkillLayout.ColumnNum = 5;
		component.SkillLayout.Index = GamepadManager.LayoutMax;
		component.SkillLayout.LayoutType = typeof(SelectSkillList);
		component.SkillLayout.TargetType = typeof(SkillButton);
		component.SkillLayout.CanChangeLayout = false;
		if (Skills.Any())
		{
			Vector2 size = new Vector2(component.Align.transform.GetChild(0).GetComponent<SkillButtonMain>().SkillbuttonBig.GetComponent<RectTransform>().sizeDelta.x + 20f, component.Align.transform.GetChild(0).GetComponent<SkillButtonMain>().SkillbuttonBig.GetComponent<RectTransform>().sizeDelta.y + 25f);
			component.SkillLayout.Size = size;
			for (int i = 0; i < component.Align.transform.childCount; i++)
			{
				component.SkillLayout.Targets.Add(component.Align.transform.GetChild(i).GetComponent<SkillButtonMain>().SkillbuttonBig.GetComponent<RectTransform>());
			}
		}
		if (component.IsMySkillBtn)
		{
			component.ShowSkillBtn.SetActive(value: true);
			component.ShowSkillBtn_Pad.SetActive(value: true);
		}
		else
		{
			component.ShowSkillBtn.SetActive(value: false);
			component.ShowSkillBtn_Pad.SetActive(value: false);
		}
		component.Align.GetComponent<GridLayoutGroup>().enabled = true;
		component.GetComponent<CanvasGroup>().blocksRaycasts = true;
		component.GetComponent<CanvasGroup>().interactable = true;
		Canvas.ForceUpdateCanvases();
		return component;
	}

	private void Update()
	{
		frameCount++;
		if (frameCount >= 300)
		{
			frameCount = 0;
			if (Align.transform.childCount < 1)
			{
				Backbutton.SetActive(value: true);
			}
		}
		PadKeyLayout.enabled = !PadKeyLayout.enabled;
		if (GamepadManager.IsPad && !GamepadManager.IsCursorMode)
		{
			GamepadManager.IsLayoutMode = true;
		}
		if (GamepadManager.IsLayoutMode && !Hide && base.GetThisActive)
		{
			if (!GamepadManager.Find(SkillLayout))
			{
				GamepadManager.Add(SkillLayout);
			}
			if (GamepadManager.Get() != SkillLayout)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(SkillLayout, IndexChange: true);
			}
		}
	}

	public IEnumerator Co_Delay1(PadLayout p)
	{
		yield return new WaitForSeconds(0.25f);
		yield return new WaitUntil(() => base.gameObject.activeSelf);
		GamepadManager.IsLayoutMode = true;
		GamepadManager.Add(p, change: true);
		GamepadManager.SetTargetIndex(0);
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
		{
			HideButton();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY))
		{
			ShowMySkillList();
		}
	}

	public IEnumerator Co_Delay(PadLayout p)
	{
		GamepadManager.SetTargetIndex(0);
		yield return new WaitForSeconds(0.2f);
		GetComponent<CanvasGroup>().blocksRaycasts = true;
		GetComponent<CanvasGroup>().interactable = true;
		if (GamepadManager.IsPad)
		{
			yield return new WaitUntil(() => base.gameObject.activeInHierarchy);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.Add(p, change: true);
		}
	}

	public void AddCollectionDel(SkillButton Mybutton)
	{
		if (!SaveManager.NowData.unlockList.SkillPreView.Contains(Mybutton.Myskill.MySkill.KeyID))
		{
			SaveManager.NowData.unlockList.SkillPreView.Add(Mybutton.Myskill.MySkill.KeyID);
		}
	}

	public void DeleteDel(SkillButton Mybutton)
	{
		GamepadManager.SetTargetIndex(PadIndex);
		GamepadManager.Remove(SkillLayout);
		DisableBack = false;
		Delete();
	}

	public void CancelButton()
	{
		if (BeforeObj != null)
		{
			BeforeObj.SetActive(value: true);
		}
		ForceDelete();
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.TargetSelectCancel();
		}
	}

	public void HideButton()
	{
		if (!GamepadManager.IsPad || HideBtn_Pad.activeInHierarchy)
		{
			UIManager.inst.StartCoroutine(Co_Hide());
		}
	}

	private IEnumerator Co_Hide()
	{
		yield return null;
		ToolTipWindow.ToolTipDestroy();
		if (!Hide)
		{
			ViewPort.SetActive(value: false);
			MainCanvasGroup.blocksRaycasts = false;
			MainCanvasGroup.alpha = 0f;
			GetComponent<Image>().color = new Color(0f, 0f, 0f, 0f);
			GetComponent<Image>().raycastTarget = false;
			Hide = true;
			if (GamepadManager.IsPad)
			{
				GamepadManager.Remove(SkillLayout);
				GamepadManager.LayoutClickStop = true;
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(BattleSystem.instance.BattleLayout["SkillLayout"]);
				GamepadManager.IsLayoutMode = true;
			}
		}
		else
		{
			ViewPort.SetActive(value: true);
			MainCanvasGroup.blocksRaycasts = true;
			MainCanvasGroup.alpha = 1f;
			GetComponent<Image>().color = new Color(0f, 0f, 0f, 0.5f);
			GetComponent<Image>().raycastTarget = true;
			Hide = false;
			if (GamepadManager.IsPad)
			{
				GamepadManager.LayoutClickStop = false;
			}
		}
	}

	public void ShowMySkillList()
	{
		if (GamepadManager.IsPad && !ShowSkillBtn_Pad.activeInHierarchy)
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < UIManager.inst.CharstatUI.GetComponent<CharStatV4>().LucySkillAlign.childCount; i++)
		{
			list.Add(UIManager.inst.CharstatUI.GetComponent<CharStatV4>().LucySkillAlign.GetChild(i).GetComponent<SkillButtonMain>().Skillbutton.Myskill);
		}
		if (PlayData.BattleLucy.Skills != null)
		{
			if (PlayData.TSavedata.Party.Find((Character a) => a.KeyData == GDEItemKeys.Character_LucyC) != null)
			{
				foreach (Skill skill in PlayData.BattleLucy.Skills)
				{
					if (!(skill.MySkill.User == "LucyC") && !(skill.Master.Info.KeyData == "LucyC"))
					{
						list.Add(skill);
					}
				}
			}
			else
			{
				list.AddRange(PlayData.BattleLucy.Skills);
			}
		}
		foreach (BattleAlly battleally in PlayData.Battleallys)
		{
			list.AddRange(battleally.Skills);
		}
		SelectSkillList selectSkillList = NewSelectSkillList(back: true, ScriptLocalization.System_SkillSelect.ShowMySkill, list, null);
		selectSkillList.BeforeObj = base.gameObject;
		selectSkillList.gameObject.SetActive(value: true);
		base.gameObject.SetActive(value: false);
	}

	public override void EscTigger()
	{
		base.EscTigger();
		if (!DisableBack)
		{
			BackUI.onClick.Invoke();
		}
	}

	public override void Delete()
	{
		if (!DisableBack)
		{
			if (BeforeObj != null)
			{
				BeforeObj.SetActive(value: true);
			}
			GamepadManager.SetTargetIndex(PadIndex);
			GamepadManager.Remove(SkillLayout);
			if (GamepadManager.IsPad)
			{
				GamepadManager.IsLayoutMode = true;
			}
			GamepadManager.LayoutClickStop = false;
			base.Delete();
		}
	}

	public void ForceDelete()
	{
		GamepadManager.SetTargetIndex(PadIndex);
		GamepadManager.Remove(SkillLayout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
		}
		GamepadManager.LayoutClickStop = false;
		base.Delete();
	}
}
