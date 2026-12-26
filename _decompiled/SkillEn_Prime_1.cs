using GameDataEditor;

public class SkillEn_Prime_1 : Skill_Extended
{
	public override bool CanSkillEnforce(Skill MainSkill)
	{
		if (MainSkill.IsDamage && MainSkill.Master.Info.GetData.Role.Key != GDEItemKeys.CharRole_Role_Tank)
		{
			return true;
		}
		return false;
	}

	public override void FixedUpdate()
	{
		if (BChar.GetStat.Strength || BChar.BarrierHP >= 1 || BChar.MyTeam.partybarrier.BarrierHP >= 1)
		{
			IgnoreTaunt = true;
			PlusSkillPerFinal.Damage = 25;
		}
		else
		{
			IgnoreTaunt = false;
			PlusSkillPerFinal.Damage = 0;
		}
	}
}
