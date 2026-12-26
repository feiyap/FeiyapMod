using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Event_BookEvent : MonoBehaviour
{
	public SelectButtons ButtonsUI;

	public EventObject Eventobj;

	public TextMeshProUGUI GoldText;

	public Button Button;

	private Event_Book Main;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(EventObject Evo, Event_Book MainEn)
	{
		Main = MainEn;
		Eventobj = Evo;
		List<ButtonData> list = new List<ButtonData>();
		ButtonData buttonData = new ButtonData();
		buttonData.Text = ScriptLocalization.UI_Field_Object_Book.Use + " (1000 " + ScriptLocalization.System.Gold + ")";
		GoldText.text = "1000";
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

	public void ESC()
	{
		Eventobj.ReturnMap();
		Object.Destroy(base.gameObject);
	}

	public void FixedUpdate()
	{
		if (PlayData.Gold < 1000 || Eventobj._Useless)
		{
			Button.interactable = false;
		}
		else
		{
			Button.interactable = true;
		}
	}

	public void Effect()
	{
		Eventobj.Useless();
		Eventobj.ChainUse();
		List<Skill> list = new List<Skill>();
		List<GDESkillData> list2 = new List<GDESkillData>();
		foreach (GDESkillData i in PlayData.ALLSKILLLIST)
		{
			if (i.Category.Key == GDEItemKeys.SkillCategory_LucySkill && i.User == "Lucy" && SaveManager.IsUnlock(i) && PlayData.TSavedata.LucySkillList_Legendary.Find((string a) => a == i.Key) == null)
			{
				list2.Add(i);
			}
		}
		for (int num = 0; num < 3; num++)
		{
			GDESkillData gDESkillData = list2.Random();
			list2.Remove(gDESkillData);
			list.Add(Skill.TempSkill(gDESkillData.Key, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
		}
		SkillButton.SkillClickDel skillClickDel = SkillAdd;
		SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.UI_Field_Object_Oblivi.LucySkillSelect, list, skillClickDel, ManaView: true, HideButtonView: true, IsShowMySkill: true);
		PlayData.Gold -= 1000;
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
		ESC();
	}
}
