namespace PItem;

public class RedBlossoms : PassiveItemBase, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void Turn()
	{
		if (BattleSystem.instance.TurnNum == 4)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(PlayData.LucyRandomSkill(), BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam), NotDraw: true);
			base.Deactiveitem = true;
		}
	}
}
