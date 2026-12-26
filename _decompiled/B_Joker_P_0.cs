using System.Collections;
using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;
using I2.Loc;

public class B_Joker_P_0 : Buff, IP_SkillUseHand_Team, IP_PlayerTurn_1
{
	public bool DrawFlag;

	private bool textflag;

	private bool CCFlag;

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.Master.IsLucyNoC)
		{
			return;
		}
		BattleChar battleChar = BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == GDEItemKeys.Enemy_S2_Joker);
		if (!(battleChar != null))
		{
			return;
		}
		battleChar.BuffAdd(GDEItemKeys.Buff_B_Joker_P, battleChar);
		Buff buff = battleChar.BuffReturn(GDEItemKeys.Buff_B_Joker_P);
		if (buff != null && buff.StackNum >= 4)
		{
			buff.SelfDestroy();
			skill.Master.Damage(battleChar, 8, Cri: false, Pain: false, NOEFFECT: true, 100);
			skill.Master.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, battleChar, hide: false, 150);
			if (!CCFlag)
			{
				CCFlag = true;
				BattleSystem.DelayInput(BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_Joker.CC));
			}
		}
	}

	public void Turn1()
	{
		if (BattleSystem.instance.TurnNum % 2 != 1)
		{
			return;
		}
		List<Skill> list = new List<Skill>();
		foreach (Skill item2 in BattleSystem.instance.AllyTeam.Skills_Deck)
		{
			if (item2.MySkill.KeyID != GDEItemKeys.Skill_S_Joker_0)
			{
				list.Add(item2);
			}
		}
		List<Skill> list2 = new List<Skill>();
		for (int i = 0; i < 3; i++)
		{
			if (list.Count == 0)
			{
				break;
			}
			Skill item = list.Random(BChar.GetRandomClass().Main);
			list2.Add(item);
			list.Remove(item);
		}
		if (list2.Count != 0)
		{
			BattleSystem.DelayInput(Turns(list2));
		}
	}

	public IEnumerator Turns(List<Skill> skills)
	{
		if (BattleSystem.instance.TurnNum == 1)
		{
			yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_Joker.Talk_0);
			yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_Joker.Talk_1);
			yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_Joker.Talk_2);
		}
		else if (BattleSystem.instance.TurnNum == 3)
		{
			yield return BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_Joker.Talk_4);
		}
		MasterAudio.PlaySound("Laugh_03");
		BattleSystem.DelayInput(BattleSystem.I_OtherSkillSelect(skills, Del, "......"));
	}

	public void Del(SkillButton Mybutton)
	{
		int index = Mybutton.Myskill.Master.MyTeam.Skills_Deck.FindIndex((Skill a) => a == Mybutton.Myskill);
		Mybutton.Myskill.Master.MyTeam.Skills_Deck.Insert(index, Skill.TempSkill(GDEItemKeys.Skill_S_Joker_0, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam));
		Mybutton.Myskill.Master.MyTeam.Skills_Deck.Remove(Mybutton.Myskill);
		if (!textflag)
		{
			BattleSystem.DelayInput(BattleText.InstBattleText_Co(BChar, ScriptLocalization.CharText_Enemy_Joker.Talk_3));
			textflag = true;
		}
	}
}
