using GameDataEditor;

public class SkillEn_Silver_1 : Skill_Extended
{
	public override void SkillUseHand(BattleChar Target)
	{
		BattleChar battleChar = null;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			if (ally.Info.KeyData == GDEItemKeys.Character_SilverStein)
			{
				battleChar = ally;
				break;
			}
		}
		if (!(battleChar != null))
		{
			return;
		}
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.BuffFind(GDEItemKeys.Buff_B_SilverStein_P_1))
			{
				Extended_SilverStein_P_1 extended_SilverStein_P_ = new Extended_SilverStein_P_1();
				extended_SilverStein_P_.MySkill = new Skill();
				extended_SilverStein_P_.MySkill.Master = battleChar;
				extended_SilverStein_P_.Num = 2;
				extended_SilverStein_P_.MoreShot = 0;
				extended_SilverStein_P_.Target = enemy;
				BattleSystem.DelayInput(extended_SilverStein_P_.ParticleOut_After(null, null));
				break;
			}
		}
	}
}
