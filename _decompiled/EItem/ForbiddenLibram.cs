using GameDataEditor;

namespace EItem;

public class ForbiddenLibram : EquipBase
{
	public override void Init()
	{
		PlusStat.cri = 5f;
		PlusPerStat.Heal = 15;
		base.Init();
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!(BattleSystem.instance != null))
		{
			return;
		}
		foreach (Skill skill in BattleSystem.instance.AllyTeam.Skills)
		{
			if (skill.Master == BChar && skill.IsHeal && skill.ExtendedFind("Extended_ForbiddenLibram") == null)
			{
				skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_ForbiddenLibram_Ex));
			}
		}
	}
}
