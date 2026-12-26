public class Bookofmoon_Ex : Skill_Extended
{
	private bool Use;

	public override void Init()
	{
		base.Init();
		NoClone = true;
	}

	public override void FixedUpdate()
	{
		if (BattleSystem.instance == null || BattleSystem.instance.AllyTeam == null || Use || MySkill.IsNowCasting)
		{
			return;
		}
		base.FixedUpdate();
		if (BattleSystem.instance.AllyTeam.Skills.Count != 0 && BattleSystem.instance.AllyTeam.Skills[BattleSystem.instance.AllyTeam.Skills.Count - 1] != MySkill)
		{
			SelfDestroy();
		}
		else if (MySkill.MySkill.Effect_Target != null)
		{
			if (MySkill.TargetDamageOriginal != 0)
			{
				SkillBaseFinal.Target_BaseDMG = 3;
			}
			else if (MySkill.TargetHealOriginal != 0)
			{
				SkillBaseFinal.Target_BaseHeal = 3;
			}
		}
	}

	public override void SkillUseHand(BattleChar Target)
	{
		Use = true;
	}
}
