using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class B_PharosHighPriest_1_1 : Buff, IP_PlayerTurn_1
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", BattleChar.CalculationResult(BChar.GetStat.atk, 50, 0).ToString());
	}

	public void Turn1()
	{
		if (BattleSystem.instance.AllyTeam.AliveChars.Count >= 1)
		{
			BattleSystem.DelayInput(AllyAttack());
		}
		else
		{
			SelfDestroy();
		}
	}

	public IEnumerator AllyAttack()
	{
		List<BattleAlly> list = new List<BattleAlly>();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar != BChar)
			{
				list.Add(aliveChar as BattleAlly);
			}
		}
		if (list.Count != 0)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_PharosHighPriest_1_0, BChar, BChar.MyTeam);
			skill.FreeUse = true;
			yield return BattleSystem.instance.StartCoroutine(BattleSystem.instance.ForceAction(skill, list.Random(BChar.GetRandomClass().Main), UseButton: false, Debuff: true, Quick: false));
		}
		SelfDestroy();
	}
}
