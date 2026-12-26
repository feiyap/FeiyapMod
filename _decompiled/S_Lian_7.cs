using GameDataEditor;

public class S_Lian_7 : Skill_Extended
{
	public override void SkillKill(SkillParticle SP)
	{
		if (BattleSystem.instance.EnemyTeam.AliveChar_GetInstance().Count != 0)
		{
			BattleSystem.instance.EnemyTeam.AliveChars.Random(BChar.GetRandomClass().Main).BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 110);
		}
	}
}
