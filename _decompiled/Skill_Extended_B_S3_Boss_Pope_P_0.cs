using System.Collections.Generic;
using ChronoArkMod;
using GameDataEditor;

public class Skill_Extended_B_S3_Boss_Pope_P_0 : Skill_Extended
{
	public B_S3_Boss_Pope_P_0 MainBuff;

	private string OriginKey;

	public override void Init()
	{
		base.Init();
		MySkill.TeamAttack = true;
		OriginKey = new GDESkillData(MySkill.MySkill.KeyID).Target.Key;
		if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
		}
		if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_ally);
		}
		if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
		}
	}

	public override void SelfDestroy()
	{
		if (!OriginKey.IsNullOrEmpty())
		{
			MySkill.MySkill.Target = new GDEs_targettypeData(OriginKey);
		}
		base.SelfDestroy();
	}

	public override void UsedDeckInit()
	{
		base.UsedDeckInit();
		BattleExtended = false;
		SelfDestroy();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		BattleExtended = true;
		if (MainBuff == null || MainBuff.BChar.IsDead)
		{
			SelfDestroy();
		}
	}

	public override void SkillUseSingleAfter(Skill SkillD, List<BattleChar> Targets)
	{
		BattleSystem.instance.AllyTeam.Draw(SkillD.UsedApNum);
		MainBuff.Flag = false;
	}
}
