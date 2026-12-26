using GameDataEditor;

public class AI_Joker : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.EnemyList.Count <= 2 && (BattleSystem.instance.TurnNum == 1 || BattleSystem.instance.TurnNum == 4 || BattleSystem.instance.TurnNum == 7))
		{
			return Skill.TempSkill(GDEItemKeys.Skill_S_Joker_2, BChar, BChar.MyTeam);
		}
		return base.SkillSelect(ActionCount);
	}
}
