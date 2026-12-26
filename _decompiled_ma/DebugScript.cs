using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class DebugScript : MonoBehaviour
{
	public class ClassComparer : IComparer<ItemBase>
	{
		public int Compare(ItemBase x, ItemBase y)
		{
			if (x.ItemClassNum > y.ItemClassNum)
			{
				return 1;
			}
			if (x.ItemClassNum < y.ItemClassNum)
			{
				return -1;
			}
			return 0;
		}
	}

	public Dialogue Debug;

	public static List<GDESkillData> allskill = new List<GDESkillData>();

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.F11))
		{
			Debug.Activate();
		}
		if (Input.GetKeyDown(KeyCode.F10))
		{
			SaveManager.NowData.TutorialFlags[12] = false;
			SaveManager.NowData.TutorialFlags[11] = false;
			SaveManager.NowData.TutorialFlags[10] = false;
			SaveManager.NowData.TutorialFlags[3] = false;
		}
		if (Input.GetKeyDown(KeyCode.F8))
		{
			Time.timeScale = 2f;
		}
		if (Input.GetKeyDown(KeyCode.F7))
		{
			Time.timeScale = 1f;
		}
		Input.GetKeyDown(KeyCode.F7);
	}

	public void ItemCheck()
	{
		InventoryManager component = UIManager.InstantiateActiveAddressable(UIManager.inst.AR_AllItemViewUI, AddressableLoadManager.ManageType.Stage).GetComponent<InventoryManager>();
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Active, out dataKeys);
		List<string> dataKeys2 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Consume, out dataKeys2);
		List<string> dataKeys3 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Equip, out dataKeys3);
		List<string> dataKeys4 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Misc, out dataKeys4);
		List<string> dataKeys5 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Passive, out dataKeys5);
		List<string> dataKeys6 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Potions, out dataKeys6);
		List<string> dataKeys7 = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Item_Scroll, out dataKeys7);
		List<ItemBase> list = new List<ItemBase>();
		foreach (string item in dataKeys)
		{
			list.Add(ItemBase.GetItem(item));
		}
		foreach (string item2 in dataKeys2)
		{
			list.Add(ItemBase.GetItem(item2));
		}
		List<ItemBase> list2 = new List<ItemBase>();
		foreach (string item3 in dataKeys3)
		{
			if (!CharacterSkinData.SwimDLCItemKeyList.Contains(item3))
			{
				list2.Add(ItemBase.GetItem(item3));
			}
		}
		list2.Sort(new ClassComparer());
		list.AddRange(list2);
		foreach (string item4 in dataKeys4)
		{
			list.Add(ItemBase.GetItem(item4));
		}
		foreach (string item5 in dataKeys5)
		{
			if (!CharacterSkinData.SwimDLCItemKeyList.Contains(item5))
			{
				list.Add(ItemBase.GetItem(item5));
			}
		}
		foreach (string item6 in dataKeys6)
		{
			list.Add(ItemBase.GetItem(item6));
		}
		foreach (string item7 in dataKeys7)
		{
			list.Add(ItemBase.GetItem(item7));
		}
		for (int i = 0; i < list.Count; i++)
		{
			if (list[i].GetOff || list[i] is Item_Skill)
			{
				list.RemoveAt(i);
				i--;
			}
			if (list[i] is Item_Potions)
			{
				(list[i] as Item_Potions).Debug = true;
			}
			if (list[i] is Item_Scroll)
			{
				(list[i] as Item_Scroll).Debug = true;
			}
		}
		list.Add(ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_Public_0)));
		list.Add(ItemBase.GetItem(new GDESkillData(GDEItemKeys.Skill_S_Lucy_0)));
		component.CreateInven(list);
	}

	public void BuffCheck()
	{
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_AllBuffViewUI, AddressableLoadManager.ManageType.Stage);
	}

	public static void SkilAdd(ref List<Skill> Tempskill, string Name)
	{
		BattleAlly input = PlayData.TempBattleChar(new GDECharacterData(Name));
		foreach (GDESkillData item in allskill)
		{
			if (item.User == Name)
			{
				if (BattleSystem.instance != null)
				{
					Tempskill.Add(Skill.TempSkill(item.Key, input, BattleSystem.instance.AllyTeam).CloneSkill());
				}
				else
				{
					Tempskill.Add(Skill.TempSkill(item.Key, input, PlayData.TempBattleTeam).CloneSkill());
				}
			}
		}
	}

	public void DebugSkillCheck()
	{
		SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.System_SkillSelect.SkillPreView, SkillCheck(), null);
	}

	public static List<Skill> SkillCheck()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Skill, out dataKeys);
		allskill.Clear();
		List<string> list = new List<string>();
		list.AddRange(dataKeys);
		foreach (string item in list)
		{
			if (item != "")
			{
				GDESkillData gDESkillData = new GDESkillData(item);
				gDESkillData.KeyID = gDESkillData.Key;
				allskill.Add(gDESkillData);
			}
		}
		List<Skill> Tempskill = new List<Skill>();
		foreach (GDESkillData item2 in allskill)
		{
			if (item2.Category != null)
			{
				if (item2.Category.Key == GDEItemKeys.SkillCategory_LucySkill && item2.User == "LucyDraw")
				{
					Tempskill.Add(Skill.TempSkill(item2.Key, PlayData.TempBattleTeam.DummyCharAlly, PlayData.TempBattleTeam).CloneSkill());
				}
				else if (item2.Category.Key == GDEItemKeys.SkillCategory_LucySkill && item2.User == "LucyDraw3")
				{
					Tempskill.Add(Skill.TempSkill(item2.Key, PlayData.TempBattleTeam.DummyCharAlly, PlayData.TempBattleTeam).CloneSkill());
				}
				else if (item2.Category.Key == GDEItemKeys.SkillCategory_LucySkill)
				{
					Tempskill.Insert(0, Skill.TempSkill(item2.Key, PlayData.TempBattleTeam.DummyCharAlly, PlayData.TempBattleTeam).CloneSkill());
				}
			}
		}
		BattleAlly input = PlayData.TempBattleChar(new GDECharacterData("Azar"));
		SkilAdd(ref Tempskill, "Ilya");
		SkilAdd(ref Tempskill, "Queen");
		SkilAdd(ref Tempskill, "TW_Blue");
		SkilAdd(ref Tempskill, "Trisha");
		SkilAdd(ref Tempskill, "SilverStein");
		SkilAdd(ref Tempskill, "Mement");
		SkilAdd(ref Tempskill, "Leryn");
		foreach (GDESkillData item3 in allskill)
		{
			if (item3.Category.Key == GDEItemKeys.SkillCategory_PublicSkill)
			{
				Tempskill.Add(Skill.TempSkill(item3.Key, input, PlayData.TempBattleTeam).CloneSkill());
			}
		}
		return Tempskill;
	}

	public void Story0_0()
	{
		FieldSystem.instance.ClearMap();
		FieldSystem.instance.IntroStart();
	}

	public void Story0_1()
	{
		FieldSystem.instance.ClearMap();
		FieldSystem.instance.GoAzarOpningMap();
	}

	public void Story1_0()
	{
		FieldSystem.instance.ClearMap();
		FieldSystem.instance.LucyStory_1Start();
	}

	public void GoClockTower()
	{
		FieldSystem.instance.ClearMap();
		FieldSystem.instance.StartCoroutine(FieldSystem.instance._ReturnArkbutton(clear: true));
	}
}
