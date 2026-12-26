using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;

namespace ChronoArkMod.ModEditor;

public class BattlePresetPartyListEditorElement : ListEditorElement<BattlePresetParty>
{
	public TMP_InputField CharacterInputfield;

	public TMP_InputField BasicSkillInputfield;

	public ListEditorV2 ListEditor_Skill;

	public TMP_InputField InputField_Skill;

	public ListEditorV2 ListEditor_Equip;

	public TMP_InputField InputField_Equip;

	public override void RefreshUI()
	{
		CharacterInputfield.text = Value.Character;
		BasicSkillInputfield.text = Value.BasicSkill;
		ListEditor_Skill.SetDatas(Value.Skill);
		ListEditor_Equip.SetDatas(Value.Equip);
	}

	public void ChangeCharacter(string character)
	{
		Value.Character = character;
		Set(Value);
	}

	public void Choose_Character()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_Collections.Character, GDESchemaKeys.Character, ChangeCharacter, "name");
	}

	public void ChangeBasicSkill(string skill)
	{
		Value.BasicSkill = skill;
		Set(Value);
	}

	public void Choose_BasicSkill()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_Option_Control.BasicSkill, GDESchemaKeys.Skill, ChangeBasicSkill);
	}

	public void ChangeSkill()
	{
		List<string> skill = ListEditor_Skill.Get<string>();
		Value.Skill = skill;
		Set(Value);
	}

	public void AddSkill()
	{
		string text = InputField_Skill.text;
		if (!text.IsNullOrEmpty())
		{
			ListEditor_Skill.AddData(text);
			ChangeSkill();
		}
	}

	public void Choose_Skill()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_Option_Control.Skill, GDESchemaKeys.Skill, delegate(string s)
		{
			InputField_Skill.text = s;
		});
	}

	public void ChangeEquip()
	{
		List<string> equip = ListEditor_Equip.Get<string>();
		Value.Equip = equip;
		Set(Value);
	}

	public void AddEquip()
	{
		if (ListEditor_Equip.Count >= 2)
		{
			ModEditorV2.instance.confirmUI.Init("Too many equipments", "", null);
			return;
		}
		string text = InputField_Equip.text;
		if (!text.IsNullOrEmpty())
		{
			ListEditor_Equip.AddData(text);
			ChangeEquip();
		}
	}

	public void Choose_Equip()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.System_ItemCategory.Equip, GDESchemaKeys.Item_Equip, delegate(string s)
		{
			InputField_Equip.text = s;
		}, "name");
	}
}
