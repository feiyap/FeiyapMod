using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class AllyWindow : MonoBehaviour
{
	public Image HPBar;

	public GameObject CharFace;

	public Character Info = new Character();

	public Transform TargetSelectPos;

	public SimpleTooltip stooltip;

	public TextMeshProUGUI CharName;

	public TextMeshProUGUI Level;

	public Transform BuffAlign;

	public Transform TextPos;

	public Animator AliveAni;

	private int lateupdate;

	private int lateupdate2;

	public bool EquipUpdateBool;

	public bool EquipViewBool;

	public bool EquipViewBoolBefore;

	public GameObject Equips;

	public GameObject NameLV;

	[SerializeField]
	private GameObject LevelUpAlarm;

	public CharEquipInven MyInven;

	private void Start()
	{
	}

	public void EquipUpdate()
	{
		MyInven.SlotClear();
		MyInven.Info = Info;
		MyInven.CreateInven(Info.Equip);
		MyInven.Equip = true;
	}

	private void Update()
	{
		if (EquipViewBool)
		{
			Equips.SetActive(value: true);
			NameLV.SetActive(value: false);
		}
		else
		{
			NameLV.SetActive(value: true);
			Equips.SetActive(value: false);
		}
		if (EquipViewBoolBefore != EquipViewBool)
		{
			EquipUpdateBool = true;
		}
		EquipViewBoolBefore = EquipViewBool;
		if (EquipUpdateBool)
		{
			EquipUpdateBool = false;
			EquipUpdate();
		}
		HPBar.fillAmount = Misc.NumToPer(Info.get_stat.maxhp, Info.Hp) * 0.01f;
		if ((FieldSystem.instance != null) & !FieldSystem.instance.TargetSelecting)
		{
			stooltip.enabled = true;
		}
		else
		{
			stooltip.enabled = false;
		}
		LevelUpAlarm.SetActive(Info.UpgradeStoneNum <= PlayData.Soul && BattleSystem.instance == null && Info.LV < Character.MAXLV);
		AliveAni.SetBool("Dead", Info.Incapacitated);
	}

	private void LateUpdate()
	{
		lateupdate++;
		if (lateupdate >= 30)
		{
			if (Info.LV >= Character.MAXLV)
			{
				Level.text = "LV.MAX";
			}
			else
			{
				Level.text = "LV." + Info.LV;
			}
			lateupdate = 0;
			lateupdate2++;
			List<BuffObject> list = new List<BuffObject>();
			BuffObject[] componentsInChildren = BuffAlign.GetComponentsInChildren<BuffObject>();
			foreach (BuffObject buffObject in componentsInChildren)
			{
				if (buffObject.MyBuff.DestroyBuff)
				{
					list.Add(buffObject);
				}
			}
			foreach (BuffObject item in list)
			{
				Object.Destroy(item.gameObject);
			}
			foreach (Buff item2 in Info.Buffs_Field)
			{
				bool flag = false;
				componentsInChildren = BuffAlign.GetComponentsInChildren<BuffObject>();
				for (int i = 0; i < componentsInChildren.Length; i++)
				{
					if (componentsInChildren[i].MyBuff == item2)
					{
						flag = true;
						break;
					}
				}
				if (!flag)
				{
					item2.BChar = Info.GetBattleChar;
					item2.Set();
				}
			}
		}
		if (lateupdate2 >= 10)
		{
			FieldSystem.instance.BuffLayoutUpdate = true;
			lateupdate2 = 0;
		}
	}

	public void init(Character Data)
	{
		Info = Data;
		for (int i = 0; i < CharFace.transform.childCount; i++)
		{
			Object.Destroy(CharFace.transform.GetChild(i).gameObject);
		}
		string text = "";
		text = ((!CharacterSkinData.SkinCheck(Data.GetData.Key)) ? Data.GetData.FaceOriginChar_Path : CharacterSkinData.GetSkinData(Data.GetData.Key).FaceOriginChar_Path);
		GameObject obj = AddressableLoadManager.Instantiate(text, AddressableLoadManager.ManageType.Stage);
		Vector3 localScale = obj.GetComponent<RectTransform>().localScale;
		obj.transform.SetParent(CharFace.transform);
		Misc.UIInit(obj);
		obj.GetComponent<RectTransform>().localScale = localScale;
		CharName.text = Data.GetData.name;
	}

	public void Click()
	{
		if (FieldSystem.instance.TargetSelecting)
		{
			if (FieldSystem.instance.UseingItemObject != null && Info.Incapacitated)
			{
				if (FieldSystem.instance.UseingItemObject is Item_Active && (FieldSystem.instance.UseingItemObject as Item_Active).Data.Target.Key == GDEItemKeys.s_targettype_deathally)
				{
					FieldSystem.instance.Target(this);
				}
				if (FieldSystem.instance.UseingItemObject is Item_Consume && (FieldSystem.instance.UseingItemObject as Item_Consume).Data.Target.Key == GDEItemKeys.s_targettype_deathally)
				{
					FieldSystem.instance.Target(this);
				}
				if (FieldSystem.instance.UseingItemObject is Item_Consume || FieldSystem.instance.UseingItemObject is Item_Potions)
				{
					PlayData.TSavedata.UseItemKeys.Add(FieldSystem.instance.UseingItemObject.itemkey);
				}
			}
			else
			{
				FieldSystem.instance.Target(this);
			}
		}
		else if (PlayerStop.CanstatOpen)
		{
			UIManager.CharstatOpen();
		}
	}

	public void RightMove()
	{
		int num = 0;
		List<AllyWindow> list = new List<AllyWindow>();
		list = FieldSystem.instance.PartyWindow.Where((AllyWindow v) => v.gameObject.activeInHierarchy).ToList();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list[num2] == this)
			{
				num = num2;
				break;
			}
		}
		num++;
		if (num >= list.Count)
		{
			num = 0;
		}
		list[num].PointerEnter();
	}

	public void LeftMove()
	{
		int num = 0;
		List<AllyWindow> list = new List<AllyWindow>();
		list = FieldSystem.instance.PartyWindow.Where((AllyWindow v) => v.gameObject.activeInHierarchy).ToList();
		for (int num2 = 0; num2 < list.Count; num2++)
		{
			if (list[num2] == this)
			{
				num = num2;
				break;
			}
		}
		num--;
		if (num < 0)
		{
			num = list.Count - 1;
		}
		list[num].PointerEnter();
	}

	public void PointerEnter()
	{
		if (FieldSystem.instance != null && FieldSystem.instance.TargetSelecting && TargetSelects.OneSelect != null)
		{
			TargetSelects.OneSelect.TargetPos = TargetSelectPos.position;
			TargetSelects.OneSelect.MainScript = this;
		}
	}

	public void OnDrop()
	{
		EquipUpdate();
		UI.Drop(base.gameObject);
	}
}
