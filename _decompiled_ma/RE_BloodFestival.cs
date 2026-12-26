using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class RE_BloodFestival : RandomEventBaseScript
{
	public override void UseButton1()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) >= 1)
		{
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
			UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
			{
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom(),
				PlayData.GetPassiveRandom()
			});
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			EffectView.SimpleTextout(MyUI.ButtonList[0].transform, ScriptLocalization.UI_RandomEventUI.NeedKey);
		}
		base.UseButton1();
	}

	public override void UseButton2()
	{
		base.UseButton2();
		if (RandomManager.RandomPer(MainData.Key, 100, 50))
		{
			EventDisable(base.Orderstrings[0]);
		}
		else
		{
			List<Skill> list = new List<Skill>();
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyCurse_Heavy, PlayData.BattleLucy, PlayData.TempBattleTeam));
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LucyCurse_Late, PlayData.BattleLucy, PlayData.TempBattleTeam));
			list.Remove(list.Random(MainData.Key));
			SelectSkillList.NewSelectSkillList(back: false, ScriptLocalization.System_Item.SkillAdd, list, LucySkillGet, ManaView: true, HideButtonView: false);
			EventDisable(base.Orderstrings[1]);
		}
		UIManager.InstantiateActive(UIManager.inst.SelectItemUI).GetComponent<SelectItemUI>().Init(new List<ItemBase>
		{
			PlayData.GetPassiveRandom(),
			PlayData.GetPassiveRandom(),
			PlayData.GetPassiveRandom(),
			PlayData.GetPassiveRandom()
		});
	}

	public void LucySkillGet(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
	}
}
