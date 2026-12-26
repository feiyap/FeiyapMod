using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_Lucy_CasinoDLC_7 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		List<Skill> list = new List<Skill>();
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_CasinoDLC_7_0, MySkill.Master, MySkill.Master.MyTeam));
		list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Lucy_CasinoDLC_7_1, MySkill.Master, MySkill.Master.MyTeam));
		BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_7_0)
		{
			BattleSystem.instance.AllyTeam.Draw();
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_Lucy_CasinoDLC_7_1)
		{
			int num = ((PlayData.TSavedata._Gold >= 2000) ? 2000 : PlayData.TSavedata._Gold);
			PassiveBase passiveBase = BattleSystem.instance.BattleExtended.Find((PassiveBase i) => i is BE_Lucy_CasinoDLC_7);
			if (passiveBase == null)
			{
				passiveBase = new BE_Lucy_CasinoDLC_7();
				BattleSystem.instance.BattleExtended.Add(passiveBase);
			}
			(passiveBase as BE_Lucy_CasinoDLC_7).RecordStart(num, MySkill.CharinfoSkilldata, BattleSystem.instance.TurnNum);
			if (PlayData.TSavedata._Gold > 0)
			{
				PlayData.TSavedata._Gold -= num;
			}
		}
	}

	public override bool Terms()
	{
		if (MySkill.FreeUse)
		{
			return true;
		}
		if (BattleSystem.instance != null && BattleSystem.instance.BattleLogs.getLastSkill(isHandLogs: true, OnlyThisTurn: true, (BattleLog log) => log.isUsedinHand, (Skill skill) => !skill.FreeUse && !skill.PlusHit) != null)
		{
			return false;
		}
		return base.Terms();
	}
}
