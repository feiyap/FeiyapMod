using GameDataEditor;

public class B_CursedMob_3 : B_CursedMob, IP_PlayerTurn
{
	public override void Dead()
	{
		BattleSystem.instance.AllyTeam.AP++;
		base.Dead();
	}

	public override void Uncurse()
	{
		base.Uncurse();
		BattleSystem.instance.AllyTeam.AP++;
	}

	public override void Init()
	{
		base.Init();
		BChar.Info.Name = "<color=red>" + new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_CursedMob_3).Name + " " + BChar.Info.Name + "</color>";
	}

	public void Turn()
	{
		BattleSystem.instance.AllyTeam.AP--;
	}
}
