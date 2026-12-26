using GameDataEditor;

public class Pierrot_Bat_AI : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		bool flag = false;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.BuffFind(GDEItemKeys.Buff_B_Pierrot_Bat_0_T))
			{
				flag = true;
			}
		}
		if (!flag)
		{
			if (RandomManager.RandomInt(BChar.GetRandomClass().SkillSelect, 0, 2) == 0)
			{
				return BChar.Skills[0];
			}
			return BChar.Skills[1];
		}
		if (!BChar.BuffFind(GDEItemKeys.Buff_B_Pierrot_Bat_2_S))
		{
			return BChar.Skills[2];
		}
		return BChar.Skills[1];
	}
}
