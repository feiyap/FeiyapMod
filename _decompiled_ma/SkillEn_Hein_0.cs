public class SkillEn_Hein_0 : Skill_Extended
{
	public BattleChar Hein;

	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.AP >= 1)
		{
			return true;
		}
		return false;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance != null)
		{
			foreach (BattleChar aliveChar in BattleSystem.instance.AllyTeam.AliveChars)
			{
				if (aliveChar.HP <= 0)
				{
					if (MySkill.IsHeal)
					{
						APChange = -4;
					}
					else
					{
						APChange = -1;
					}
					return;
				}
			}
		}
		APChange = 0;
	}
}
