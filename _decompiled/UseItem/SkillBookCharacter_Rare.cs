using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

namespace UseItem;

public class SkillBookCharacter_Rare : UseitemBase
{
	public override bool Use()
	{
		List<Skill> list = new List<Skill>();
		List<BattleAlly> battleallys = PlayData.Battleallys;
		BattleTeam tempBattleTeam = PlayData.TempBattleTeam;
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
				GDESkillData gDESkillData = PlayData.GetMySkills(PlayData.TSavedata.Party[i].KeyData, Rare: true).Random(RandomClassKey.RareSkill(i));
				if (gDESkillData != null)
				{
					list.Add(Skill.TempSkill(gDESkillData.KeyID, battleallys[i], tempBattleTeam));
				}
			}
		}
		if (list.Count == 0)
		{
			EffectView.SimpleTextout(FieldSystem.instance.TopWindow.transform, ScriptLocalization.System.CantRareSkill);
			return false;
		}
		foreach (Skill item in list)
		{
			if (!SaveManager.IsUnlock(item.MySkill.KeyID, SaveManager.NowData.unlockList.SkillPreView))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(item.MySkill.KeyID);
			}
		}
		PlayData.TSavedata.UseItemKeys.Add(GDEItemKeys.Item_Consume_SkillBookCharacter_Rare);
		MasterAudio.PlaySound("BookFlip");
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true));
		return true;
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.Info.UseSoulStone(Mybutton.Myskill);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
	}
}
