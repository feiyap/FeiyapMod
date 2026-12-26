using GameDataEditor;

public class S_Queen_1 : Skill_Extended
{
	public override void SkillKill(SkillParticle SP)
	{
		BattleSystem.instance.AllyTeam.Add(Skill.TempSkill(GDEItemKeys.Skill_S_Queen_1, BChar, BChar.MyTeam), NotDraw: true);
	}
}
