using GameDataEditor;

public class AI_S4_Summoner : AI
{
	public override Skill SkillSelect(int ActionCount)
	{
		if (BattleSystem.instance.EnemyList.Find((BattleEnemy a) => a.Info.KeyData == GDEItemKeys.Enemy_S4_MagicDochi || a.Info.KeyData == GDEItemKeys.Enemy_S4_AngryDochi || a.Info.KeyData == GDEItemKeys.Enemy_S4_4thDochi) == null)
		{
			return BChar.Skills[0];
		}
		return BChar.Skills[1];
	}
}
