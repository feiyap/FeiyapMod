namespace EItem;

public class HalfMask : EquipBase, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
		PlusPerStat.Damage = 15;
		PlusPerStat.Heal = 15;
		PlusPerStat.MaxHP = 15;
	}

	public void SKillUseHand_Team(Skill skill)
	{
		if (!skill.Master.IsLucy && skill.Master != BChar)
		{
			Skill skill2 = skill.CloneSkill(Perfect: true, BChar);
			(BChar as BattleAlly).MyBasicSkill.SkillInput(skill2);
		}
	}
}
