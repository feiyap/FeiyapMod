using System.Collections.Generic;
using GameDataEditor;

public class B_LBossFirst_Phase3_Summon_T_HealStun_T : Buff, IP_PlayerTurn_1
{
	public void Turn1()
	{
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
		List<Skill> list2 = new List<Skill>();
		foreach (BattleChar item in list)
		{
			list2.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_Phase3_Summon_T_HealStun_T_0, item, item.MyTeam));
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, "", back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.CharData.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Phase3_Summon_T_HealStun_T_0, BChar);
	}
}
