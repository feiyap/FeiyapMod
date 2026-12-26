namespace PItem;

public class PM_Mana_2 : PassiveItemBase, IP_PlayerTurn_1
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public override void FixedUpdate()
	{
		if (!base.Deactiveitem && BattleSystem.instance.AllyTeam.AP <= 0)
		{
			BattleSystem.instance.AllyTeam.AP += 4;
			base.Deactiveitem = true;
			ShinyEffect();
		}
		base.FixedUpdate();
	}

	public void Turn1()
	{
		base.Deactiveitem = false;
	}
}
