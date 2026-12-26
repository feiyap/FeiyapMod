namespace PItem;

public class ShiningOrb : PassiveItemBase, IP_SkillUseHand_Team, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count <= 2 && base.Stack > 0)
		{
			base.Stack--;
			ShinyEffect();
			BattleSystem.instance.AllyTeam.AP++;
			if (base.Stack <= 0)
			{
				base.Deactiveitem = true;
			}
		}
	}

	public void Turn()
	{
		base.Stack = 3;
		base.Deactiveitem = false;
	}
}
