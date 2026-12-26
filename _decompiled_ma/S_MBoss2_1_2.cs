using System.Collections.Generic;
using GameDataEditor;

public class S_MBoss2_1_2 : Skill_Extended
{
	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (SaveManager.Difficalty != 2)
		{
			return;
		}
		int num = 0;
		int num2 = 1;
		for (int i = 0; i < BattleSystem.instance.AllyTeam.AliveChars.Count; i++)
		{
			if (BattleSystem.instance.AllyTeam.AliveChars[i].BuffFind(GDEItemKeys.Buff_B_Mboss2_1_P2))
			{
				num = i;
				num2 = BattleSystem.instance.AllyTeam.AliveChars[i].BuffReturn(GDEItemKeys.Buff_B_Mboss2_1_P2).StackNum;
				BattleSystem.instance.AllyTeam.AliveChars[i].BuffReturn(GDEItemKeys.Buff_B_Mboss2_1_P2).SelfDestroy();
				break;
			}
		}
		num++;
		if (BattleSystem.instance.AllyTeam.AliveChars.Count <= num)
		{
			num = 0;
		}
		int num3 = num2;
		for (int j = 0; j < num3; j++)
		{
			BattleSystem.instance.AllyTeam.AliveChars[num].BuffAdd(GDEItemKeys.Buff_B_Mboss2_1_P2, BChar);
		}
	}
}
