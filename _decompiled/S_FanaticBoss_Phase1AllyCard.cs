using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_FanaticBoss_Phase1AllyCard : Skill_Extended, IP_Discard
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		BV_Fanatic battleValue = BattleSystem.instance.GetBattleValue<BV_Fanatic>();
		List<Skill> list = new List<Skill>();
		if (battleValue != null && !battleValue.DrawFlag)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_FanaticBoss_Phase1AllyCard_choice1, MySkill.Master, MySkill.Master.MyTeam));
		}
		if (battleValue != null && !battleValue.ManaFlag)
		{
			list.Add(Skill.TempSkill(GDEItemKeys.Skill_S_FanaticBoss_Phase1AllyCard_choice2, MySkill.Master, MySkill.Master.MyTeam));
		}
		if (list.Count >= 1)
		{
			BattleSystem.instance.EffectDelays.Enqueue(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.EffectSelect, back: false, ManaView: false, HideButtonView: true, ShowMySkillBtn: false, ShowFace: false));
		}
		else
		{
			P_FanaticBoss.BombAdd();
		}
	}

	public void Del(SkillButton Mybutton)
	{
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_FanaticBoss_Phase1AllyCard_choice1)
		{
			BattleSystem.instance.GetBattleValue<BV_Fanatic>().DrawFlag = true;
			BattleSystem.instance.AllyTeam.Draw(1);
		}
		if (Mybutton.Myskill.MySkill.KeyID == GDEItemKeys.Skill_S_FanaticBoss_Phase1AllyCard_choice2)
		{
			BattleSystem.instance.GetBattleValue<BV_Fanatic>().ManaFlag = true;
			BattleSystem.instance.AllyTeam.AP++;
		}
		P_FanaticBoss.BombAdd();
	}

	public override bool Terms()
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count >= 1 && BattleSystem.instance.AllyTeam.Skills[0] == MySkill)
		{
			return true;
		}
		return false;
	}

	public void Discard(bool Click, Skill skill, bool HandFullWaste)
	{
		Buff buff = BChar.BuffReturn(GDEItemKeys.Buff_B_FanaticBoss_FireHide);
		if (buff != null)
		{
			(buff as B_FanaticBoss_FireHide).CheckUPdate();
		}
	}
}
