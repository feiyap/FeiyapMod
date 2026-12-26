using GameDataEditor;

namespace EItem;

public class CrownofThorns : EquipBase
{
	public override void Init()
	{
		PlusPerStat.Heal = 20;
		PlusStat.dod = 5f;
		PlusPerStat.MaxHP = 5;
		PlusStat.DeadImmune = 40;
		base.Init();
	}

	public override void FixedUpdate()
	{
		if (!(BChar != null) || BChar.HP > 0)
		{
			return;
		}
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.Master == BChar && skill.TargetHeal >= 1 && skill.ExtendedFind("Extended_CrownofThorns") == null)
			{
				skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_CrownofThorns_Ex));
			}
		}
	}
}
