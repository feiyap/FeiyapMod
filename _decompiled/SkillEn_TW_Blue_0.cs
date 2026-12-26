using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class SkillEn_TW_Blue_0 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 2)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.DelayInputAfter(buff());
	}

	public IEnumerator buff()
	{
		BattleChar battleChar = null;
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_B_TW_Blue_2_T))
			{
				flag = true;
				break;
			}
			if (ally.Info.KeyData == GDEItemKeys.Character_TW_Blue)
			{
				battleChar = ally;
			}
		}
		if (!flag)
		{
			if (battleChar != null)
			{
				BattleSystem.instance.AllyTeam.AliveChars.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_TW_Blue_2_T, battleChar);
			}
			else
			{
				BattleSystem.instance.AllyTeam.AliveChars.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_TW_Blue_2_T, BChar);
			}
		}
		yield return null;
	}
}
