using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class RE_BlackMarket : RandomEventBaseScript
{
	public List<string> LucySkill = new List<string>();

	public List<int> CharacterSkillIndex = new List<int>();

	public List<string> CharacterSkill = new List<string>();

	public override void EventInit()
	{
		base.EventInit();
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			bool flag = false;
			if (PlayData.TSavedata.SpRule == null || !PlayData.TSavedata.SpRule.RuleChange.CharacterRareSkillInfinityGet)
			{
				foreach (CharInfoSkillData skillData in PlayData.TSavedata.Party[i].SkillDatas)
				{
					if (skillData.SkillInfo.Rare)
					{
						flag = true;
					}
				}
				if (PlayData.TSavedata.Party[i].BasicSkill.SkillInfo.Rare)
				{
					flag = true;
				}
			}
			if (!flag)
			{
				CharacterSkillIndex.Add(i);
				List<GDESkillData> mySkills = PlayData.GetMySkills(PlayData.TSavedata.Party[i].KeyData, Rare: true);
				if (mySkills.Count != 0)
				{
					CharacterSkill.Add(mySkills.Random(RandomClassKey.RareSkill(i)).KeyID);
				}
			}
		}
		LucySkill.Add(PlayData.LucyRandomSkill());
		LucySkill.Add(PlayData.LucyRandomSkill());
	}

	public override void EventOpen()
	{
		base.EventOpen();
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			bool flag = false;
			if (PlayData.TSavedata.SpRule == null || !PlayData.TSavedata.SpRule.RuleChange.CharacterRareSkillInfinityGet)
			{
				foreach (CharInfoSkillData skillData in PlayData.TSavedata.Party[i].SkillDatas)
				{
					if (skillData.SkillInfo.Rare)
					{
						flag = true;
					}
				}
				if (PlayData.TSavedata.Party[i].BasicSkill.SkillInfo.Rare)
				{
					flag = true;
				}
			}
			List<Skill> list = new List<Skill>();
			for (int j = 0; j < CharacterSkill.Count; j++)
			{
				list.Add(Skill.TempSkill(CharacterSkill[j], PlayData.TSavedata.Party[CharacterSkillIndex[j]].GetBattleChar, PlayData.TempBattleTeam));
			}
			if (PlayData.TSavedata.SpRule == null || !PlayData.TSavedata.SpRule.RuleChange.CharacterRareSkillInfinityGet)
			{
				foreach (Skill item in list)
				{
					if (item.Master.Info == PlayData.TSavedata.Party[i])
					{
						flag = true;
					}
				}
			}
			if (!flag)
			{
				CharacterSkillIndex.Add(i);
				List<GDESkillData> mySkills = PlayData.GetMySkills(PlayData.TSavedata.Party[i].KeyData, Rare: true);
				if (mySkills.Count != 0)
				{
					CharacterSkill.Add(mySkills.Random(RandomClassKey.RareSkill(i)).KeyID);
				}
			}
		}
	}

	public override void UseButton1()
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < CharacterSkillIndex.Count; i++)
		{
			bool flag = false;
			foreach (CharInfoSkillData skillData in PlayData.TSavedata.Party[CharacterSkillIndex[i]].SkillDatas)
			{
				if (skillData.SkillInfo.Rare)
				{
					flag = true;
				}
			}
			if (PlayData.TSavedata.Party[CharacterSkillIndex[i]].BasicSkill.SkillInfo.Rare)
			{
				flag = true;
			}
			if (PlayData.TSavedata.Party[CharacterSkillIndex[i]].KeyData == GDEItemKeys.Character_LucyC)
			{
				flag = true;
			}
			if (flag)
			{
				CharacterSkillIndex.RemoveAt(i);
				CharacterSkill.RemoveAt(i);
				i--;
			}
		}
		for (int j = 0; j < CharacterSkillIndex.Count; j++)
		{
			list.Add(Skill.TempSkill(CharacterSkill[j], PlayData.TSavedata.Party[CharacterSkillIndex[j]].GetBattleChar, PlayData.TempBattleTeam));
		}
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, CharSkillAdd, ScriptLocalization.System_Item.SkillAdd, back: true));
		base.UseButton1();
	}

	public void CharSkillAdd(SkillButton Mybutton)
	{
		if (PlayData.Soul >= 3)
		{
			Mybutton.Myskill.Master.Info.UseSoulStone(Mybutton.Myskill);
			UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
			EventDisable(base.Orderstrings[0]);
			PlayData.Soul -= 3;
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedSoulStone);
		}
	}

	private void LucySkillAdd(SkillButton skill)
	{
		if (PlayData.Soul >= 3)
		{
			PlayData.TSavedata.LucySkills.Add(skill.Myskill.MySkill.KeyID);
			UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
			PlayData.Soul -= 3;
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[1].transform, ScriptLocalization.UI_RandomEventUI.NeedSoulStone);
		}
	}

	public override void UseButton2()
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < LucySkill.Count; i++)
		{
			list.Add(Skill.TempSkill(LucySkill[i], PlayData.BattleLucy, PlayData.TempBattleTeam));
		}
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, LucySkillAdd, ScriptLocalization.System_Item.SkillAdd, back: true));
	}

	public override void UseButton3()
	{
		if (PlayData.Soul >= 1)
		{
			PlayData.Soul--;
			UIManager.InstantiateActive(UIManager.inst.EnforceUI).GetComponent<UI_Enforce>().Init(_Weak: false);
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[2].transform, ScriptLocalization.UI_RandomEventUI.NeedSoulStone);
		}
	}
}
