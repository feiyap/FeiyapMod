using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Trisha_6 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill("S_Trisha_6_0", MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill("S_Trisha_6_1", MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == "S_Trisha_6_0")
		{
			List<Skill> lastSkillList = BattleSystem.instance.BattleLogs.getLastSkillList(10, isLogHand: true, OnlyThisTurn: true, (BattleLog log) => log.WhoUse.Info.Ally && !log.WhoUse.IsLucyNoC && !log.WhoUse.Dummy && log.WhoUse != BChar && log.isUsedinHand, (Skill skill) => !skill.FreeUse && !skill.MySkill.Rare && skill.IsDamage);
			List<Skill> list = new List<Skill>();
			foreach (Skill item in lastSkillList)
			{
				list.Add(item.CloneSkill(Perfect: true, BChar, null, NewCharinfo: true));
			}
			BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del1, ScriptLocalization.System_SkillSelect.CreateSkill));
		}
		if (!(Mybutton.Myskill.MySkill.KeyID == "S_Trisha_6_1"))
		{
			return;
		}
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			aliveChar.BuffAdd("B_Trisha_6", BChar);
		}
	}

	public void Del1(SkillButton Mybutton)
	{
		BattleSystem.instance.AllyTeam.Add(Mybutton.Myskill, NotDraw: true);
	}
}
