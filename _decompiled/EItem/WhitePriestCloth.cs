using GameDataEditor;

namespace EItem;

public class WhitePriestCloth : EquipBase, IP_AllSkillAddExtended
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15;
		PlusStat.dod = 5f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!(BattleSystem.instance != null) || !(BChar != null))
		{
			return;
		}
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.Master == BChar && skill.ExtendedFind(GDEItemKeys.SkillExtended_WhitePriestCloth_Ex) == null && skill.IsDamage && (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_onetarget))
			{
				skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_WhitePriestCloth_Ex));
			}
		}
	}

	public void AllskilladdExtended(Skill MainSkill)
	{
		if (MainSkill.Master == BChar && MainSkill.ExtendedFind("WhitePriestCloth_Ex") == null && MainSkill.MySkill.Target.Key == GDEItemKeys.s_targettype_enemy && !MainSkill.BasicSkill && MainSkill.IsDamage)
		{
			MainSkill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_WhitePriestCloth_Ex));
		}
	}
}
