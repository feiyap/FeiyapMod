using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class RE_EatingKnowledge : RandomEventBaseScript
{
	public List<string> SkillLists = new List<string>();

	public override void EventInit()
	{
		base.EventInit();
		SkillReturn();
	}

	public void SkillReturn()
	{
		List<string> list = new List<string>();
		foreach (GDESkillData i in PlayData.ALLSKILLLIST)
		{
			if (PlayData.TSavedata.Party.Find((Character a) => a.KeyData == i.User) != null || !(i.User != "") || !(i.Category.Key != GDEItemKeys.SkillCategory_LucySkill) || !(i.Category.Key != GDEItemKeys.SkillCategory_DefultSkill) || !(i.User != GDEItemKeys.Character_LucyC) || i.NoDrop || i.Lock)
			{
				continue;
			}
			GDECharacterData gDECharacterData = new GDECharacterData(i.User);
			if (gDECharacterData != null)
			{
				if (!gDECharacterData.Lock)
				{
					list.Add(i.KeyID);
				}
				else if (SaveManager.IsUnlock(i.User, SaveManager.NowData.unlockList.UnlockCharacter))
				{
					list.Add(i.KeyID);
				}
			}
		}
		SkillLists.AddRange(list.Random(MainData.Key, 5));
	}

	public void FieldTargetClickDel1(AllyWindow Ally)
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < SkillLists.Count; i++)
		{
			list.Add(Skill.TempSkill(SkillLists[i], Ally.Info.GetBattleChar, PlayData.TempBattleTeam));
		}
		MasterAudio.PlaySound("BookFlip");
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, null, ScriptLocalization.System_Item.SkillAdd, back: true, ManaView: true, HideButtonView: true, ShowMySkillBtn: true));
	}

	public void FieldTargetClickDel2(AllyWindow Ally)
	{
		List<Skill> list = new List<Skill>();
		for (int i = 0; i < SkillLists.Count; i++)
		{
			list.Add(Skill.TempSkill(SkillLists[i], Ally.Info.GetBattleChar, PlayData.TempBattleTeam));
		}
		MasterAudio.PlaySound("BookFlip");
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: true, ManaView: true, HideButtonView: true, ShowMySkillBtn: true));
	}

	public override void UseButton1()
	{
		base.UseButton1();
		FieldAllyTargetOn(FieldTargetClickDel1);
	}

	public override void UseButton2()
	{
		base.UseButton1();
		FieldAllyTargetOn(FieldTargetClickDel2);
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		if (MyInven.InventoryItems[0] != null && MyInven.InventoryItems[0] is Item_Scroll)
		{
			Mybutton.Myskill.Master.Info.UseSoulStone(Mybutton.Myskill);
			UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
			if (MyInven.InventoryItems[0].StackCount > 0)
			{
				MyInven.DelItemStack(0);
			}
			else
			{
				MyInven.DelItem(0);
			}
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEvent.NeedScroll);
		}
	}
}
