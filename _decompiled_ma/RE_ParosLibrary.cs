using System.Collections.Generic;
using DarkTonic.MasterAudio;
using I2.Loc;

public class RE_ParosLibrary : RandomEventBaseScript
{
	public List<string> Skills = new List<string>();

	public List<string> Enforces = new List<string>();

	public List<int> PartyNum = new List<int>();

	public override void EventInit()
	{
		base.EventInit();
		if (Skills.Count != 0)
		{
			return;
		}
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			for (int j = 0; j < 4; j++)
			{
				string text = PlayData.PublicRandomSkill();
				Skills.Add(text);
				Enforces.Add(PlayData.GetEnforce(Weak: false, Skill.TempSkill(text, PlayData.Battleallys[i], PlayData.TempBattleTeam)).Random(MainData.Key).Data.Key);
				PartyNum.Add(i);
			}
		}
	}

	public override void UseButton1()
	{
		base.UseButton1();
		MasterAudio.PlaySound("BookFlip");
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < Skills.Count; i++)
		{
			Skill skill = Skill.TempSkill(Skills[i], PlayData.Battleallys[PartyNum[i]], PlayData.TempBattleTeam);
			skill.ExtendedAdd_Battle(Skill_Extended.DataToExtended(Enforces[i]));
			list.Add(skill);
		}
		SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.System_Item.SkillAdd, list, SkillGet, ManaView: true, HideButtonView: false, IsShowMySkill: true);
	}

	public void SkillGet(SkillButton MyButton)
	{
		CharInfoSkillData charInfoSkillData = new CharInfoSkillData(MyButton.Myskill.MySkill.KeyID);
		foreach (Skill_Extended allExtended in MyButton.Myskill.AllExtendeds)
		{
			if (allExtended.Data != null && allExtended.Data.Drop)
			{
				charInfoSkillData.SKillExtended = allExtended;
				break;
			}
		}
		MyButton.Myskill.Master.Info.SkillAdd(charInfoSkillData.SkillInfo, charInfoSkillData.SKillExtended);
		EventDisable(base.Orderstrings[0]);
	}
}
