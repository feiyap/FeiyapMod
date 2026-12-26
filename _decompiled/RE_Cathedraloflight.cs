using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_Cathedraloflight : RandomEventBaseScript
{
	public List<string> LucySkills = new List<string>();

	private string Selectedskill;

	public override void EventInit()
	{
		base.EventInit();
		if (LucySkills.Count != 0)
		{
			return;
		}
		for (int i = 0; i < 3; i++)
		{
			string newsk = PlayData.LucyRandomSkill();
			if (LucySkills.Find((string a) => a == newsk) == null)
			{
				LucySkills.Add(newsk);
			}
		}
	}

	public override void UseButton1()
	{
		base.UseButton1();
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < LucySkills.Count; i++)
		{
			Skill item = Skill.TempSkill(LucySkills[i], PlayData.BattleLucy, PlayData.TempBattleTeam);
			list.Add(item);
		}
		SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.System_Item.SkillAdd, list, SkillGet, ManaView: true, HideButtonView: false, IsShowMySkill: true, ShowFace: false);
	}

	public void SkillGet(SkillButton MyButton)
	{
		List<Skill> list = new List<Skill>();
		foreach (string lucySkill in PlayData.TSavedata.LucySkills)
		{
			if (new GDESkillData(lucySkill).User == "Lucy")
			{
				list.Add(Skill.TempSkill(lucySkill, PlayData.BattleLucy, PlayData.TempBattleTeam));
			}
		}
		if (list.Count != 0)
		{
			Selectedskill = MyButton.Myskill.MySkill.KeyID;
			SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.UI_CharInfo.ForgetSkill, list, RemoveSkill, ManaView: true, HideButtonView: false, IsShowMySkill: true, ShowFace: false);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.CantForgetSkill);
		}
	}

	public void RemoveSkill(SkillButton MyButton)
	{
		PlayData.TSavedata.LucySkills.Add(Selectedskill);
		for (int i = 0; i < PlayData.TSavedata.LucySkills.Count; i++)
		{
			if (PlayData.TSavedata.LucySkills[i] == MyButton.Myskill.MySkill.KeyID)
			{
				PlayData.TSavedata.LucySkills.Remove(PlayData.TSavedata.LucySkills[i]);
				break;
			}
		}
		MasterAudio.PlaySound("S_TheLight_4");
		MasterAudio.PlaySound("DoorOpenNomal");
		EventDisable(base.Orderstrings[0]);
	}
}
