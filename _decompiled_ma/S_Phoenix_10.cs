using GameDataEditor;

public class S_Phoenix_10 : Skill_Extended, IP_BattleStart_Ones
{
	public void BattleStart(BattleSystem Ins)
	{
		if (BChar.Info.Passive is P_Phoenix)
		{
			(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Add(GDEItemKeys.Skill_S_Phoenix_10_0);
			(BChar.Info.Passive as P_Phoenix).ChoiceListBattle.Add(GDEItemKeys.Skill_S_Phoenix_10_1);
		}
	}
}
