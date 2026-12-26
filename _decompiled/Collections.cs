using System;
using System.Collections.Generic;
using DG.Tweening;
using DarkTonic.MasterAudio;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Collections : UI
{
	public RectTransform SelectPos;

	public Sprite HighlightSprite;

	public Sprite Non_HighlightSprite;

	public List<RectTransform> CategoryTransform;

	public List<Image> CategorySelectEffect;

	public List<TextMeshProUGUI> CategoryText;

	public List<GameObject> CategoryWindow;

	public List<GameObject> WindowFlipKey;

	private PlayerStop playerStop;

	private int selectNum;

	public CharacterCollection cc;

	public SKillCollection sc;

	public bool IsOnce;

	public Action DeleteAction;

	private static float scroll;

	public TextMeshProUGUI ESCText;

	public GameObject FlipKeyObj;

	private List<PadLayout> PrevLayouts = new List<PadLayout>();

	private bool LayoutFlag;

	public static float Scroll => scroll;

	private new void Start()
	{
		PrevLayouts.AddRange(GamepadManager.GetList());
		GamepadManager.GetList().Clear();
		LayoutFlag = GamepadManager.IsLayoutMode;
		SelectCategory(0);
		foreach (GameObject item in CategoryWindow)
		{
			item.GetComponent<CollectionBase>().Main = this;
		}
	}

	private void Update()
	{
		scroll = Input.GetAxis("Mouse ScrollWheel");
		bool active = !GamepadManager.IsPad || selectNum != 0;
		if (selectNum == 0)
		{
			if (CategoryWindow[0].GetComponent<CharacterCollection>().isInfoOpen)
			{
				active = true;
				ESCText.text = ScriptLocalization.UI_Collections.Back;
			}
			else
			{
				ESCText.text = ScriptLocalization.UI_Field_Object.Leave;
			}
		}
		FlipKeyObj.SetActive(active);
		if (selectNum == 3)
		{
			if (CategoryWindow[3].GetComponent<MonsterCollection>().isInfoOpen)
			{
				ESCText.text = ScriptLocalization.UI_Collections.Back;
			}
			else
			{
				ESCText.text = ScriptLocalization.UI_Field_Object.Leave;
			}
		}
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.Tab) && UIManager.NowActiveUI == this && !Misc.NullCheck(UIManager.NowActiveUI) && !UIManager.NowActiveUI.DisableBack)
			{
				UIManager.BackButton();
			}
		}
		else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[8]) && UIManager.NowActiveUI == this && !Misc.NullCheck(UIManager.NowActiveUI) && !UIManager.NowActiveUI.DisableBack)
		{
			UIManager.BackButton();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY) && !Misc.NullCheck(UIManager.NowActiveUI) && !UIManager.NowActiveUI.DisableBack)
		{
			GamepadManager.LayoutStop = false;
			GamepadManager.GetList().Clear();
			GamepadManager.GetList().AddRange(PrevLayouts);
			GamepadManager.RefreshList();
			GamepadManager.IsLayoutMode = LayoutFlag;
			DeleteAction?.Invoke();
			UnityEngine.Object.Destroy(base.gameObject.GetComponent<PlayerStop>());
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			if ((selectNum == 0 && CategoryWindow[0].GetComponent<CharacterCollection>().isIllustOpen) || (selectNum == 1 && CategoryWindow[1].GetComponent<SKillCollection>().SkillViewObj != null && CategoryWindow[1].GetComponent<SKillCollection>().SkillViewObj.gameObject.activeSelf))
			{
				return;
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_LB_KEY))
			{
				CategoryFlipLeft();
			}
			if (Input.GetKeyDown(GamepadManager.XBOX_RB_KEY))
			{
				CategoryFlipRight();
			}
			foreach (GameObject item in WindowFlipKey)
			{
				item.SetActive(GamepadManager.IsPad);
			}
			if (GamepadManager.IsPad && !GamepadManager.IsCursorMode)
			{
				GamepadManager.IsLayoutMode = true;
			}
			else
			{
				GamepadManager.IsLayoutMode = false;
			}
		}
	}

	public void Init()
	{
		Resources.UnloadUnusedAssets();
		GC.Collect();
		playerStop = base.gameObject.AddComponent<PlayerStop>();
	}

	private void ChangeSelect(int n)
	{
		SelectPos.SetParent(CategoryTransform[n].GetComponent<RectTransform>());
		SelectPos.GetComponent<RectTransform>().DOAnchorPos(new Vector3(0f, -33.4f, 0f), 0.1f);
		foreach (RectTransform item in CategoryTransform)
		{
			item.GetComponent<CanvasGroup>().alpha = 0.5f;
		}
		foreach (Image item2 in CategorySelectEffect)
		{
			item2.color = new Color(1f, 1f, 1f, 0f);
		}
		foreach (TextMeshProUGUI item3 in CategoryText)
		{
			item3.fontStyle = FontStyles.Normal;
		}
		CategoryTransform[n].GetComponent<CanvasGroup>().alpha = 1f;
		CategorySelectEffect[n].color = new Color(1f, 1f, 1f, 1f);
		CategoryText[n].fontStyle = FontStyles.Bold;
	}

	private void ChangeMouseEnter(int n)
	{
		for (int i = 0; i < CategoryTransform.Count; i++)
		{
			if (selectNum != i)
			{
				CategoryTransform[i].GetComponent<CanvasGroup>().alpha = 0.5f;
			}
		}
		for (int j = 0; j < CategorySelectEffect.Count; j++)
		{
			if (selectNum != j)
			{
				CategorySelectEffect[j].color = new Color(1f, 1f, 1f, 0f);
			}
		}
		if (selectNum != n)
		{
			CategoryTransform[n].GetComponent<CanvasGroup>().alpha = 1f;
			CategorySelectEffect[n].color = new Color(1f, 1f, 1f, 0.5f);
		}
	}

	public void MouseExitCategory(int num)
	{
		for (int i = 0; i < CategoryTransform.Count; i++)
		{
			if (selectNum != i)
			{
				CategoryTransform[i].GetComponent<CanvasGroup>().alpha = 0.5f;
			}
		}
		for (int j = 0; j < CategorySelectEffect.Count; j++)
		{
			if (selectNum != j)
			{
				CategorySelectEffect[j].color = new Color(1f, 1f, 1f, 0f);
			}
		}
	}

	public void MouseOverCategory(int num)
	{
		ChangeMouseEnter(num);
	}

	public void SelectCategory(int num)
	{
		if ((num == 0 && selectNum == 0) || (num == 1 && selectNum == 1) || (num == 2 && selectNum == 2) || (num == 3 && selectNum == 3) || (num == 4 && selectNum == 4))
		{
			return;
		}
		ToolTipWindow.ToolTipDestroy();
		ChangeSelect(num);
		MasterAudio.PlaySound("SE_ClickButton");
		if (num == 0 && selectNum != 0)
		{
			if (CategoryWindow[0].GetComponent<CharacterCollection>().isInfoOpen)
			{
				CategoryWindow[0].GetComponent<CharacterCollection>().CharacterInfoOff();
				ToolTipWindow.ToolTipDestroy();
			}
			CategoryWindow[0].GetComponent<CharacterCollection>().InitPage(0);
			selectNum = num;
		}
		if (num == 1 && selectNum != 1)
		{
			CategoryWindow[1].GetComponent<SKillCollection>().ShowImageMouseClick(0);
			CategoryWindow[1].GetComponent<SKillCollection>().ChangeCharacterKey("Hein");
			CategoryWindow[1].GetComponent<SKillCollection>().PadIndex_Char = 0;
			selectNum = num;
		}
		if (num == 2 && selectNum != 2)
		{
			CategoryWindow[2].GetComponent<ItemCollection>().EquipMouseClick();
			CategoryWindow[2].GetComponent<ItemCollection>().InitEquipPage(0);
			selectNum = num;
		}
		if (num == 3 && selectNum != 3)
		{
			if (CategoryWindow[3].GetComponent<MonsterCollection>().isInfoOpen)
			{
				CategoryWindow[3].GetComponent<MonsterCollection>().MonsterInfoOff();
			}
			CategoryWindow[3].GetComponent<MonsterCollection>().S1MouseClick();
			CategoryWindow[3].GetComponent<MonsterCollection>().InitPageNum(0);
			selectNum = num;
		}
		GamepadManager.SetTargetIndex(0);
		GamepadManager.LayoutStop = false;
		foreach (GameObject item in CategoryWindow)
		{
			if (item.GetComponent<CollectionBase>().Layouts.Count > 0)
			{
				foreach (string key in item.GetComponent<CollectionBase>().Layouts.Keys)
				{
					GamepadManager.RemoveOne(item.GetComponent<CollectionBase>().Layouts[key]);
				}
			}
			item.SetActive(value: false);
		}
		GamepadManager.RefreshList();
		CategoryWindow[num].SetActive(value: true);
		bool flag = false;
		if (GamepadManager.IsLayoutMode)
		{
			GamepadManager.IsLayoutMode = false;
			flag = true;
		}
		foreach (string key2 in CategoryWindow[num].GetComponent<CollectionBase>().Layouts.Keys)
		{
			GamepadManager.Add(CategoryWindow[num].GetComponent<CollectionBase>().Layouts[key2]);
		}
		if (!flag)
		{
			return;
		}
		GamepadManager.IsLayoutMode = true;
		PadLayout p = null;
		using (Dictionary<string, PadLayout>.KeyCollection.Enumerator enumerator2 = CategoryWindow[num].GetComponent<CollectionBase>().Layouts.Keys.GetEnumerator())
		{
			if (enumerator2.MoveNext())
			{
				string current4 = enumerator2.Current;
				p = CategoryWindow[num].GetComponent<CollectionBase>().Layouts[current4];
			}
		}
		GamepadManager.ChangeLayout(p, IndexChange: true);
	}

	public override void OnDestroy()
	{
		base.OnDestroy();
		GamepadManager.LayoutStop = false;
	}

	public void ESC()
	{
		MasterAudio.PlaySound("SE_ClickButton");
		if (IsOnce)
		{
			GamepadManager.LayoutStop = false;
			GamepadManager.GetList().Clear();
			GamepadManager.GetList().AddRange(PrevLayouts);
			GamepadManager.RefreshList();
			DeleteAction?.Invoke();
			UnityEngine.Object.Destroy(base.gameObject.GetComponent<PlayerStop>());
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else if (cc.isIllustOpen)
		{
			cc.IllustViewOff();
		}
		else if (cc.PassiveOn)
		{
			cc.PPreview.OnPointerExit(null);
		}
		else if (cc.isInfoOpen)
		{
			CategoryWindow[0].GetComponent<CharacterCollection>().CharacterInfoOff();
			ToolTipWindow.ToolTipDestroy();
		}
		else if (CategoryWindow[3].GetComponent<MonsterCollection>().isInfoOpen)
		{
			CategoryWindow[3].GetComponent<MonsterCollection>().MonsterInfoOff();
			ToolTipWindow.ToolTipDestroy();
		}
		else if (CategoryWindow[1].GetComponent<SKillCollection>().SkillViewObj != null && CategoryWindow[1].GetComponent<SKillCollection>().SkillViewObj.gameObject.activeSelf)
		{
			CategoryWindow[1].GetComponent<SKillCollection>().SkillViewObj.gameObject.SetActive(value: false);
		}
		else if (selectNum == 1 && CategoryWindow[1].GetComponent<SKillCollection>().CantDestroy)
		{
			CategoryWindow[1].GetComponent<SKillCollection>().ChangeToCharLayout();
		}
		else if (selectNum == 2 && CategoryWindow[2].GetComponent<ItemCollection>().CantDestroy)
		{
			CategoryWindow[2].GetComponent<ItemCollection>().ChangeToCategoryLayout();
		}
		else if (selectNum == 3 && CategoryWindow[3].GetComponent<MonsterCollection>().CantDestroy)
		{
			CategoryWindow[3].GetComponent<MonsterCollection>().ChangeToCategoryLayout();
		}
		else
		{
			GamepadManager.GetList().Clear();
			GamepadManager.GetList().AddRange(PrevLayouts);
			GamepadManager.LayoutStop = false;
			GamepadManager.RefreshList();
			GamepadManager.IsLayoutMode = LayoutFlag;
			UnityEngine.Object.Destroy(base.gameObject.GetComponent<PlayerStop>());
			UnityEngine.Object.Destroy(base.gameObject);
			Resources.UnloadUnusedAssets();
			GC.Collect();
		}
	}

	public override void SelfDestroy()
	{
		ESC();
	}

	public override void Delete()
	{
		ESC();
	}

	private void CategoryFlipLeft()
	{
		int num = selectNum - 1;
		if (num < 0)
		{
			num = 3;
		}
		SelectCategory(num);
	}

	private void CategoryFlipRight()
	{
		int num = selectNum + 1;
		if (num > 3)
		{
			num = 0;
		}
		SelectCategory(num);
	}
}
