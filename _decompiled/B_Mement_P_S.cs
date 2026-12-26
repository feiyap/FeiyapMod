using GameDataEditor;

public class B_Mement_P_S : Buff
{
	public override void Init()
	{
		base.Init();
		if (BattleSystem.instance != null && base.StackNum == 2)
		{
			BattleSystem.instance.AllyTeam.AP++;
			if (BattleSystem.instance.AllyTeam.LucyAlly.BuffFind(GDEItemKeys.Buff_B_Mement_LucyDraw_T))
			{
				BattleSystem.instance.AllyTeam.Draw();
			}
			SelfDestroy();
		}
	}
}
