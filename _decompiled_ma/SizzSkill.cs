using GameDataEditor;

public class SizzSkill : Skill_Extended
{
	public P_Sizz_0 ReturnBuff
	{
		get
		{
			foreach (BattleAlly ally in BattleSystem.instance.AllyList)
			{
				if (ally.BuffFind(GDEItemKeys.Buff_P_Sizz_0))
				{
					return ally.BuffReturn(GDEItemKeys.Buff_P_Sizz_0) as P_Sizz_0;
				}
			}
			return null;
		}
	}
}
