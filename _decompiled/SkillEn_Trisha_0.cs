using System.Collections;
using GameDataEditor;

public class SkillEn_Trisha_0 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 1 && MainSkill.AP <= 3)
		{
			return true;
		}
		return false;
	}

	public override void SkillUseHand(BattleChar Target)
	{
		_ = MySkill.AP;
		if (MySkill.FreeUse)
		{
			return;
		}
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData == GDEItemKeys.Character_Trisha)
			{
				BattleSystem.DelayInput(Passive(MySkill.UsedApNum, aliveChar));
				break;
			}
		}
	}

	public IEnumerator Passive(int ApNum, BattleChar i)
	{
		for (int j = 0; j < ApNum; j++)
		{
			P_Trisha.TrishaPassive(i);
		}
		yield return null;
	}
}
