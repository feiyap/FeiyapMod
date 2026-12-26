using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UnlockWindow : UI
{
	public Image unlockimage;

	public TextMeshProUGUI Text;

	public TextMeshProUGUI NameText;

	public ItemBase isitem;

	public Sprite RecordSprite;

	public RectTransform ApplyBtn;

	private static List<PadLayout> Layouts = new List<PadLayout>();

	private List<PadLayout> PrevLayout = new List<PadLayout>();

	public override void Start()
	{
		base.Start();
		PadLayout padLayout = new PadLayout
		{
			ColumnNum = 1,
			Index = GamepadManager.LayoutMax,
			TargetType = typeof(Button),
			LayoutType = typeof(UnlockWindow),
			UseBox = false,
			CanChangeLayout = false
		};
		padLayout.Targets.Add(ApplyBtn);
		PrevLayout.AddRange(GamepadManager.GetList());
		GamepadManager.ListClear();
		Layouts.Add(padLayout);
		GamepadManager.Add(padLayout);
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			GamepadManager.SetTargetIndex(0);
			GamepadManager.ChangeLayout(padLayout, IndexChange: true);
		}
	}

	private void Update()
	{
		if (GamepadManager.IsPad && Layouts.Count > 0)
		{
			if (!GamepadManager.Find(Layouts[0]))
			{
				GamepadManager.Add(Layouts[0]);
			}
			if (GamepadManager.Get() != Layouts[0])
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(Layouts[0]);
			}
		}
	}

	public override void InputKeyAction()
	{
		base.InputKeyAction();
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
		{
			Delete();
		}
	}

	public void Init(string UnlockWindowkey)
	{
		GDEUnlockWindowData gDEUnlockWindowData = new GDEUnlockWindowData(UnlockWindowkey);
		Text.text = gDEUnlockWindowData.UnlockString;
		Canvas.ForceUpdateCanvases();
		AddressableLoadManager.LoadAsyncAction(gDEUnlockWindowData.UnlockSprite_Path, AddressableLoadManager.ManageType.Stage, unlockimage);
	}

	public static void UnlockSimple(ArkUpgradeButton Button)
	{
		if (!Button.IsSkill && Button.item != null)
		{
			ItemUnlock(Button.item.itemkey, codeunlock: false);
			return;
		}
		SaveManager.NowData.unlockList.UnlockItems.Add(Button.Key);
		SaveManager.NowData.unlockList.SkillPreView.Add(Button.Key);
		UnlockWindow component = UIManager.InstantiateActive(UIManager.inst.UnlockUI).GetComponent<UnlockWindow>();
		component.Text.text = ScriptLocalization.UI.UnlockWindow_Item;
		component.gameObject.SetActive(value: false);
		component.gameObject.SetActive(value: true);
		component.unlockimage.sprite = Button.Icon.sprite;
		component.unlockimage.rectTransform.sizeDelta = new Vector2(70f, 70f);
		component.NameText.text = Button.NameText.text;
		component.NameText.gameObject.SetActive(value: true);
		component.GetComponent<RectTransform>().sizeDelta = new Vector2(600f, 420f);
	}

	public static void ItemUnlock(string Itemkey, bool codeunlock)
	{
		if (codeunlock || !SaveManager.IsUnlock(Itemkey))
		{
			if (!SaveManager.IsUnlock(Itemkey))
			{
				SaveManager.NowData.unlockList.UnlockItems.Add(Itemkey);
			}
			UnlockWindow component = UIManager.InstantiateActive(UIManager.inst.UnlockUI).GetComponent<UnlockWindow>();
			component.Text.text = ScriptLocalization.UI.UnlockWindow_Item;
			component.isitem = ItemBase.GetItem(Itemkey);
			component.unlockimage.sprite = component.isitem.GetSprite;
			component.unlockimage.rectTransform.sizeDelta = new Vector2(70f, 70f);
			if (codeunlock)
			{
				component.NameText.text = component.isitem.GetName + "\n" + ScriptLocalization.UI_SmallUI.CodeItemUnlock;
			}
			else
			{
				component.NameText.text = component.isitem.GetName;
			}
			component.NameText.gameObject.SetActive(value: true);
			component.GetComponent<RectTransform>().sizeDelta = new Vector2(600f, 450f);
		}
	}

	public static void Unlock(string UnlockWindowKey, List<string> UnlockPool, string UnlockItemKey, bool igdifficulty = false, bool character = false)
	{
		if ((SaveManager.NowData.GameOptions.Difficulty != 1 || igdifficulty) && UnlockPool.Find((string s) => s == UnlockItemKey) == null)
		{
			UnlockWindow component = UIManager.InstantiateActive(UIManager.inst.UnlockUI).GetComponent<UnlockWindow>();
			component.Init(UnlockWindowKey);
			if (character)
			{
				component.Text.text = new GDEUnlockWindowData(GDEItemKeys.UnlockWindow_Unlock_Priest).UnlockString;
			}
			else
			{
				component.Text.text = new GDEUnlockWindowData(GDEItemKeys.UnlockWindow_Unlock_Golem).UnlockString;
			}
			UnlockPool.Add(UnlockItemKey);
			SaveManager.savemanager.Save();
		}
	}

	public static void Unlock(string UnlockWindowKey, List<string> UnlockPool, string UnlockItemKey)
	{
		if (UnlockPool.Find((string s) => s == UnlockItemKey) == null)
		{
			UIManager.InstantiateActive(UIManager.inst.UnlockUI).GetComponent<UnlockWindow>().Init(UnlockWindowKey);
			UnlockPool.Add(UnlockItemKey);
			SaveManager.savemanager.Save();
		}
	}

	public static void RecordUnlock(string Itemkey, bool Community = false)
	{
		if (!SaveManager.IsUnlock(Itemkey, SaveManager.NowData.unlockList.UnlockRecord))
		{
			if (!SaveManager.IsUnlock(Itemkey, SaveManager.NowData.unlockList.UnlockRecord))
			{
				SaveManager.NowData.unlockList.UnlockRecord.Add(Itemkey);
			}
			UnlockWindow component = UIManager.InstantiateActive(UIManager.inst.UnlockUI).GetComponent<UnlockWindow>();
			component.Text.text = ScriptLocalization.UI.UnlockWindow_Record;
			component.FadeUp = true;
			component.unlockimage.sprite = component.RecordSprite;
			component.unlockimage.rectTransform.sizeDelta = new Vector2(70f, 70f);
			string LocalizeText = "";
			if (Community)
			{
				LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Post", Resources.Load<CommunityInfo>("CommunityPosts/DC1").name + "_RecordTitle"), ref LocalizeText);
			}
			else
			{
				LocalizeManager.LocalizeRecordUpdate(LocalizeManager.RecordKey("Record", Resources.Load<RecordInfo>("Records/" + Itemkey).name + "_Title"), ref LocalizeText);
			}
			component.NameText.text = LocalizeText;
			component.NameText.gameObject.SetActive(value: true);
			component.GetComponent<RectTransform>().sizeDelta = new Vector2(600f, 450f);
			if (SaveManager.NowData.unlockList.UnlockRecord.Count >= 5)
			{
				Unlock(GDEItemKeys.UnlockWindow_Unlock_SilverStein, SaveManager.NowData.unlockList.UnlockCharacter, GDEItemKeys.Character_SilverStein, igdifficulty: true, character: true);
			}
			SaveManager.savemanager.Save();
		}
	}

	public static void SpecialRuleUnlock(string ruleKey)
	{
		if (SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Find((string s) => s == ruleKey) == null)
		{
			UnlockWindow component = UIManager.InstantiateActive(UIManager.inst.UnlockUI).GetComponent<UnlockWindow>();
			GDESpecialRuleData gDESpecialRuleData = new GDESpecialRuleData(ruleKey);
			component.Text.text = ScriptLocalization.UI.UnlockWindow_SpecialRule;
			component.NameText.text = gDESpecialRuleData.Name;
			component.NameText.gameObject.SetActive(value: true);
			AddressableLoadManager.LoadAsyncAction(gDESpecialRuleData.Icon_Path, AddressableLoadManager.ManageType.Stage, component.unlockimage);
			component.unlockimage.preserveAspect = true;
			SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Add(ruleKey);
			SaveManager.savemanager.Save();
		}
	}

	public static void ChallengeUnlock()
	{
		if (!SaveManager.NowData.OpenChallenge && SaveManager.NowData.storydata.MainStoryProgress >= 4 && SaveManager.NowData.statistics.BossKills[0].KillNum >= 1)
		{
			SaveManager.NowData.OpenChallenge = true;
			UnlockWindow component = UIManager.InstantiateActive(UIManager.inst.UnlockUI).GetComponent<UnlockWindow>();
			component.Text.text = ScriptLocalization.UI.UnlockWindow_Challenge;
			component.NameText.text = ScriptLocalization.UI.UnlockWindow_ChallengeDesc;
			component.NameText.fontSize = 25f;
			component.NameText.gameObject.SetActive(value: true);
			AddressableLoadManager.LoadAsyncAction(new GDESpecialRuleData(GDEItemKeys.SpecialRule_Story_AzarSolo).Icon_Path, AddressableLoadManager.ManageType.Stage, component.unlockimage);
			component.unlockimage.preserveAspect = true;
			if (!SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Contains(GDEItemKeys.SpecialRule_SR_Solo))
			{
				SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Add(GDEItemKeys.SpecialRule_SR_Solo);
				SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Add(GDEItemKeys.SpecialRule_SR_Ones);
				SaveManager.NowData.unlockList.UnlockSpecialRuleKey.Add(GDEItemKeys.SpecialRule_SR_AllRandom);
			}
		}
	}

	public static void UnlockUseKey(string key, Sprite image, List<string> UnlockPool, string Name, string Desc)
	{
		if (UnlockPool.Find((string s) => s == key) == null)
		{
			UnlockWindow component = UIManager.InstantiateActive(UIManager.inst.UnlockUI).GetComponent<UnlockWindow>();
			component.Text.text = Name;
			component.NameText.text = Desc;
			component.NameText.gameObject.SetActive(value: true);
			component.unlockimage.sprite = image;
			component.unlockimage.SetNativeSize();
			UnlockPool.Add(key);
			Canvas.ForceUpdateCanvases();
			SaveManager.savemanager.Save();
		}
	}

	public void PointerEnter()
	{
		if (isitem != null)
		{
			ToolTipWindow.itemTooltip(unlockimage.transform, isitem);
		}
	}

	public void PointerExit()
	{
		ToolTipWindow.ToolTipDestroy();
	}

	public override void Delete()
	{
		if (Layouts.Count > 0)
		{
			GamepadManager.Remove(Layouts);
		}
		GamepadManager.ListClear();
		GamepadManager.AddRange(PrevLayout);
		GamepadManager.IsLayoutMode = false;
		base.Delete();
	}
}
