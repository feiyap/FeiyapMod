using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class S_TW_Red_R0 : Skill_Extended
{
	public bool flag2;

	public override void Init()
	{
		base.Init();
		flag2 = false;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		flag2 = false;
	}

	public override void FixedUpdate()
	{
		if (flag2 || !(MySkill.MyButton != null) || MySkill.BasicSkill || MySkill.MyButton.AlreadyWasted)
		{
			return;
		}
		bool flag = false;
		int num = -9;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == MySkill)
			{
				num = i;
			}
		}
		int mynum = -9;
		for (int j = 0; j < BattleSystem.instance.AllyTeam.Skills.Count; j++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[j].MySkill.KeyID == GDEItemKeys.Skill_S_TW_Blue_R0 && (j == num - 1 || j == num + 1))
			{
				mynum = j;
				flag = true;
				break;
			}
		}
		if (flag)
		{
			flag2 = true;
			BattleSystem.DelayInput(Effect(num, mynum));
		}
	}

	public IEnumerator Effect(int Mynum, int Mynum2)
	{
		yield return new WaitForSecondsRealtime(0.2f);
		if (Mynum < BattleSystem.instance.AllyTeam.Skills.Count && Mynum2 < BattleSystem.instance.AllyTeam.Skills.Count)
		{
			Skill skill = BattleSystem.instance.AllyTeam.Skills[Mynum];
			Skill skill2 = BattleSystem.instance.AllyTeam.Skills[Mynum2];
			if (skill.MyButton != null && !skill.MyButton.AlreadyWasted && skill2.MyButton != null && !skill2.MyButton.AlreadyWasted)
			{
				skill.Except();
				skill2.Except();
			}
		}
		List<BattleChar> list = new List<BattleChar>();
		list.AddRange(BattleSystem.instance.AllyTeam.AliveChars);
		list.Reverse();
		foreach (BattleChar item in list)
		{
			BattleSystem.instance.AllyTeam.Skills_Deck.Insert(0, Skill.TempSkill(GDEItemKeys.Skill_S_TW_Red_R0_0, item, BChar.MyTeam));
			yield return new WaitForFixedUpdate();
		}
	}
}
