using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

namespace UseItem;

public class SkillBookLucy_Rare : UseitemBase
{
	public override bool Use()
	{
		List<string> obj = new List<string>
		{
			PlayData.LucyRandomSkill(),
			PlayData.LucyRandomSkill(),
			PlayData.LucyRandomSkill(),
			PlayData.LucyRandomSkill()
		};
		List<Skill> list = new List<Skill>();
		foreach (string item in obj)
		{
			list.Add(Skill.TempSkill(item, PlayData.BattleLucy, PlayData.TempBattleTeam));
		}
		PlayData.TSavedata.UseItemKeys.Add(GDEItemKeys.Item_Consume_SkillBookLucy);
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, SkillAdd, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true, ShowFace: false));
		MasterAudio.PlaySound("BookFlip");
		return base.Use();
	}

	public void SkillAdd(SkillButton Mybutton)
	{
		PlayData.TSavedata.LucySkills.Add(Mybutton.Myskill.MySkill.KeyID);
		UIManager.inst.CharstatUI.GetComponent<CharStatV4>().SkillUPdate();
	}
}
