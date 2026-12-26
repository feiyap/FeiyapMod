public class B_S3_Pope_1_T : Buff
{
	public override void FixedUpdate()
	{
		int num = 0;
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.Master == BChar)
			{
				num++;
			}
		}
		base.PlusDamageTick = num * 3;
		base.FixedUpdate();
	}
}
