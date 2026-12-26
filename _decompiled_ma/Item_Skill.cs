using System;
using System.Collections.Generic;
using System.Xml.Serialization;
using GameDataEditor;
using I2.Loc;

[Serializable]
public class Item_Skill : Item_SkillBase
{
	[XmlIgnore]
	public GDEItem_MiscData Data;

	public bool LucySkill;

	public override string GetName => base.GetName.Replace("&a", SkillData.Name);

	public override string GetDescription => base.GetDescription.Replace("&a", SkillData.Name);

	public override string ToolTip()
	{
		string text = base.ToolTip() + "\n" + ScriptLocalization.System_ItemCategory.SkillBook + "\n" + GetDescription;
		if (Store)
		{
			if (GamepadManager.IsPad)
			{
				return text + "\n<sprite name=XBOX_Y_KEY> " + ScriptLocalization.System_Item.Preview;
			}
			return text + "\n<sprite name=MOUSE_RIGHT> " + ScriptLocalization.System_Item.Preview;
		}
		return text + PriceTooltip(Price()) + UseRemoveString(OnlyRemove: false, ScriptLocalization.System_Item.Learn);
	}

	public override void InputInfo(string key)
	{
		Data = new GDEItem_MiscData(key);
		maxstack = Data.MaxStack;
		active_field = true;
	}

	public void SkillView()
	{
		List<Skill> list = new List<Skill>();
		if (SkillData.Category.Key == GDEItemKeys.SkillCategory_LucySkill)
		{
			list.Add(Skill.TempSkill(SkillData.KeyID, PlayData.TempBattleTeam.DummyCharAlly, PlayData.TempBattleTeam).CloneSkill());
		}
		else
		{
			foreach (BattleAlly battleally in PlayData.Battleallys)
			{
				list.Add(Skill.TempSkill(SkillData.KeyID, battleally, PlayData.TempBattleTeam).CloneSkill());
			}
		}
		SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.System_SkillSelect.SkillPreView, list, null, ManaView: true, HideButtonView: true, IsShowMySkill: true);
	}

	public override bool Use()
	{
		Get();
		return false;
	}

	public void Get()
	{
		List<Skill> list = new List<Skill>();
		SelectSkillList selectSkillList = new SelectSkillList();
		if (SkillData.Category.Key == GDEItemKeys.SkillCategory_LucySkill)
		{
			list.Add(Skill.TempSkill(SkillData.Key, PlayData.TempBattleTeam.DummyCharAlly, PlayData.TempBattleTeam).CloneSkill());
			selectSkillList = SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.System_Item.SkillAdd, list, LucySkillAdd, ManaView: true, HideButtonView: false, IsShowMySkill: true);
			Destroy();
		}
		else
		{
			foreach (BattleAlly battleally in PlayData.Battleallys)
			{
				list.Add(Skill.TempSkill(SkillData.Key, battleally, PlayData.TempBattleTeam).CloneSkill());
			}
			selectSkillList = SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.System_Item.SkillAdd, list, SkillAdd, ManaView: true, HideButtonView: false, IsShowMySkill: true);
			Destroy();
		}
		if (selectSkillList != null)
		{
			selectSkillList.BackUI.onClick.AddListener(OnBackButtonClicked);
		}
	}

	private void OnBackButtonClicked()
	{
		bool flag = false;
		foreach (ItemBase inventoryItem in PartyInventory.InvenM.InventoryItems)
		{
			if (inventoryItem == null)
			{
				flag = true;
			}
		}
		if (flag)
		{
			PartyInventory.InvenM.AddNewItem(this);
		}
		else
		{
			InventoryManager.Reward(this);
		}
	}

	public void LucySkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
		PlayData.TSavedata.UseItemKeys.Add(GDEItemKeys.Item_Misc_Item_Skill);
		Destroy();
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.Info.SkillAdd(Mybutton.Myskill.MySkill);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
		PlayData.TSavedata.UseItemKeys.Add(GDEItemKeys.Item_Misc_Item_Skill);
		Destroy();
	}

	public void Destroy()
	{
		MyManager.DelItem(this);
	}

	public void Init(GDESkillData Skill)
	{
		SkillData = Skill;
		if (SkillData.Category.Key == GDEItemKeys.SkillCategory_LucySkill)
		{
			IconAddAddressable(new GDEImageDatasData(GDEItemKeys.ImageDatas_Image_SkillBook).Sprites_Path[0]);
			ItemClassNum = 4;
			LucySkill = true;
		}
		else
		{
			IconAddAddressable(new GDEItem_MiscData(GDEItemKeys.Item_Misc_Item_Skill).image_Path);
		}
	}

	public override ItemBase Clone()
	{
		return ItemBase.GetItem(SkillData);
	}

	public override int Price()
	{
		return Data.Price;
	}
}
