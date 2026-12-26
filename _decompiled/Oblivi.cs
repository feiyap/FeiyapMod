using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class Oblivi : BaseEventObject
{
	public BattleAlly SelectedAlly;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void NeedBread()
	{
		if (PlayData.Gold < 200)
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void Ovl1()
	{
		PlayData.Gold -= 200;
		MyEventObj.Useless();
		int num = 0;
		for (int i = 0; i < PlayData.TSavedata.LucySkills.Count; i++)
		{
			foreach (GDESkillData item in PlayData.ALLSKILLLIST)
			{
				if (PlayData.TSavedata.LucySkills[i] == item.KeyID && item.User == "Lucy")
				{
					num++;
					PlayData.TSavedata.LucySkills.RemoveAt(i);
					i--;
					break;
				}
			}
		}
		for (int j = 0; j < num; j++)
		{
			List<Skill> list = new List<Skill>();
			List<GDESkillData> list2 = new List<GDESkillData>();
			foreach (GDESkillData item2 in PlayData.ALLSKILLLIST)
			{
				if (item2.Category.Key == GDEItemKeys.SkillCategory_LucySkill && item2.User == "Lucy" && SaveManager.IsUnlock(item2))
				{
					list2.Add(item2);
				}
			}
			for (int k = 0; k < 3; k++)
			{
				GDESkillData gDESkillData = list2.Random();
				list2.Remove(gDESkillData);
				list.Add(Skill.TempSkill(gDESkillData.Key, PlayData.TempBattleTeam.DummyChar, PlayData.TempBattleTeam).CloneSkill());
			}
			SkillButton.SkillClickDel skillClickDel = LucySkillAdd;
			SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.UI_Field_Object_Oblivi.LucySkillSelect, list, skillClickDel);
		}
	}

	private void LucySkillAdd(SkillButton skill)
	{
		PlayData.TSavedata.LucySkills.Add(skill.Myskill.MySkill.KeyID);
	}

	public void NeedP3()
	{
		if (PlayData.TSavedata.Party.Count < 3)
		{
			Dialogue.conversationOptionIsHide = true;
		}
	}

	public void NeedP4()
	{
		if (PlayData.TSavedata.Party.Count < 4)
		{
			Dialogue.conversationOptionIsHide = true;
		}
	}

	public void NeedP5()
	{
		if (PlayData.TSavedata.Party.Count < 5)
		{
			Dialogue.conversationOptionIsHide = true;
		}
	}
}
