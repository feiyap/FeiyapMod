using GameDataEditor;

public class B_SilverStein_7_S : Buff, IP_SkillUseHand_Team
{
	public override void Init()
	{
		base.Init();
	}

	public void SKillUseHand_Team(Skill skill)
	{
		foreach (BattleEnemy enemy in BattleSystem.instance.EnemyList)
		{
			if (enemy.BuffFind(GDEItemKeys.Buff_B_SilverStein_P_1))
			{
				Extended_SilverStein_P_1 extended_SilverStein_P_ = new Extended_SilverStein_P_1();
				extended_SilverStein_P_.MySkill = new Skill();
				extended_SilverStein_P_.MySkill.Master = BChar;
				extended_SilverStein_P_.Num = 1;
				extended_SilverStein_P_.MoreShot = -1;
				extended_SilverStein_P_.Target = enemy;
				BattleSystem.DelayInput(extended_SilverStein_P_.ParticleOut_After(null, null));
				break;
			}
		}
	}
}
