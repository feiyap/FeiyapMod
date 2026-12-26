using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

namespace UseItem;

public class SkillBookCharacter : UseitemBase
{
	public override bool Use()
	{
		_ = PlayData.TSavedata.Party.Count;
		List<Skill> list = new List<Skill>();
		List<BattleAlly> battleallys = PlayData.Battleallys;
		BattleTeam tempBattleTeam = PlayData.TempBattleTeam;
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			if (PlayData.TSavedata.SpRule != null && PlayData.TSavedata.SpRule.RuleChange.SkillBookPlusNum >= 1)
			{
				List<GDESkillData> list2 = new List<GDESkillData>();
				list2.AddRange(PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: false).RandomSkill(PlayData.TSavedata.Party[i], PlayData.TSavedata.SpRule.RuleChange.SkillBookPlusNum + 1));
				foreach (GDESkillData item in list2)
				{
					list.Add(Skill.TempSkill(item.KeyID, battleallys[i], tempBattleTeam));
				}
			}
			else
			{
				list.Add(Skill.TempSkill(PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: false).RandomSkill(PlayData.TSavedata.Party[i]).KeyID, battleallys[i], tempBattleTeam));
			}
		}
		foreach (Skill item2 in list)
		{
			if (!SaveManager.IsUnlock(item2.MySkill.KeyID, SaveManager.NowData.unlockList.SkillPreView))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(item2.MySkill.KeyID);
			}
		}
		PlayData.TSavedata.UseItemKeys.Add(GDEItemKeys.Item_Consume_SkillBookCharacter);
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true));
		MasterAudio.PlaySound("BookFlip");
		return true;
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.Info.UseSoulStone(Mybutton.Myskill);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
	}
}
