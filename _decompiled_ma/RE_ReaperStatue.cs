using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class RE_ReaperStatue : RandomEventBaseScript
{
	public List<string> RareSkills = new List<string>();

	public List<int> PartyNum = new List<int>();

	private Skill Selectedskill;

	public override void EventInit()
	{
		base.EventInit();
		_ = PlayData.Battleallys;
		_ = PlayData.TempBattleTeam;
		if (RareSkills.Count != 0)
		{
			return;
		}
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			if (PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: true).Count != 0)
			{
				RareSkills.Add(PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: true).Random(RandomClassKey.RareSkill(i)).KeyID);
				PartyNum.Add(i);
			}
		}
	}

	public override void UseButton1()
	{
		base.UseButton1();
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < RareSkills.Count; i++)
		{
			Skill item = Skill.TempSkill(RareSkills[i], PlayData.Battleallys[PartyNum[i]], PlayData.TempBattleTeam);
			list.Add(item);
		}
		SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.System_Item.SkillAdd, list, SkillGet, ManaView: true, HideButtonView: false, IsShowMySkill: true);
	}

	public void SkillGet(SkillButton MyButton)
	{
		List<Skill> list = new List<Skill>();
		list.AddRange(MyButton.Myskill.Master.Skills);
		Skill skill = null;
		foreach (Skill item in list)
		{
			if (item.MySkill.Rare)
			{
				skill = item;
				break;
			}
		}
		if ((MyButton.Myskill.Master as BattleAlly).BasicSkill.MySkill.Rare)
		{
			skill = Skill.TempSkill((MyButton.Myskill.Master as BattleAlly).BasicSkill.MySkill.KeyID, MyButton.Myskill.Master, PlayData.TempBattleTeam);
		}
		List<Skill> list2 = new List<Skill>();
		if (skill != null)
		{
			list2.Add(skill);
		}
		else
		{
			foreach (Character item2 in PlayData.TSavedata.Party)
			{
				if (item2.BasicSkill.SkillInfo.Rare)
				{
					list2.Add(item2.BasicSkill.CreateSkill(item2.GetBattleChar, PlayData.TempBattleTeam));
					continue;
				}
				foreach (Skill skill2 in item2.GetBattleChar.Skills)
				{
					if (skill2.MySkill.Rare)
					{
						list2.Add(skill2);
						break;
					}
				}
			}
		}
		if (list2.Count != 0)
		{
			Selectedskill = MyButton.Myskill;
			SelectSkillList.NewSelectSkillList(back: true, ScriptLocalization.UI_CharInfo.ForgetSkill, list2, RemoveSkill, ManaView: true, HideButtonView: false, IsShowMySkill: true);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.CantForgetSkill);
		}
	}

	public void RemoveSkill(SkillButton MyButton)
	{
		if (MyButton.Myskill.MySkill.KeyID == MyButton.Myskill.Master.Info.BasicSkill.SkillInfo.KeyID)
		{
			MyButton.Myskill.Master.Info.BasicSkill = new CharInfoSkillData(GDEItemKeys.Skill_S_SacrificeSkill);
		}
		else
		{
			CharInfoSkillData item = MyButton.Myskill.Master.Info.SkillDatas.Find((CharInfoSkillData a) => a == MyButton.Myskill.CharinfoSkilldata);
			MyButton.Myskill.Master.Info.SkillDatas.Remove(item);
			MyButton.Myskill.Master.Info.SkillAdd(new GDESkillData(GDEItemKeys.Skill_S_SacrificeSkill));
		}
		Selectedskill.Master.Info.SkillAdd(Selectedskill.MySkill);
		EventDisable(base.Orderstrings[0]);
	}
}
