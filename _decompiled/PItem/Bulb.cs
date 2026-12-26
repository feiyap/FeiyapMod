namespace PItem;

public class Bulb : PassiveItemBase, IP_TurnEnd, IP_BattleEnd, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		base.Stack = 0;
	}

	public void BattleEnd()
	{
		base.Stack = 0;
		base.Deactiveitem = false;
	}

	public void TurnEnd()
	{
		base.Stack = 0;
		base.Deactiveitem = false;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!base.Deactiveitem && skill.IsCreatedInBattle)
		{
			base.Stack++;
			ShinyEffect();
			if (base.Stack >= 2)
			{
				base.Deactiveitem = true;
				BattleSystem.instance.AllyTeam.Draw();
			}
		}
	}
}
