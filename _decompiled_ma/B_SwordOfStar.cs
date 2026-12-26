using GameDataEditor;

public class B_SwordOfStar : Buff, IP_BuffAdd
{
	public void Buffadded(BattleChar BuffUser, BattleChar BuffTaker, Buff addedbuff)
	{
		if (addedbuff.BuffData.BuffTag.Key == "Debuff" || addedbuff.BuffData.BuffTag.Key == "CrowdControl")
		{
			Skill skill = new Skill();
			skill.Init(new GDESkillData(GDEItemKeys.Skill_S_SwordOfStar), BChar, BChar.MyTeam);
			skill.PlusHit = true;
			skill.ExtendedAdd(Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_SwordOfStar_Ex));
			BChar.UseSkill(skill, BuffTaker);
		}
	}
}
