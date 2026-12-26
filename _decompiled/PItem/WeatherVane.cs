namespace PItem;

public class WeatherVane : PassiveItemBase, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		MyItem.IsUseStack = true;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		MyItem.UseStackNum++;
		if (MyItem.UseStackNum >= 8)
		{
			ShinyEffect();
			MyItem.UseStackNum = 0;
			BattleSystem.instance.AllyTeam.AP++;
		}
	}
}
