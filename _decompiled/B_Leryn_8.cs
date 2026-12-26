using GameDataEditor;

public class B_Leryn_8 : Buff
{
	public override void Init()
	{
		base.Init();
		LucySkillExBuff = (BuffSkillExHand)Skill_Extended.DataToExtended(GDEItemKeys.SkillExtended_Leryn_8_Ex);
	}

	public override bool CanSkillBuffAdd(Skill AddedSkill, int Index)
	{
		if (Index == 0 && BattleSystem.instance.AllyTeam.Skills.Count <= 5)
		{
			return true;
		}
		return false;
	}
}
