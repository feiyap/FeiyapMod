using GameDataEditor;

public class B_ProgramMaster_LucyMain : LucyBuff
{
	public override void Init()
	{
		base.Init();
	}

	public override void BuffOneAwake()
	{
		base.BuffOneAwake();
		foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
		{
			if (aliveChar.Info.KeyData != GDEItemKeys.Character_Phoenix)
			{
				aliveChar.BuffAdd(GDEItemKeys.Buff_B_ProgramMaster_LucyMain_Ally, aliveChar);
			}
		}
	}
}
