using System.Collections;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ItemObject : MonoBehaviour, IBeginDragHandler, IEventSystemHandler, IDragHandler, IEndDragHandler, IDropHandler
{
	public static DragData itemBeingDragged = new DragData();

	private Canvas MyCanvas;

	public ItemBase Item;

	public Image IconImage;

	public TextMeshProUGUI StackNum;

	public _2dxFX_Shiny_Reflect ReflectEffect;

	private bool Drag;

	private Transform parentCache;

	private ItemSlot itemSlotCache;

	public GameObject Uniden;

	public GameObject TempItemAlarmObj;

	public Sprite[] SlotClass;

	private readonly Color White = Color.white;

	private readonly Color Gray = Color.gray;

	[HideInInspector]
	public RectTransform MyRect => (RectTransform)base.transform;

	public InventoryManager MyManager
	{
		get
		{
			if ((bool)MySlot)
			{
				return MySlot.MyManager;
			}
			return null;
		}
	}

	public ItemSlot MySlot => itemSlotCache;

	public bool Unchangeable => Item.UnChangeable;

	private void OnTransformParentChanged()
	{
		if (base.transform.parent == null)
		{
			parentCache = null;
			itemSlotCache = null;
			return;
		}
		if (base.transform.parent != parentCache)
		{
			parentCache = base.transform.parent;
			if (parentCache != null)
			{
				itemSlotCache = parentCache.GetComponent<ItemSlot>();
			}
			else
			{
				itemSlotCache = null;
			}
		}
		UpdateOffsets();
	}

	private void Start()
	{
		MyCanvas = Misc.FindCanvas(base.transform).GetComponent<Canvas>();
	}

	private void Update()
	{
		UpdateIcon();
		if (MySlot == null && MyManager == null && itemBeingDragged != null && itemBeingDragged.DragItemData != this && base.transform.parent.tag == "MainUICanvas")
		{
			InventoryManager.Reward(Item);
			Destroy();
		}
		if (Drag && !Input.GetMouseButton(0))
		{
			Drag = false;
			enddrag(Leftbutton: true);
		}
		if (GamepadManager.IsPad && !GamepadManager.ItemMoveOn)
		{
			enddrag(Leftbutton: true);
		}
	}

	public void UpdateOffsets()
	{
		if (MyManager != null && MyRect != null)
		{
			MyRect.offsetMin = Vector2.zero;
			MyRect.offsetMax = Vector2.zero;
		}
	}

	public void UpdateIcon()
	{
		if (Item == null)
		{
			return;
		}
		if (!GamepadManager.ItemMoveOn)
		{
			BattleSystem instance = BattleSystem.instance;
			if (MyManager == PartyInventory.InvenM)
			{
				if (instance == null && Item.FieldNonLight)
				{
					IconImage.color = Gray;
					StackNum.color = Gray;
					ReflectEffect.Light = -0.5f;
				}
				else if (instance != null && !Item.Active)
				{
					IconImage.color = Gray;
					StackNum.color = Gray;
					ReflectEffect.Light = -0.5f;
				}
				else
				{
					IconImage.color = White;
					StackNum.color = White;
					if (instance != null)
					{
						if (!ReflectEffect.enabled)
						{
							ReflectEffect.enabled = true;
						}
						ReflectEffect.Light = PartyInventory.Ins.GetRefNum;
					}
					else if (ReflectEffect.enabled)
					{
						ReflectEffect.Light = -0.5f;
						ReflectEffect.enabled = false;
					}
				}
			}
			else if (ReflectEffect != null)
			{
				Object.Destroy(ReflectEffect);
			}
		}
		if (Item is Item_Equip)
		{
			IconImage.material = null;
		}
		if (Item is Item_Active)
		{
			if (ReflectEffect != null)
			{
				ReflectEffect.enabled = false;
			}
			IconImage.material = null;
			Item_Active item_Active = Item as Item_Active;
			if (item_Active.IsCharge)
			{
				StackNum.text = item_Active.ChargeNow.ToString();
			}
			else
			{
				StackNum.text = "";
			}
		}
		else if (Item.StackCount >= 2)
		{
			StackNum.text = Item.StackCount.ToString();
		}
		else
		{
			StackNum.text = "";
		}
		if (IconImage.sprite != Item.GetSprite)
		{
			IconImage.sprite = Item.GetSprite;
		}
		if (Item.IsBattleTempItem)
		{
			TempItemAlarmObj.SetActive(value: true);
		}
		if (Item.IsIdentify)
		{
			if (Uniden.gameObject.activeInHierarchy)
			{
				Uniden.SetActive(value: false);
			}
		}
		else if (!Uniden.gameObject.activeInHierarchy)
		{
			Uniden.SetActive(value: true);
		}
	}

	public void Use()
	{
		if (FieldSystem.instance != null && FieldSystem.instance.BattleStartFlag)
		{
			return;
		}
		if (GamepadManager.IsPad)
		{
			PadUse();
			return;
		}
		if (!(MyManager is ActiveInventory) && MyManager.ItemView)
		{
			MyManager.UseScriptFunc(this);
			if (MyManager.UseScript != null)
			{
				(MyManager.UseScript as ITEM_USE).ItemUse(this);
			}
			return;
		}
		if ((Item is Item_Potions || Item is Item_Scroll) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(Item.itemkey))
		{
			SaveManager.NowData.unlockList.FoundConsumable.Add(Item.itemkey);
		}
		Item_SkillBase item_SkillBase = Item as Item_SkillBase;
		if (Input.GetMouseButtonDown(1) && Input.GetKey(KeyCode.LeftControl))
		{
			if (!(MyManager is ActiveInventory))
			{
				Item.ShiftClick();
			}
		}
		else if (Item is Item_Active && !(Item as Item_Active).Data.Special && MyManager is ActiveInventory && BattleSystem.instance != null && BattleSystem.instance.ActWindow.On)
		{
			if (item_SkillBase.SkillData != null && !(item_SkillBase.SkillData.KeyID == "null") && (Item as Item_Active).ChargeNow >= 1)
			{
				Skill skill = new Skill();
				skill.Init(item_SkillBase.SkillData, BattleSystem.instance.AllyTeam.DummyChar, BattleSystem.instance.AllyTeam);
				skill = skill.CloneSkill();
				BattleSystem.instance.ActionAlly = null;
				BattleSystem.instance.UseingItem = Item;
				BattleSystem.instance.TargetSelect(skill);
				ChildClear.Clear(BattleSystem.instance.ActWindow.ItemSkillView);
				GameObject obj = ToolTipWindow.SkillToolTip(BattleSystem.instance.ActWindow.ItemSkillView, skill, BattleSystem.instance.AllyTeam.DummyChar);
				obj.transform.SetParent(BattleSystem.instance.ActWindow.ItemSkillView);
				obj.transform.Find("Top").gameObject.SetActive(value: false);
				ToolTipWindow.ToolTip = null;
				BattleSystem.instance.ItemSelect = true;
			}
		}
		else
		{
			if (!Input.GetMouseButtonDown(1))
			{
				return;
			}
			if (Item is Item_Scroll)
			{
				PlayData.TSavedata.UseItemKeys.Add(Item.itemkey);
			}
			if (Item is Item_Active && !(Item as Item_Active).Data.Special && !(MyManager is ActiveInventory))
			{
				Item.Use();
			}
			else if (Item.Active)
			{
				if (SceneManager.GetActiveScene().name == "Battle" && BattleSystem.instance != null && !(Item is Item_Skill))
				{
					if (!BattleSystem.instance.ActWindow.On || item_SkillBase.SkillData == null || item_SkillBase.SkillData.KeyID == "null")
					{
						return;
					}
					if (SaveManager.Difficalty == 2 && Item is Item_Potions && BattleSystem.instance.AllyTeam.MaxPotionNum <= BattleSystem.instance.AllyTeam.UsedPotionNum)
					{
						EffectView.SimpleTextout(BattleSystem.instance.SkillName.transform.position, ScriptLocalization.System_Item.CantUsePotion, Localposition: true, 0.8f);
						return;
					}
					Skill skill2 = new Skill();
					skill2.Init(item_SkillBase.SkillData, BattleSystem.instance.AllyTeam.DummyChar, BattleSystem.instance.AllyTeam);
					skill2 = skill2.CloneSkill();
					if (SaveManager.Difficalty == 2 && Item is Item_Potions)
					{
						skill2.ExtendedAdd(new PotionDescEx());
					}
					BattleSystem.instance.ActionAlly = null;
					BattleSystem.instance.UseingItem = Item;
					BattleSystem.instance.TargetSelect(skill2);
					ChildClear.Clear(BattleSystem.instance.ActWindow.ItemSkillView);
					GameObject obj2 = ToolTipWindow.SkillToolTip(BattleSystem.instance.ActWindow.ItemSkillView, skill2, BattleSystem.instance.AllyTeam.DummyChar);
					obj2.transform.SetParent(BattleSystem.instance.ActWindow.ItemSkillView);
					obj2.transform.Find("Top").gameObject.SetActive(value: false);
					ToolTipWindow.ToolTip = null;
					BattleSystem.instance.ItemSelect = true;
				}
				else if (!(MyManager is ActiveInventory) && !UIManager.GetIsdialogue)
				{
					if (Item.Use())
					{
						MyManager.UseItem(MyManager, MySlot.Number);
					}
					else
					{
						FieldSystem.instance.UseingItemObject = Item;
					}
					if (Item is Item_Skill && !SaveManager.IsUnlock((Item as Item_Skill).SkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
					{
						SaveManager.NowData.unlockList.SkillPreView.Add((Item as Item_Skill).SkillData.Key);
					}
				}
			}
			else if (Item.GetisEquip && SceneManager.GetActiveScene().name != "Battle")
			{
				(Item as Item_Equip).RightClick();
			}
			else if (SceneManager.GetActiveScene().name != "Battle" && Item.itemkey == GDEItemKeys.Item_Potions_Potion_heal)
			{
				FieldSystem.instance.UseingItemObject = Item;
				Item.Use();
			}
			else if (Item is Item_Passive && UIManager.inst.ArkPartsOn)
			{
				(Item as Item_Passive).RightClick();
			}
		}
	}

	public void PadUse()
	{
		if (GamepadManager.ItemMoveOn && (Input.GetKeyDown(GamepadManager.XBOX_A_KEY) || Input.GetKeyDown(GamepadManager.XBOX_Y_KEY)))
		{
			OnDrop(null);
			GamepadManager.ItemMoveOn = false;
			GamepadManager.ItemMoveEnd();
			return;
		}
		if (!(MyManager is ActiveInventory) && MyManager.ItemView)
		{
			MyManager.UseScriptFunc(this);
			if (MyManager.UseScript != null)
			{
				(MyManager.UseScript as ITEM_USE).ItemUse(this);
			}
			return;
		}
		if ((Item is Item_Potions || Item is Item_Scroll) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(Item.itemkey))
		{
			SaveManager.NowData.unlockList.FoundConsumable.Add(Item.itemkey);
		}
		Item_SkillBase item_SkillBase = Item as Item_SkillBase;
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY) && Input.GetKey(GamepadManager.XBOX_LB_KEY))
		{
			if (!(MyManager is ActiveInventory))
			{
				Item.ShiftClick();
			}
			return;
		}
		if (Item is Item_Active && !(Item as Item_Active).Data.Special && MyManager is ActiveInventory && BattleSystem.instance != null && BattleSystem.instance.ActWindow.On)
		{
			Skill skill = new Skill();
			skill.Init(item_SkillBase.SkillData, BattleSystem.instance.AllyTeam.DummyChar, BattleSystem.instance.AllyTeam);
			skill = skill.CloneSkill();
			BattleSystem.instance.ActionAlly = null;
			BattleSystem.instance.UseingItem = Item;
			BattleSystem.instance.TargetSelect(skill);
			ChildClear.Clear(BattleSystem.instance.ActWindow.ItemSkillView);
			GameObject obj = ToolTipWindow.SkillToolTip(BattleSystem.instance.ActWindow.ItemSkillView, skill, BattleSystem.instance.AllyTeam.DummyChar);
			obj.transform.SetParent(BattleSystem.instance.ActWindow.ItemSkillView);
			obj.transform.Find("Top").gameObject.SetActive(value: false);
			ToolTipWindow.ToolTip = null;
			BattleSystem.instance.ItemSelect = true;
			return;
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_A_KEY) || Input.GetKeyDown(GamepadManager.XBOX_RSTICK_KEY))
		{
			if (GamepadManager.TypeExist(typeof(RandomEventUI), typeof(RewardInven), typeof(UI_RedHammer), typeof(UI_Midas), typeof(UI_Enchant), typeof(UI_Identify), typeof(ArkPartsUI), typeof(UI_CreateItem), typeof(CampAnvilEvent), typeof(UseNecklaceUI), typeof(BuyWindow), typeof(StoreIdentifyUI)))
			{
				GamepadManager.inst.ItemSelectDel?.Invoke(Item);
				return;
			}
			if (Item is Item_Scroll)
			{
				PlayData.TSavedata.UseItemKeys.Add(Item.itemkey);
			}
			if (Item is Item_Active && !(Item as Item_Active).Data.Special && !(MyManager is ActiveInventory))
			{
				Item.Use();
			}
			else if (Item.Active)
			{
				if (SceneManager.GetActiveScene().name == "Battle" && BattleSystem.instance != null && !(Item is Item_Skill))
				{
					if (BattleSystem.instance.ActWindow.On)
					{
						if (item_SkillBase.SkillData == null || item_SkillBase.SkillData.KeyID == "null")
						{
							return;
						}
						if (SaveManager.Difficalty == 2 && Item is Item_Potions && BattleSystem.instance.AllyTeam.MaxPotionNum <= BattleSystem.instance.AllyTeam.UsedPotionNum)
						{
							EffectView.SimpleTextout(BattleSystem.instance.SkillName.transform.position, ScriptLocalization.System_Item.CantUsePotion, Localposition: true, 0.8f);
							return;
						}
						Skill skill2 = new Skill();
						skill2.Init(item_SkillBase.SkillData, BattleSystem.instance.AllyTeam.DummyChar, BattleSystem.instance.AllyTeam);
						skill2 = skill2.CloneSkill();
						if (SaveManager.Difficalty == 2 && Item is Item_Potions)
						{
							skill2.ExtendedAdd(new PotionDescEx());
						}
						BattleSystem.instance.ActionAlly = null;
						BattleSystem.instance.UseingItem = Item;
						BattleSystem.instance.TargetSelect(skill2);
						ChildClear.Clear(BattleSystem.instance.ActWindow.ItemSkillView);
						GameObject obj2 = ToolTipWindow.SkillToolTip(BattleSystem.instance.ActWindow.ItemSkillView, skill2, BattleSystem.instance.AllyTeam.DummyChar);
						obj2.transform.SetParent(BattleSystem.instance.ActWindow.ItemSkillView);
						obj2.transform.Find("Top").gameObject.SetActive(value: false);
						ToolTipWindow.ToolTip = null;
						BattleSystem.instance.ItemSelect = true;
					}
				}
				else if (!(MyManager is ActiveInventory) && !UIManager.GetIsdialogue)
				{
					if (Item.Use())
					{
						MyManager.UseItem(MyManager, MySlot.Number);
					}
					else
					{
						FieldSystem.instance.UseingItemObject = Item;
					}
					if (Item is Item_Skill && !SaveManager.IsUnlock((Item as Item_Skill).SkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
					{
						SaveManager.NowData.unlockList.SkillPreView.Add((Item as Item_Skill).SkillData.Key);
					}
				}
			}
			else if (Item.GetisEquip && SceneManager.GetActiveScene().name != "Battle")
			{
				(Item as Item_Equip).PadClick();
			}
			else if (SceneManager.GetActiveScene().name != "Battle" && Item.itemkey == GDEItemKeys.Item_Potions_Potion_heal)
			{
				FieldSystem.instance.UseingItemObject = Item;
				Item.Use();
			}
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY) && (!(BattleSystem.instance != null) || BattleSystem.instance.BattleEndBool))
		{
			GamepadManager.ItemMoveOn = true;
			GamepadManager._PadBox.ItemImage.sprite = Item.GetSprite;
			GamepadManager._PadBox.ItemData = this;
			OnBeginDrag(null);
			GamepadManager.ItemMoveSet();
			IconImage.color = new Color(1f, 1f, 1f, 0.4f);
		}
	}

	public void PadUse2()
	{
		if ((Item is Item_Potions || Item is Item_Scroll) && !SaveManager.NowData.unlockList.FoundConsumable.Contains(Item.itemkey))
		{
			SaveManager.NowData.unlockList.FoundConsumable.Add(Item.itemkey);
		}
		Item_SkillBase item_SkillBase = Item as Item_SkillBase;
		if (GamepadManager.TypeExist(typeof(RandomEventUI), typeof(RewardInven), typeof(UI_RedHammer), typeof(UI_Midas), typeof(UI_Enchant), typeof(UI_Identify), typeof(ArkPartsUI), typeof(UI_CreateItem), typeof(CampAnvilEvent), typeof(UseNecklaceUI), typeof(BuyWindow), typeof(StoreIdentifyUI)))
		{
			GamepadManager.inst.ItemSelectDel?.Invoke(Item);
			return;
		}
		if (Item is Item_Scroll)
		{
			PlayData.TSavedata.UseItemKeys.Add(Item.itemkey);
		}
		if (Item is Item_Active && !(Item as Item_Active).Data.Special && !(MyManager is ActiveInventory))
		{
			Item.Use();
		}
		else if (Item.Active)
		{
			if (SceneManager.GetActiveScene().name == "Battle" && BattleSystem.instance != null && !(Item is Item_Skill))
			{
				if (!BattleSystem.instance.ActWindow.On || item_SkillBase.SkillData == null || item_SkillBase.SkillData.KeyID == "null")
				{
					return;
				}
				if (SaveManager.Difficalty == 2 && Item is Item_Potions && BattleSystem.instance.AllyTeam.MaxPotionNum <= BattleSystem.instance.AllyTeam.UsedPotionNum)
				{
					EffectView.SimpleTextout(BattleSystem.instance.SkillName.transform.position, ScriptLocalization.System_Item.CantUsePotion, Localposition: true, 0.8f);
					return;
				}
				Skill skill = new Skill();
				skill.Init(item_SkillBase.SkillData, BattleSystem.instance.AllyTeam.DummyChar, BattleSystem.instance.AllyTeam);
				skill = skill.CloneSkill();
				if (SaveManager.Difficalty == 2 && Item is Item_Potions)
				{
					skill.ExtendedAdd(new PotionDescEx());
				}
				BattleSystem.instance.ActionAlly = null;
				BattleSystem.instance.UseingItem = Item;
				BattleSystem.instance.TargetSelect(skill);
				ChildClear.Clear(BattleSystem.instance.ActWindow.ItemSkillView);
				GameObject obj = ToolTipWindow.SkillToolTip(BattleSystem.instance.ActWindow.ItemSkillView, skill, BattleSystem.instance.AllyTeam.DummyChar);
				obj.transform.SetParent(BattleSystem.instance.ActWindow.ItemSkillView);
				obj.transform.Find("Top").gameObject.SetActive(value: false);
				ToolTipWindow.ToolTip = null;
				BattleSystem.instance.ItemSelect = true;
			}
			else if (!(MyManager is ActiveInventory) && !UIManager.GetIsdialogue)
			{
				if (Item.Use())
				{
					MyManager.UseItem(MyManager, MySlot.Number);
				}
				else
				{
					FieldSystem.instance.UseingItemObject = Item;
				}
				if (Item is Item_Skill && !SaveManager.IsUnlock((Item as Item_Skill).SkillData.Key, SaveManager.NowData.unlockList.SkillPreView))
				{
					SaveManager.NowData.unlockList.SkillPreView.Add((Item as Item_Skill).SkillData.Key);
				}
			}
		}
		else if (Item.GetisEquip && SceneManager.GetActiveScene().name != "Battle")
		{
			(Item as Item_Equip).PadClick();
		}
		else if (SceneManager.GetActiveScene().name != "Battle" && Item.itemkey == GDEItemKeys.Item_Potions_Potion_heal)
		{
			FieldSystem.instance.UseingItemObject = Item;
			Item.Use();
		}
	}

	public void ManagerItemDel()
	{
		MySlot.ItemDel();
	}

	public void Destroy()
	{
		Object.Destroy(base.gameObject);
	}

	public void OnBeginDrag(PointerEventData eventData)
	{
		if ((MyManager != null && MyManager.ItemView) || (!GamepadManager.IsPad && eventData.button != PointerEventData.InputButton.Left) || Unchangeable)
		{
			return;
		}
		itemBeingDragged = new DragData();
		itemBeingDragged.DragObject = base.gameObject;
		itemBeingDragged.StartedSlot = base.transform.parent;
		itemBeingDragged.DragItemData = this;
		itemBeingDragged.DragSlotData = MySlot;
		if (MyManager != null)
		{
			for (int i = 0; i < MyManager.InventoryItems.Count; i++)
			{
				if (MyManager.InventoryItems[i] == Item)
				{
					MyManager.DragItem(i);
					break;
				}
			}
		}
		base.transform.SetParent(MyCanvas.transform);
		GetComponent<Image>().raycastTarget = false;
		UIManager.inst.StartCoroutine(Co_DelayUpdateEquip());
	}

	public void OnDrag(PointerEventData eventData)
	{
		Drag = true;
		if ((!(MyManager != null) || !MyManager.ItemView) && eventData.button == PointerEventData.InputButton.Left && !Unchangeable)
		{
			Camera worldCamera = GameObject.FindGameObjectWithTag("MainUICanvas").GetComponent<Canvas>().worldCamera;
			base.transform.position = worldCamera.ScreenToWorldPoint(new Vector3(Input.mousePosition.x, Input.mousePosition.y, 0f - worldCamera.transform.position.z));
			base.transform.localPosition = new Vector3(base.transform.localPosition.x, base.transform.localPosition.y, 0f);
		}
	}

	public void OnEndDrag(PointerEventData eventData)
	{
		if (!GamepadManager.IsPad)
		{
			enddrag(eventData.button == PointerEventData.InputButton.Left);
		}
		else
		{
			enddrag(Leftbutton: true);
		}
	}

	public void enddrag(bool Leftbutton)
	{
		Drag = false;
		if ((!(MyManager != null) || !MyManager.ItemView) && Leftbutton && !Unchangeable)
		{
			if (base.transform.parent == MyCanvas.transform && itemBeingDragged != null)
			{
				itemBeingDragged.DragSlotData.ItemInput(itemBeingDragged.DragItemData.Item);
				Object.Destroy(itemBeingDragged.DragObject);
			}
			if (itemBeingDragged != null)
			{
				UIManager.inst.StartCoroutine(Co_DelayUpdateEquip());
			}
			itemBeingDragged = null;
		}
	}

	public void OnDrop(PointerEventData eventData)
	{
		UIManager.inst.StartCoroutine(Co_DelayUpdateEquip());
		if ((MyManager != null && MyManager.ItemView) || itemBeingDragged == null || Unchangeable || itemBeingDragged.DragItemData == null || itemBeingDragged.DragItemData.Unchangeable || ((MyManager.Equip || itemBeingDragged.DragSlotData.MyManager.Equip) && (!(Item is Item_Equip) || !(itemBeingDragged.DragItemData.Item is Item_Equip))))
		{
			return;
		}
		if (itemBeingDragged.DragSlotData.MyManager is CharEquipInven && itemBeingDragged.DragSlotData.MyManager.InventoryItems.Find((ItemBase a) => a != null && a.itemkey == Item.itemkey) != null)
		{
			if (Misc.NullCheck(itemBeingDragged.DragSlotData))
			{
				Item.MyManager.ToInventory(DestroyManager: false, NoSound: true);
			}
		}
		else if ((!(itemBeingDragged.DragSlotData.MyManager != null) || !itemBeingDragged.DragSlotData.MyManager.OnDropSlot(Item)) && !MyManager.OnDropSlot(itemBeingDragged.DragItemData.Item))
		{
			MySlot.SwapItem(this);
			itemBeingDragged = null;
		}
	}

	public void PointerEnter()
	{
		if (FieldSystem.instance != null && FieldSystem.instance.TargetSelecting && TargetSelects.OneSelect != null)
		{
			TargetSelects.OneSelect.TargetPos = base.transform.position;
		}
	}

	private IEnumerator Co_DelayUpdateEquip()
	{
		yield return null;
		if (UIManager.inst.CharstatUI.activeInHierarchy)
		{
			UIManager.inst.CharstatUI.GetComponent<CharStatV4>().UpdateCharEquip();
		}
	}
}
