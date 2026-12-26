using System.Collections.Generic;
using GameDataEditor;

namespace EItem;

public class SacredNecklace : EquipBase, IP_SkillUse_User
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = -10;
		PlusStat.hit = -3f;
		PlusPerStat.Heal = 10;
	}

	public void SkillUse(Skill SkillD, List<BattleChar> Targets)
	{
		if (!SkillD.FreeUse && !SkillD.BasicSkill && SkillD.IsHeal && SkillD.ExtendedFind("Extended_SacredNecklace") == null && RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 40))
		{
			Skill skill = SkillD.CloneSkill(Perfect: true, BChar, null, NewCharinfo: true);
			skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SacredNecklace_Ex));
			BChar.MyTeam.Add(skill, NotDraw: true);
		}
	}
}
