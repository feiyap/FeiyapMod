using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

namespace UseItem;

public class SkillBookInfinity : UseitemBase
{
	public override bool Use()
	{
		List<Skill> list = new List<Skill>();
		_ = PlayData.Battleallys;
		_ = PlayData.TempBattleTeam;
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			List<GDESkillData> list2 = new List<GDESkillData>();
			list2.AddRange(PlayData.GetCharacterSkillNoOverLap(PlayData.TSavedata.Party[i], Rare: false));
			list2 = list2.RandomSkill(PlayData.TSavedata.Party[i], 5);
			for (int j = 0; j < list2.Count; j++)
			{
				list.Add(Skill.TempSkill(list2[j].Key, PlayData.TSavedata.Party[i].GetBattleChar, PlayData.TempBattleTeam));
			}
		}
		if (list.Count >= 15)
		{
			Skill skill = list.Random(MyItem.itemkey);
			List<Skill_Extended> enforce = PlayData.GetEnforce(Weak: false, skill);
			skill.ExtendedAdd_Battle(enforce.Random(MyItem.itemkey));
		}
		foreach (Skill item in list)
		{
			if (!SaveManager.IsUnlock(item.MySkill.KeyID, SaveManager.NowData.unlockList.SkillPreView))
			{
				SaveManager.NowData.unlockList.SkillPreView.Add(item.MySkill.KeyID);
			}
		}
		PlayData.TSavedata.UseItemKeys.Add(GDEItemKeys.Item_Consume_SkillBookInfinity);
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: false, ShowMySkillBtn: true));
		MasterAudio.PlaySound("BookFlip");
		return base.Use();
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		Mybutton.Myskill.Master.Info.UseSoulStone(Mybutton.Myskill);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
	}
}
