using GameDataEditor;

public class B_Azar_T_4 : Buff, IP_Hit
{
	public override string DescExtended()
	{
		return base.DescExtended().Replace("&a", ((int)(base.Usestate_L.GetStat.atk * 0.45f + 1f)).ToString());
	}

	public override void Init()
	{
		base.Init();
		PlusStat.def = 33f;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg >= 1)
		{
			for (int i = 0; i < BattleSystem.instance.EnemyList.Count; i++)
			{
				Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_Azar_2_Plus, base.Usestate_L, BChar.MyTeam);
				skill.PlusHit = true;
				skill.FreeUse = true;
				base.Usestate_L.ParticleOut(skill, BattleSystem.instance.EnemyList[i]);
			}
			SelfStackDestroy();
		}
	}
}
