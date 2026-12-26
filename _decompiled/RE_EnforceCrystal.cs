using System.Collections.Generic;
using System.Xml.Serialization;
using GameDataEditor;
using I2.Loc;

public class RE_EnforceCrystal : RandomEventBaseScript
{
	[XmlIgnore]
	public BattleChar battleC;

	public int State;

	public static string EnforceCharKey;

	public override void UseButton1()
	{
		base.UseButton1();
		if (State == 0)
		{
			List<Skill> list = new List<Skill>();
			foreach (BattleAlly battleally in PlayData.Battleallys)
			{
				foreach (Skill skill in battleally.Skills)
				{
					if (!skill.Enforce && !skill.Enforce_CantUse && !skill.Enforce_Weak && skill.MySkill.Category.Key != GDEItemKeys.SkillCategory_DefultSkill)
					{
						list.Add(skill);
					}
				}
			}
			if (list.Count >= 1)
			{
				SelectSkillList.NewSelectSkillList(back: true, MyUI.MainEventData.OrderStrings[4], list, SkillSelect, ManaView: true, HideButtonView: false);
			}
			else
			{
				EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedSkill);
			}
		}
		else if (State == 1)
		{
			if (battleC != null)
			{
				battleC.Info.OriginStat.maxhp -= 2;
				if (battleC.Info.OriginStat.maxhp <= 1)
				{
					battleC.Info.OriginStat.maxhp = 1;
				}
				EffectView.SimpleTextout(battleC.Info.GetAllyWindow.transform, MyUI.MainEventData.OrderStrings[5]);
			}
			MyUI.Delete();
		}
		else if (State == 2)
		{
			List<Skill> list2 = new List<Skill>();
			list2.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyCurse_CursedClock, PlayData.BattleLucy, PlayData.TempBattleTeam));
			SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.System_Item.SkillAdd, list2, LucySkillGet, ManaView: true, HideButtonView: false);
		}
	}

	public void LucySkillGet(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
		MyUI.Delete();
	}

	public void SkillSelect(SkillButton Mybutton)
	{
		MyUI.DisableBack = true;
		MyUI.BackButton.SetActive(value: false);
		EventDisable();
		UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>().Init(_Weak: false, Mybutton.Myskill, 3);
		if (Mybutton.Myskill.Master.Info.get_stat.maxhp >= 3)
		{
			battleC = Mybutton.Myskill.Master;
			ChangeDesc(MyUI.MainEventData.OrderStrings[0], buttonoff: false);
			ButtonTextChange(0, MyUI.MainEventData.OrderStrings[2]);
			State = 1;
		}
		else
		{
			ChangeDesc(MyUI.MainEventData.OrderStrings[1], buttonoff: false);
			ButtonTextChange(0, MyUI.MainEventData.OrderStrings[3]);
			State = 2;
		}
	}
}
