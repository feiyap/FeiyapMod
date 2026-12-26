using System.Collections;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ArkUpgradeButton : MonoBehaviour, IPointerClickHandler, IEventSystemHandler
{
	public int Price;

	public bool UnLock;

	public string Key;

	public bool Hide;

	public TextMeshProUGUI NameText;

	public TextMeshProUGUI PriceText;

	public Button button;

	public Image Icon;

	public string Desc;

	public bool IsItem;

	public bool IsSkill;

	public bool LucySkill;

	public Skill Skilldata;

	public ItemBase item;

	public Animator UnlockAni;

	public GameObject OverEffect;

	private ArkUpgrade Main;

	public ScrollEvent SE;

	private void Start()
	{
	}

	private void Update()
	{
		if (SaveManager.NowData.TimeMoney >= Price)
		{
			button.interactable = true;
		}
		else
		{
			button.interactable = false;
		}
		if (UnLock)
		{
			UnlockAni.Play("Unlock");
			button.interactable = false;
		}
		PriceText.text = Price.ToString();
	}

	public void Init(GDEArkUpgradeData data, ArkUpgrade main)
	{
		Key = data.Key;
		Main = main;
		SE.SR = main.Scroll.Main;
		if (SaveManager.IsUnlock(Key))
		{
			Hide = true;
		}
		AddressableLoadManager.LoadAsyncAction(data.Icon_Path, AddressableLoadManager.ManageType.Stage, Icon);
		NameText.text = data.Name;
		Price = data.Price;
		Desc = data.Desc;
	}

	public void InitSkill(string key, ArkUpgrade main)
	{
		Key = key;
		Main = main;
		SE.SR = main.Scroll.Main;
		if (SaveManager.IsUnlock(Key))
		{
			Hide = true;
		}
		GDESkillData gDESkillData = new GDESkillData(key);
		Skill skill;
		if (gDESkillData.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
		{
			if (PlayData.Battleallys.Count == 0)
			{
				FieldSystem.PartyAdd(GDEItemKeys.Character_Azar);
			}
			NameText.text = ScriptLocalization.System_Item.PublicSkill + " : ";
			skill = Skill.TempSkill(key, PlayData.Battleallys[0], PlayData.TempBattleTeam);
			Desc = ScriptLocalization.UI_ArkUpgrade.RightClickPreview;
			Price = 1;
			Skilldata = skill;
		}
		else
		{
			if (gDESkillData.User == "LucyDraw3")
			{
				NameText.text = ScriptLocalization.System_Item.LucyDraw + " : ";
			}
			else
			{
				NameText.text = ScriptLocalization.System_Item.LucySkill + " : ";
			}
			Price = 3 + SaveManager.NowData.unlockList.UnlockItems.Count / 40;
			LucySkill = true;
			skill = (Skilldata = Skill.TempSkill(key, PlayData.BattleLucy, PlayData.BattleLucy.MyTeam));
		}
		NameText.text += Skill.TempSkill(key).MySkill.Name;
		IsSkill = true;
		item = ItemBase.GetItem(skill.MySkill);
		Icon.sprite = item.GetSprite;
	}

	public void InitItem(string key, ArkUpgrade main)
	{
		Key = key;
		Main = main;
		SE.SR = main.Scroll.Main;
		if (SaveManager.IsUnlock(Key))
		{
			Hide = true;
		}
		item = ItemBase.GetItem(key);
		IsItem = true;
		NameText.text = item.GetName;
		if (item.GetisEquip)
		{
			Price = 2 + SaveManager.NowData.unlockList.UnlockItems.Count / 40;
		}
		else if (item is Item_Passive)
		{
			Price = 3 + SaveManager.NowData.unlockList.UnlockItems.Count / 40;
		}
		Icon.sprite = item.GetSprite;
	}

	public void OnPointerEnter()
	{
		if (IsItem)
		{
			ToolTipWindow.itemTooltip(base.transform, item);
		}
		else if (IsSkill)
		{
			if (LucySkill)
			{
				ToolTipWindow.SkillToolTip(base.transform, Skilldata, PlayData.TempBattleTeam.DummyChar, 0, 1, tooltipdestroy: true, ViewSkill: false, ForceManaView: true);
			}
			else
			{
				ToolTipWindow.SkillToolTip(base.transform, Skilldata, PlayData.Battleallys[0], 0, 1, tooltipdestroy: true, ViewSkill: false, ForceManaView: true);
			}
		}
		else
		{
			ToolTipWindow.NewToolTip(base.transform, Desc, 500, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f));
		}
		if (button.interactable)
		{
			OverEffect.SetActive(value: true);
		}
	}

	public void OnPointerExit()
	{
		ToolTipWindow.ToolTipDestroy();
		if (button.interactable)
		{
			OverEffect.SetActive(value: false);
		}
	}

	public void PadClick()
	{
		if (GamepadManager.IsPad && !UnLock)
		{
			Click();
		}
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (!GamepadManager.IsPad && !UnLock)
		{
			if (eventData.button == PointerEventData.InputButton.Left)
			{
				Click();
			}
			else if (IsSkill && eventData.button == PointerEventData.InputButton.Right)
			{
				(item as Item_Skill).SkillView();
			}
		}
	}

	private IEnumerator Co_DelayClick()
	{
		yield return null;
		UnlockWindow.UnlockSimple(this);
	}

	public void Click()
	{
		if (SaveManager.NowData.TimeMoney < Price)
		{
			return;
		}
		UnLock = true;
		Main.TargetUpdate = true;
		StartCoroutine(Co_DelayClick());
		SaveManager.NowData.TimeMoney -= Price;
		if (IsSkill)
		{
			if (!SaveManager.NowData.unlockList.SkillPreView.Contains(Skilldata.MySkill.KeyID))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(Skilldata.MySkill.KeyID);
			}
		}
		else
		{
			if (item is Item_Equip && !SaveManager.NowData.unlockList.FoundEquip.Contains(item.itemkey))
			{
				SaveManager.NowData.unlockList.FoundEquip.Add(item.itemkey);
			}
			if ((item is Item_Consume || item is Item_Potions || item is Item_Scroll || item is Item_Misc) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(item.itemkey))
			{
				SaveManager.NowData.unlockList.FoundConsumable.Add(item.itemkey);
			}
			if (item is Item_Passive && !SaveManager.NowData.unlockList.FoundPassive.Contains(item.itemkey))
			{
				SaveManager.NowData.unlockList.FoundPassive.Add(item.itemkey);
			}
			if (item is Item_Active && !SaveManager.NowData.unlockList.FoundActive.Contains(item.itemkey))
			{
				SaveManager.NowData.unlockList.FoundActive.Add(item.itemkey);
			}
		}
		SaveManager.savemanager.Save();
	}
}
