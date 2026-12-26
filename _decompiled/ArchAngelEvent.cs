using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ArchAngelEvent : MonoBehaviour
{
	public SelectButtons ButtonsUI;

	public EventObject Eventobj;

	private ArchAngel Main;

	public Button PrayBtn;

	public TextMeshProUGUI PrayText;

	public TextMeshProUGUI FirstUseText;

	public TextMeshProUGUI GoldText;

	public void Init(EventObject Evo, ArchAngel MainEn)
	{
		Main = MainEn;
		Eventobj = Evo;
		List<ButtonData> list = new List<ButtonData>();
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object_ArchAngle.Use;
		buttonData.NoDelete = true;
		buttonData.call = delegate
		{
			Effect();
		};
		ButtonData buttonData2 = new ButtonData();
		buttonData2.Text = ScriptLocalization.UI_Field_Object.Leave;
		buttonData2.call = delegate
		{
			ESC();
		};
		list.Add(buttonData);
		list.Add(buttonData2);
		ButtonsUI.Init(list);
	}

	public void FixedUpdate()
	{
		if (Main.First)
		{
			ButtonsUI.Buttons[0].Text.text = ScriptLocalization.UI_Field_Object_ArchAngle.Use + " (1000 " + ScriptLocalization.System.Gold + ")";
			PrayText.text = ScriptLocalization.UI_Field_Object_ArchAngle.Use;
			GoldText.text = "1000";
			FirstUseText.gameObject.SetActive(value: false);
			PrayText.alignment = TextAlignmentOptions.Center;
		}
		else
		{
			FirstUseText.gameObject.SetActive(value: true);
			PrayText.alignment = TextAlignmentOptions.Left;
			PrayBtn.interactable = true;
			ButtonsUI.Buttons[0].Text.text = ScriptLocalization.UI_Field_Object_ArchAngle.Use + " (" + ScriptLocalization.UI_Field_Object_Enchant.Sale + ")";
		}
		if (Main.First && PlayData.Gold < 1000)
		{
			ButtonsUI.Buttons[0].mybtn.interactable = false;
			PrayBtn.interactable = false;
		}
		else
		{
			ButtonsUI.Buttons[0].mybtn.interactable = true;
			PrayBtn.interactable = true;
		}
		if (UIManager.inst.InvenUPUI.transform.childCount >= 1)
		{
			PrayBtn.interactable = false;
		}
	}

	public void Effect()
	{
		List<Skill> list = new List<Skill>();
		foreach (BattleAlly battleally in PlayData.Battleallys)
		{
			foreach (Skill skill in battleally.Skills)
			{
				if (skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_PublicSkill && skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill && skill.MySkill.User != "Phoenix")
				{
					list.Add(skill);
				}
			}
		}
		if (list.Count != 0)
		{
			SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.UI_Field_Object_Vending.SelectFogetSkill, list, Del, ManaView: true, HideButtonView: true, IsShowMySkill: true);
			return;
		}
		Vector2 vector = FieldSystem.instance.MainCamera.WorldToScreenPoint(FieldSystem.instance.Player.transform.position);
		vector.x -= Screen.width / 2;
		vector.y -= Screen.height / 2;
		vector.y += 100f;
		EffectView.SimpleTextout(vector, ScriptLocalization.UI_Field_Object_Vending.ChangeImpos, Localposition: true, 0.8f);
	}

	public void AfterFirstEffect()
	{
		FirstUseText.gameObject.SetActive(value: false);
		PrayText.alignment = TextAlignmentOptions.Center;
		PrayBtn.interactable = false;
	}

	public void Del(SkillButton Mybutton)
	{
	}

	public void SkillAdd(SkillButton Mybutton)
	{
	}

	public void ESC()
	{
		Eventobj.ReturnMap();
		Object.Destroy(base.gameObject);
	}
}
