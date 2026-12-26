using GameDataEditor;

namespace EItem;

public class DarkCross : EquipBase
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = 15;
		PlusStat.HIT_DEBUFF = 15f;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (BattleSystem.instance == null)
		{
			return;
		}
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.Master == BChar && (skill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_otherally || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_self || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_ally || skill.MySkill.Target.Key == GDEItemKeys.s_targettype_all_onetarget) && skill.ExtendedFind("Extended_DarkCross") == null)
			{
				skill.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_DarkCross_Ex));
			}
		}
	}
}
