using System.Collections;
using GameDataEditor;

public class P_Mement : Passive_Char, IP_SkillUseHand_Team, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		BChar.BuffAdd(GDEItemKeys.Buff_B_Mement_P_0, BChar);
	}

	public void SKillUseHand_Team(Skill skill)
	{
		BattleSystem.DelayInputAfter(Del(skill));
	}

	private IEnumerator Del(Skill skill)
	{
		if (skill.ExtendedFind("SkillEn_Mement_0") != null)
		{
			BChar.MyTeam.BasicSkillRefill(BChar, BChar.BattleBasicskillRefill);
		}
		else if (skill.UsedApNum >= 1 && skill.ExtendedFind("Mement_Ex_0") == null)
		{
			BChar.MyTeam.BasicSkillRefill(BChar, BChar.BattleBasicskillRefill);
		}
		yield break;
	}
}
