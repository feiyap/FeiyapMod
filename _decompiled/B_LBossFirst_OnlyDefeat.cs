using System.Collections;
using GameDataEditor;
using UnityEngine;

public class B_LBossFirst_OnlyDefeat : Buff, IP_DamageTake, IP_PlayerTurn_1
{
	public int DummyNum;

	public override void Init()
	{
		base.Init();
		PlusStat.HideHP = true;
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		BChar.Info.Hp = BChar.GetStat.maxhp - 5;
	}

	public void Turn1()
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count < 10)
		{
			int num = 9 - BattleSystem.instance.AllyTeam.Skills.Count;
			for (int i = 0; i < num; i++)
			{
				BattleSystem.DelayInput(dummyAdd());
			}
		}
	}

	public IEnumerator dummyAdd()
	{
		yield return new WaitForFixedUpdate();
		if (BattleSystem.instance.AllyTeam.Skills.Count < 10)
		{
			if (DummyNum >= BattleSystem.instance.AllyTeam.AliveChars.Count)
			{
				DummyNum = 0;
			}
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_LBossFirst_DummyCard_Onlydefeat, BattleSystem.instance.AllyTeam.AliveChars[DummyNum], BattleSystem.instance.AllyTeam), NotDraw: true);
			DummyNum++;
		}
	}
}
