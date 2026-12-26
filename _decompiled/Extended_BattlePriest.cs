using GameDataEditor;

public class Extended_BattlePriest : Skill_Extended
{
	public override void Init()
	{
		base.Init();
		if (new GDESkillData(MySkill.MySkill.KeyID).Target.Key == MySkill.MySkill.Target.Key)
		{
			if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally)
			{
				MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_enemy);
			}
			else if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_other)
			{
				MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_enemy);
			}
			else if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally)
			{
				MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_enemy);
			}
			else if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy)
			{
				MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
			}
			else if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_enemy)
			{
				MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_all_ally);
			}
			else if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy_PlusRandom)
			{
				MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
			}
			else if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_otherally)
			{
				MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_enemy);
			}
			else if (MySkill.MySkill.Target.Key == GDEItemKeys.s_targettype_random_enemy)
			{
				MySkill.MySkill.Target = new GDEs_targettypeData(GDEItemKeys.s_targettype_ally);
			}
			if (MySkill.MySkill.Effect_Target.DMG_Per >= 1 || MySkill.MySkill.Effect_Target.DMG_Base >= 1)
			{
				MySkill.MySkill.Effect_Target.HEAL_Per = MySkill.MySkill.Effect_Target.DMG_Per;
				MySkill.MySkill.Effect_Target.HEAL_Base = MySkill.MySkill.Effect_Target.DMG_Base;
				MySkill.MySkill.Effect_Target.DMG_Per = 0;
				MySkill.MySkill.Effect_Target.DMG_Base = 0;
			}
			else if (MySkill.MySkill.Effect_Target.HEAL_Per >= 1 || MySkill.MySkill.Effect_Target.HEAL_Base >= 1)
			{
				MySkill.MySkill.Effect_Target.DMG_Per = MySkill.MySkill.Effect_Target.HEAL_Per;
				MySkill.MySkill.Effect_Target.DMG_Base = MySkill.MySkill.Effect_Target.HEAL_Base;
				MySkill.MySkill.Effect_Target.HEAL_Per = 0;
				MySkill.MySkill.Effect_Target.HEAL_Base = 0;
				IgnoreTaunt = true;
			}
		}
	}

	public override void HandInit()
	{
		base.HandInit();
		if (MySkill.MySkill.Effect_Target.DMG_Per >= 1 || MySkill.MySkill.Effect_Target.DMG_Base >= 1)
		{
			IgnoreTaunt = true;
			PlusSkillPerStat.Heal = 30;
			IsHeal = true;
			IsDamage = false;
		}
		else if (MySkill.MySkill.Effect_Target.HEAL_Per >= 1 || MySkill.MySkill.Effect_Target.HEAL_Base >= 1)
		{
			PlusSkillPerStat.Damage = 30;
			IsHeal = false;
			IsDamage = true;
		}
	}
}
