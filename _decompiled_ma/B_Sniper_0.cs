using System.Collections.Generic;
using GameDataEditor;

public class B_Sniper_0 : Buff, IP_PlayerTurn_1
{
	public override void Init()
	{
		base.Init();
		PlusStat.Vanish = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance.EnemyTeam.AliveChars_Vanish.Count != 1)
		{
			PlusStat.Vanish = true;
		}
		else
		{
			PlusStat.Vanish = false;
		}
	}

	public void Turn1()
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			for (int i = 0; i < 2; i++)
			{
				BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Sniper_1, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
			}
		}
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
		List<Skill> list2 = new List<Skill>();
		foreach (BattleChar item in list)
		{
			list2.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Gunman_3, item, item.MyTeam));
		}
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(list2, Del, "", back: false, ManaView: false));
	}

	public void Del(SkillButton Mybutton)
	{
		Mybutton.CharData.BuffAdd(GDEItemKeys.Buff_B_Gunman_3_T, BChar);
	}
}
