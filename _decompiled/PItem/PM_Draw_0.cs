namespace PItem;

public class PM_Draw_0 : PassiveItemBase, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		base.Stack = 0;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		base.Stack++;
		if (base.Stack >= 5)
		{
			BattleSystem.instance.AllyTeam.Draw();
			base.Stack = 0;
			ShinyEffect();
		}
	}
}
