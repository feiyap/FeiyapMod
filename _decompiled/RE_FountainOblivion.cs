using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_FountainOblivion : RandomEventBaseScript
{
	public int Button1;

	public int Button2;

	public int Button3;

	public bool BeforeStageClear;

	public override void ButtonTextChange(int ButtonNum, string ButtonText, string ButtonTooltip = "")
	{
		switch (LucySkillDetect())
		{
		case 0:
			base.ButtonTextChange(ButtonNum, ButtonText.Replace("&a", new GDESkillData(GDEItemKeys.Skill_S_Lucy_0).Name), ButtonTooltip);
			break;
		case 1:
			base.ButtonTextChange(ButtonNum, ButtonText.Replace("&a", new GDESkillData(GDEItemKeys.Skill_S_LucySwimDLC_0).Name), ButtonTooltip);
			break;
		case 2:
			base.ButtonTextChange(ButtonNum, ButtonText.Replace("&a", new GDESkillData(GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0).Name), ButtonTooltip);
			break;
		}
	}

	public override void EventInit()
	{
		if (SaveManager.NowData.FountainOblivion)
		{
			SaveManager.NowData.FountainOblivion = false;
			BeforeStageClear = true;
			List<int> list = new List<int>();
			list.Add(0);
			list.Add(1);
			list.Add(2);
			list.Add(3);
			list.Add(4);
			list.Add(5);
			list.Add(6);
			if (SaveManager.IsUnlock(GDEItemKeys.ArkUpgrade_LucyDefultSkillUpgrade))
			{
				list.Add(10);
			}
			bool flag = RandomManager.RandomInt(MainData.Key, 0, 6) == 0;
			if (SaveManager.IsUnlock(GDEItemKeys.Skill_S_Lucy_25) && flag && SaveManager.NowData.storydata.MainStoryProgress != 7 && SaveManager.NowData.storydata.MainStoryProgress != 8 && PlayData.TSavedata.NowPlayMode == EPlayMode.FreeMode)
			{
				list.Add(9);
			}
			list = RandomManager.Shuffle(MainData.Key, list);
			list.Remove(10);
			Button1 = 10;
			Button2 = list.Dequeue();
			Button3 = list.Dequeue();
		}
		else
		{
			Button1 = 4;
			BeforeStageClear = false;
		}
	}

	public override void EventOpen()
	{
		base.EventOpen();
		if (BeforeStageClear)
		{
			ChangeDesc(MyUI.MainEventData.OrderStrings[8], buttonoff: true);
			ButtonTextChange(0, MyUI.MainEventData.OrderStrings[Button1]);
			ButtonTextChange(1, MyUI.MainEventData.OrderStrings[Button2]);
			ButtonTextChange(2, MyUI.MainEventData.OrderStrings[Button3]);
		}
		else
		{
			ButtonTextChange(0, MyUI.MainEventData.OrderStrings[Button1]);
		}
	}

	public int RemoveLucySkill()
	{
		for (int i = 0; i < PlayData.TSavedata.LucySkills.Count; i++)
		{
			if (PlayData.TSavedata.LucySkills[i] == GDEItemKeys.Skill_S_Lucy_0)
			{
				PlayData.TSavedata.LucySkills.RemoveAt(i);
				return 0;
			}
			if (PlayData.TSavedata.LucySkills[i] == GDEItemKeys.Skill_S_LucySwimDLC_0)
			{
				PlayData.TSavedata.LucySkills.RemoveAt(i);
				return 1;
			}
			if (PlayData.TSavedata.LucySkills[i] == GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0)
			{
				PlayData.TSavedata.LucySkills.RemoveAt(i);
				return 2;
			}
		}
		return 0;
	}

	public int LucySkillDetect()
	{
		for (int i = 0; i < PlayData.TSavedata.LucySkills.Count; i++)
		{
			if (PlayData.TSavedata.LucySkills[i] == GDEItemKeys.Skill_S_Lucy_0)
			{
				return 0;
			}
			if (PlayData.TSavedata.LucySkills[i] == GDEItemKeys.Skill_S_LucySwimDLC_0)
			{
				return 1;
			}
			if (PlayData.TSavedata.LucySkills[i] == GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0)
			{
				return 2;
			}
		}
		return 0;
	}

	public override void UseButton1()
	{
		MainEvent(Button1, 0);
	}

	private void LucySkillAdd(SkillButton skill)
	{
		PlayData.TSavedata.LucySkills.Add(skill.Myskill.MySkill.KeyID);
	}

	public override void UseButton2()
	{
		MainEvent(Button2, 1);
	}

	public override void UseButton3()
	{
		MainEvent(Button3, 2);
	}

	public void MainEvent(int Num, int button_index)
	{
		switch (Num)
		{
		case 0:
		{
			List<Skill> list2 = new List<Skill>();
			List<GDESkillData> list3 = new List<GDESkillData>();
			foreach (GDESkillData item in PlayData.ALLSKILLLIST)
			{
				if (item.Category.Key == GDEItemKeys.SkillCategory_LucySkill && item.User == "Lucy" && SaveManager.IsUnlock(item))
				{
					list3.Add(item);
				}
			}
			for (int i = 0; i < 4; i++)
			{
				GDESkillData gDESkillData = list3.Random(MainData.Key);
				list3.Remove(gDESkillData);
				list2.Add(Skill.TempSkill(gDESkillData.Key, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
			}
			SkillButton.SkillClickDel skillClickDel2 = LucySkillAdd;
			SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.UI_Field_Object_Oblivi.LucySkillSelect, list2, skillClickDel2, ManaView: true, HideButtonView: true, IsShowMySkill: true);
			RemoveLucySkill();
			break;
		}
		case 1:
			InventoryManager.Reward(new List<ItemBase>
			{
				ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookInfinity),
				ItemBase.GetItem(GDEItemKeys.Item_Consume_Celestial)
			});
			RemoveLucySkill();
			break;
		case 2:
			UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
			{
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom()
			});
			RemoveLucySkill();
			break;
		case 3:
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_SkillBookSuport));
			break;
		case 4:
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Item_Key));
			break;
		case 5:
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Consume_GoldenApple));
			RemoveLucySkill();
			break;
		case 6:
			InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, 1000));
			RemoveLucySkill();
			break;
		case 10:
		{
			if (PlayData.Gold < 300)
			{
				EffectView.SimpleTextout(MyUI.ButtonList[button_index].transform, ScriptLocalization.UI_RandomEventUI.NeedGold);
				return;
			}
			PlayData.Gold -= 300;
			int num = LucySkillDetect();
			RemoveLucySkill();
			List<Skill> list = new List<Skill>();
			switch (num)
			{
			case 1:
				list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_S_LucySwimDLC_0_Plus, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
				break;
			case 2:
				list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyCasinoDLC_V2_0_Plus, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
				break;
			default:
				list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_0_Plus, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
				break;
			}
			SkillButton.SkillClickDel skillClickDel = LucySkillAdd;
			SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.UI_Field_Object_Oblivi.LucySkillSelect, list, skillClickDel, ManaView: true, HideButtonView: true, IsShowMySkill: true);
			break;
		}
		case 9:
			RemoveLucySkill();
			PlayData.TSavedata.LucySkills.Add(GDEItemKeys.Skill_S_Lucy_25);
			break;
		}
		ChangeDesc(base.Orderstrings[7], buttonoff: true);
		MasterAudio.PlaySound("WaterSpell");
		EventDisable();
	}
}
