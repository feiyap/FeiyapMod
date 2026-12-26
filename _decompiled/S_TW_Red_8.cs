using GameDataEditor;

public class S_TW_Red_8 : Skill_Extended, IP_TurnEnd, IP_BuffAdd
{
	public bool Flag;

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
		{
			Flag = true;
		}
	}

	public override bool Terms()
	{
		return Flag;
	}

	public void TurnEnd()
	{
		Flag = false;
	}
}
