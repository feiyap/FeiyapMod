using System.Collections.Generic;
using GameDataEditor;

public class P_Gunman : Buff, IP_PlayerTurn_1, IP_HPChange
{
	public AI_Gunman MainAI;

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (MainAI.Phase == 1 && BChar.HP <= 225)
		{
			BChar.Info.Hp = 225;
			MainAI.Phase = 2;
			BChar.BuffAdd(GDEItemKeys.Buff_B_GunmanBoss_Phase2, BChar);
		}
	}

	public override void FixedUpdate()
	{
		if (MainAI == null)
		{
			MainAI = (BChar as BattleEnemy).Ai as AI_Gunman;
		}
		base.FixedUpdate();
	}

	public void Turn1()
	{
		if (SaveManager.Difficalty != 2 || MainAI.Phase != 3)
		{
			return;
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
