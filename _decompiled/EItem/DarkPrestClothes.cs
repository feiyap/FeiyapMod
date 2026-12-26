using System.Collections;
using GameDataEditor;

namespace EItem;

public class DarkPrestClothes : EquipBase, IP_Draw
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Heal = 20;
		PlusStat.dod = 5f;
	}

	public IEnumerator Draw(Skill Drawskill, bool NotDraw)
	{
		if (!(BattleSystem.instance != null) || !(BChar != null))
		{
			yield break;
		}
		foreach (Skill skill in BChar.MyTeam.Skills)
		{
			if (skill.Master == BChar && skill.IsHeal && !skill.IsDamage && skill.ExtendedFind(GDEItemKeys.SkillExtended_DarkPrestClothes_Ex) == null && skill.MySkill.Target.Key == GDEItemKeys.s_targettype_ally)
			{
				skill.ExtendedAdd_Battle(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_DarkPrestClothes_Ex));
			}
		}
	}
}
