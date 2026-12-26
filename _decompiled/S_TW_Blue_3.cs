using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;

public class S_TW_Blue_3 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		List<Skill> list = new List<Skill>();
		int num = 0;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills_Deck.Count; i++)
		{
			if (num >= 3)
			{
				break;
			}
			list.Add(BattleSystem.instance.AllyTeam.Skills_Deck[i]);
			num++;
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list, Del, ScriptLocalization.System_SkillSelect.TW_Blue_0));
	}

	private void Del(SkillButton Mybutton)
	{
		Mybutton.Myskill.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_TW_Blue_3_Ex));
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BChar != null && BChar is BattleAlly)
		{
			BattleAlly battleAlly = BChar as BattleAlly;
			if (BattleSystem.instance.AllyTeam.Skills.Find((Skill a) => a == MySkill) != null || (battleAlly.MyBasicSkill != null && battleAlly.MyBasicSkill.buttonData != null && battleAlly.MyBasicSkill.buttonData.CharinfoSkilldata == MySkill.CharinfoSkilldata))
			{
				APChange = 0;
			}
			else
			{
				APChange = 3;
			}
		}
	}

	public override void Init()
	{
		base.Init();
		if (BattleSystem.instance != null)
		{
			FixedUpdate();
		}
	}
}
