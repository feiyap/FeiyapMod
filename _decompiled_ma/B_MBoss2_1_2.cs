using GameDataEditor;

public class B_MBoss2_1_2 : LucyBuff, IP_SkillUse_Team
{
	public override void Init()
	{
		base.Init();
		AllBuff = true;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
	}

	public void SkillUseTeam(Skill skill)
	{
		if (skill.MySkill.KeyID != GDEItemKeys.Skill_S_MBoss2_1_5 && !skill.Master.IsLucy)
		{
			SelfDestroy();
		}
	}
}
