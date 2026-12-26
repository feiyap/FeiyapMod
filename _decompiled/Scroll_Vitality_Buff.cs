using System.Collections.Generic;
using GameDataEditor;

public class Scroll_Vitality_Buff : Buff, IP_PlayerTurn
{
	public void Turn()
	{
		for (int i = 0; i < base.StackNum; i++)
		{
			List<GDESkillData> list = new List<GDESkillData>();
			foreach (GDESkillData item in PlayData.ALLSKILLLIST)
			{
				if (item.User == "Lucy" && !item.NoDrop)
				{
					list.Add(item);
				}
			}
			BattleSystem.DelayInput(BattleSystem.instance.SkillRandomUseIenum(BattleSystem.instance.AllyTeam.LucyChar, Skill.TempSkill(list.Random(BChar.GetRandomClass().Main).KeyID, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), Debuff: false, Quick: false, UseButton: false));
		}
		SelfDestroy();
	}
}
