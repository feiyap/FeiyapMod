using GameDataEditor;

public class B_Queen_0_T : Buff, IP_SkillUse_Target
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", base.Usestate_F.Info.Name);
	}

	public void AttackEffect(BattleChar hit, SkillParticle SP, int DMG, bool Cri)
	{
		if (DMG >= 1 && base.Usestate_F != null)
		{
			Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Queen_0_1, base.Usestate_F, BChar.MyTeam);
			skill.NotCount = true;
			skill.isExcept = true;
			skill.AutoDelete = 2;
			(skill.ExtendedFind("S_Queen_0_1") as S_Queen_0_1).Targetsave = BChar;
			BChar.MyTeam.Add(skill, NotDraw: true);
			SelfStackDestroy();
		}
	}

	public override void Init()
	{
		base.Init();
		PlusStat.Penetration = 25f;
		PlusStat.hit = 4f;
		PlusStat.Strength = true;
	}
}
