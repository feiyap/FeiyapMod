using System.Collections.Generic;
using System.Linq;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

namespace UseItem;

public class SkillLock : UseitemBase
{
	public override bool Use(Character CharInfo)
	{
		MasterAudio.PlaySound("KeysJingle");
		List<Skill> list = new List<Skill>();
		list.AddRange(PlayData.Battleallys.First((BattleAlly v) => v.Info == CharInfo).Skills);
		list.RemoveAll((Skill v) => v.MySkill.Category.Key == GDEItemKeys.SkillCategory_DefultSkill || (PlayData.TSavedata.SpRule as SR_AllRandom).IsExistSkill(v));
		if (list.Count == 0)
		{
			CharInfo.TextOut(ScriptLocalization.System_Challenge_AllRandom.NoLockSkill);
			return false;
		}
		FieldSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, LockSkill, ScriptLocalization.System_Item.SkillAdd, back: false, ManaView: true, HideButtonView: true, ShowMySkillBtn: true));
		return true;
	}

	private void LockSkill(SkillButton Mybutton)
	{
		(PlayData.TSavedata.SpRule as SR_AllRandom).SkillAdd(Mybutton.Myskill.CharinfoSkilldata);
	}
}
