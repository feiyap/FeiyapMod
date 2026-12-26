namespace PItem;

public class BattleFlag : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum != 1)
		{
			return;
		}
		ShinyEffect();
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			ally.MyBasicSkill.buttonData.ExtendedAdd(new BattleFlag_Ex());
		}
		base.Deactiveitem = true;
	}
}
