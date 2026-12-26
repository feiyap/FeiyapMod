using GameDataEditor;

public class B_Lucy_33_SwimDLC : Buff, IP_BuffAdd
{
	public override void Init()
	{
		base.Init();
	}

	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (!BuffTaker.Info.Ally && addedbuff.BuffData.Key != GDEItemKeys.Buff_B_Lucy_33_SwimDLC_T && addedbuff.BuffData.BuffTag.Key == GDEItemKeys.BuffTag_DOT)
		{
			BuffTaker.BuffAdd(GDEItemKeys.Buff_B_Lucy_33_SwimDLC_T, BattleSystem.instance.AllyTeam.LucyChar);
		}
	}
}
