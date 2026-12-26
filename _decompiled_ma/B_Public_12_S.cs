public class B_Public_12_S : Buff
{
	public bool Flag;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.IsHeal && skill.ExtendedFind("Extended_Public_12") == null)
			{
				Extended_Public_12 extended_Public_ = new Extended_Public_12();
				extended_Public_.MyBuff = this;
				skill.ExtendedAdd(extended_Public_);
			}
		}
	}
}
