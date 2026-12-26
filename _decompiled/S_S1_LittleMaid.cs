using GameDataEditor;

public class S_S1_LittleMaid : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		Skill skill = Skill.TempSkill(GDEItemKeys.Skill_S_S1_LittleMaid_0_Lucy, BattleSystem.instance.AllyTeam.LucyChar, BattleSystem.instance.AllyTeam);
		skill.ExtendedAdd_Battle(new S_S1_LittleMaid_0_Lucy_BattleNoUse());
		BattleSystem.instance.AllyTeam.Add(skill, NotDraw: true);
		PlayData.TSavedata.LucySkills.Add(GDEItemKeys.Skill_S_S1_LittleMaid_0_Lucy);
	}
}
