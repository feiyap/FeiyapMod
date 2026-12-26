namespace PItem;

public class ShadowOrb : PassiveItemBase, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (BattleSystem.instance.AllyTeam.Skills.Count <= 2)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.Draw();
		}
	}
}
