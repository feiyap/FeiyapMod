using GameDataEditor;

public class AI_DeathBringer : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_B_Deathbringer_0_T))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			return BChar.Skills[0];
		}
		return BChar.Skills[1];
	}
}
