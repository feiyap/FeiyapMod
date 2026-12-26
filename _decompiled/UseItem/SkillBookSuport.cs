using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

namespace UseItem;

public class SkillBookSuport : UseitemBase
{
	public override bool CantTarget(Character CharInfo)
	{
		if (CharInfo.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
		{
			return false;
		}
		return true;
	}

	public override bool Use(Character CharInfo)
	{
		List<Skill> list = new List<Skill>();
		List<BattleAlly> battleallys = PlayData.Battleallys;
		BattleTeam tempBattleTeam = PlayData.TempBattleTeam;
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			if (CharInfo == PlayData.TSavedata.Party[i])
			{
				if (CharInfo.GetData.Role.Key == GDEItemKeys.CharRole_Role_Support)
				{
					List<GDESkillData> characterSkillNoOverLap = PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: false);
					for (int j = 0; j < characterSkillNoOverLap.Count; j++)
					{
						list.Add(Skill.TempSkill(characterSkillNoOverLap[j].KeyID, battleallys[i], tempBattleTeam));
					}
					continue;
				}
				List<GDESkillData> characterSkillNoOverLap2 = PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: false);
				List<GDESkillData> characterSkillNoOverLap3 = PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: true);
				characterSkillNoOverLap2 = BattleTeam.Shuffle(characterSkillNoOverLap2);
				characterSkillNoOverLap3 = BattleTeam.Shuffle(characterSkillNoOverLap3);
				for (int k = 0; k < 2; k++)
				{
					if (Misc.RandomPer(200, 1))
					{
						list.Add(Skill.TempSkill(characterSkillNoOverLap3.Dequeue().KeyID, battleallys[i], tempBattleTeam));
					}
					else
					{
						list.Add(Skill.TempSkill(characterSkillNoOverLap2.Dequeue().KeyID, battleallys[i], tempBattleTeam));
					}
				}
			}
			else if (CharInfo.GetData.Role.Key != GDEItemKeys.CharRole_Role_Support)
			{
				if (Misc.RandomPer(200, 1))
				{
					list.Add(Skill.TempSkill(PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: true).Random().KeyID, battleallys[i], tempBattleTeam));
				}
				else
				{
					list.Add(Skill.TempSkill(PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: false).Random().KeyID, battleallys[i], tempBattleTeam));
				}
			}
		}
		foreach (Skill item in list)
		{
			if (!SaveManager.IsUnlock(item.MySkill.KeyID, SaveManager.NowData.unlockList.SkillPreView))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(item.MySkill.KeyID);
			}
		}
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
		MasterAudio.PlaySound("BookFlip");
		return true;
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.Info.UseSoulStone(Mybutton.Myskill);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
	}
}
