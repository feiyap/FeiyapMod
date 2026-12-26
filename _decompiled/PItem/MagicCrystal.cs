namespace PItem;

public class MagicCrystal : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum != 3)
		{
			return;
		}
		ShinyEffect();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			skill.AP--;
		}
		base.Deactiveitem = true;
	}
}
