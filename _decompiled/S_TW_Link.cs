public class S_TW_Link : Skill_Extended
{
	public Skill_Extended LinkEX;

	public virtual void LinkInit(Skill_Extended link)
	{
		LinkEX = link;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance != null && BattleSystem.instance.AllyTeam.Skills.Count >= 2 && BattleSystem.instance.AllyTeam.Skills[0] == MySkill && BattleSystem.instance.AllyTeam.Skills[1].ExtendedFind(LinkEX.Name) == null)
		{
			BattleSystem.instance.AllyTeam.Skills[1].ExtendedAdd(LinkEX);
			(LinkEX as S_TW_LinkedSkill).Linked(MySkill);
		}
	}
}
