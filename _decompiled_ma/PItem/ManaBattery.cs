namespace PItem;

public class ManaBattery : PassiveItemBase, IP_SkillUseHand_Team, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		MyItem.IsUseStack = true;
		MyItem.UseStackNum = 1;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (skill.UsedApNum >= 3 && MyItem.UseStackNum >= 1)
		{
			ShinyEffect();
			BattleSystem.instance.AllyTeam.AP++;
			MyItem.UseStackNum--;
		}
	}

	public void Turn()
	{
		MyItem.UseStackNum = 1;
	}
}
