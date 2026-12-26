using GameDataEditor;

public class SkillEn_Azar_1 : Skill_Extended
{
	public override void SkillUseHand(BattleChar Target)
	{
		BattleSystem.instance.AllyTeam.LucyChar.BuffAdd(GDEItemKeys.Buff_B_SkillEn_Azar_1, BChar);
	}
}
