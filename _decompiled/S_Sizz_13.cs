using GameDataEditor;

public class S_Sizz_13 : Skill_Extended
{
	public override void SkillUseHand(BattleChar Target)
	{
		foreach (BattleChar aliveChar in BChar.MyTeam.AliveChars)
		{
			if (aliveChar.BuffFind(GDEItemKeys.Buff_P_Sizz_0) || aliveChar.BuffFind(GDEItemKeys.Buff_B_Sizz_10_T))
			{
				aliveChar.Heal(BChar, MySkill.TargetHeal, BChar.GetCri());
			}
		}
	}
}
