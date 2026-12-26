using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;

public class ArkUpgrade : UI
{
	public Transform UpgradeList;

	public GameObject UpgradeButton;

	public GameObject Line;

	[HideInInspector]
	public List<ArkUpgradeButton> ArkButtons = new List<ArkUpgradeButton>();

	[HideInInspector]
	public List<ArkUpgradeButton> SkillButtons = new List<ArkUpgradeButton>();

	[HideInInspector]
	public List<ArkUpgradeButton> ItemButtons = new List<ArkUpgradeButton>();

	private PadLayout layout;

	[HideInInspector]
	public bool TargetUpdate;

	public PadScrollView Scroll;

	public GameObject SoldOutImage;

	public CanvasGroup Group;

	private List<RectTransform> ButtonRt
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (ArkUpgradeButton arkButton in ArkButtons)
			{
				if (!arkButton.UnLock)
				{
					list.Add(arkButton.GetComponent<RectTransform>());
				}
			}
			foreach (ArkUpgradeButton itemButton in ItemButtons)
			{
				if (!itemButton.UnLock)
				{
					list.Add(itemButton.GetComponent<RectTransform>());
				}
			}
			foreach (ArkUpgradeButton skillButton in SkillButtons)
			{
				if (!skillButton.UnLock)
				{
					list.Add(skillButton.GetComponent<RectTransform>());
				}
			}
			Scroll.MainList = list.Cast<object>().ToList();
			return list;
		}
	}

	private new void Start()
	{
		Group.DOFade(1f, 0.5f);
	}

	private void Update()
	{
		if (TargetUpdate)
		{
			TargetUpdate = false;
			if (layout != null)
			{
				layout.Targets = ButtonRt;
			}
			bool value = false;
			for (int i = 0; i < UpgradeList.childCount; i++)
			{
				if (!(UpgradeList.GetChild(i).GetComponent<ArkUpgradeButton>() == null) && !UpgradeList.GetChild(i).GetComponent<ArkUpgradeButton>().UnLock)
				{
					value = true;
					break;
				}
			}
			SaveManager.NowData.TalkMarkFlag[3] = value;
		}
		if (!GamepadManager.IsPad)
		{
			return;
		}
		if (GamepadManager.Find(layout) && GamepadManager.Get() != layout)
		{
			GamepadManager.SetTargetIndex(0);
			GamepadManager.IsLayoutMode = true;
			GamepadManager.ChangeLayout(layout, IndexChange: true);
		}
		if (GamepadManager.GetTarget() != null && GamepadManager.GetTarget().GetComponent<ArkUpgradeButton>() != null)
		{
			if (GamepadManager.GetTarget().GetComponent<ArkUpgradeButton>().Price > SaveManager.NowData.TimeMoney)
			{
				layout.UseBox = true;
			}
			else
			{
				layout.UseBox = false;
			}
		}
	}

	public override void Delete()
	{
		GamepadManager.Remove(layout);
		GamepadManager.IsLayoutMode = false;
		Group.DOFade(0f, 0.5f).OnComplete(delegate
		{
			base.Delete();
		});
	}

	public void Init()
	{
		ChildClear.Clear(UpgradeList);
		InstButton(GDEItemKeys.ArkUpgrade_Neckless1);
		if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_Neckless1))
		{
			InstButton(GDEItemKeys.ArkUpgrade_Neckless2);
			InstButton(GDEItemKeys.ArkUpgrade_Reroll);
		}
		if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_Neckless2) && !SaveManager.savemanager.GameplayDemoMode)
		{
			InstButton(GDEItemKeys.ArkUpgrade_Neckless3);
		}
		if (SaveManager.NowData.unlockList.UnlockCharacter.Count >= 7)
		{
			InstButton(GDEItemKeys.ArkUpgrade_RecruitSlot);
		}
		InstButton(GDEItemKeys.ArkUpgrade_StartPublicSkill);
		InstButton(GDEItemKeys.ArkUpgrade_LucyDefultSkillUpgrade);
		try
		{
			foreach (string item in SaveManager.NowData.unlockList.EquipKey)
			{
				InstButtonItem(item);
			}
			foreach (string item2 in SaveManager.NowData.unlockList.PassiveKey)
			{
				InstButtonItem(item2);
			}
			InitLine(ScriptLocalization.System.Item, ItemButtons);
			foreach (string item3 in SaveManager.NowData.unlockList.LucySkillKey)
			{
				InstButtonSkill(item3);
			}
			foreach (string item4 in SaveManager.NowData.unlockList.PublicSkillKey)
			{
				InstButtonSkill(item4);
			}
			InitLine(ScriptLocalization.System.Skill, SkillButtons);
		}
		catch
		{
			SaveManager.NowData.unlockList.EquipKey.Clear();
			SaveManager.NowData.unlockList.PassiveKey.Clear();
			SaveManager.NowData.unlockList.LucySkillKey.Clear();
			SaveManager.NowData.unlockList.PublicSkillKey.Clear();
			PlayData.ArkUnlockUpdate();
		}
		if (UpgradeList.childCount <= 0)
		{
			SoldOutImage.SetActive(value: true);
			SaveManager.NowData.TalkMarkFlag[3] = false;
			return;
		}
		layout = new PadLayout
		{
			ColumnNum = 1,
			Index = 0,
			TargetType = typeof(ArkUpgradeButton),
			LayoutType = typeof(ArkUpgrade),
			Size = new Vector2(638f, 86f),
			UseBox = false
		};
		layout.Targets = ButtonRt;
		GamepadManager.Add(layout);
		GamepadManager.SetTargetIndex(0);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
		}
		GamepadManager.ChangeLayout(layout);
	}

	public void InitLine(string Name, List<ArkUpgradeButton> Buttons)
	{
		if (Buttons.Count != 0)
		{
			GameObject gameObject = Object.Instantiate(Line, UpgradeList);
			gameObject.GetComponentInChildren<TextMeshProUGUI>().text = Name;
			gameObject.transform.SetSiblingIndex(gameObject.transform.GetSiblingIndex() - Buttons.Count);
		}
	}

	public void InstButton(string Key)
	{
		if (!SaveManager.IsUnlock(Key) && new GDEArkUpgradeData(Key).LockNum <= SaveManager.NowData.unlockList.UnlockItems.Count)
		{
			ArkUpgradeButton componentInChildren = Object.Instantiate(UpgradeButton, UpgradeList).GetComponentInChildren<ArkUpgradeButton>();
			componentInChildren.Init(new GDEArkUpgradeData(Key), this);
			ArkButtons.Add(componentInChildren);
		}
	}

	public void InstButtonSkill(string Key)
	{
		if (!SaveManager.IsUnlock(Key))
		{
			ArkUpgradeButton componentInChildren = Object.Instantiate(UpgradeButton, UpgradeList).GetComponentInChildren<ArkUpgradeButton>();
			componentInChildren.InitSkill(Key, this);
			SkillButtons.Add(componentInChildren);
		}
	}

	public void InstButtonItem(string Key)
	{
		if (!SaveManager.IsUnlock(Key))
		{
			ArkUpgradeButton componentInChildren = Object.Instantiate(UpgradeButton, UpgradeList).GetComponentInChildren<ArkUpgradeButton>();
			componentInChildren.InitItem(Key, this);
			ItemButtons.Add(componentInChildren);
		}
	}
}
