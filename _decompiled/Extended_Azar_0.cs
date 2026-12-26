using System.Collections;
using GameDataEditor;
using UnityEngine;

public class Extended_Azar_0 : Skill_Extended
{
	public override void SkillUseHand(BattleChar Target)
	{
		int num = -5;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.Skills[i] == MySkill)
			{
				num = i;
				break;
			}
		}
		if (num > 0)
		{
			Azar_Ex_0.Add(BattleSystem.instance.AllyTeam.Skills[num - 1], BChar);
		}
		if (num >= 0 && num <= BattleSystem.instance.AllyTeam.Skills.Count - 1)
		{
			Azar_Ex_0.Add(BattleSystem.instance.AllyTeam.Skills[num + 1], BChar);
		}
	}

	public static void AzarSwordAdd_InOder(BattleChar main, Skill Except, int num = 2)
	{
		BattleSystem.DelayInput(Del(main, Except, num));
	}

	private static IEnumerator Del(BattleChar main, Skill Except, int num)
	{
		yield return new WaitForFixedUpdate();
		for (int j = 0; j < num; j++)
		{
			Azar_Ex_0 azar_Ex_ = Skill_Extended.DataToExtended(new GDESkillExtendedData(GDEItemKeys.SkillExtended_Azar_Ex_0)) as Azar_Ex_0;
			azar_Ex_.MasterChar = main;
			for (int i = 0; i < BattleSystem.instance.AllyTeam.Skills.Count; i++)
			{
				if (BattleSystem.instance.AllyTeam.Skills[i].ExtendedFind(GDEItemKeys.SkillExtended_Azar_Ex_0) == null && BattleSystem.instance.AllyTeam.Skills[i] != Except)
				{
					BattleSystem.instance.AllyTeam.Skills[i].ExtendedAdd(azar_Ex_);
					break;
				}
			}
			yield return new WaitForFixedUpdate();
		}
	}
}
