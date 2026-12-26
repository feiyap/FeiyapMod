using GameDataEditor;

public class B_LBossFirst_Summons_CantDraw : Buff, IP_Awake
{
	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void Awake()
	{
		BattleSystem.instance.AllyTeam.LucyAlly.BuffAdd(GDEItemKeys.Buff_B_LBossFirst_Summons_CantDraw_Lucy, BChar);
	}
}
