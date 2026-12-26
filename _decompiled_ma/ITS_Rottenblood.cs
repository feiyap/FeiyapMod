public class ITS_Rottenblood : Skill_Extended
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		int num = 0;
		foreach (BattleAlly ally in hit.BattleInfo.AllyList)
		{
			num += (int)Misc.NumToPer(ally.GetStat.maxhp, ally.Info.Hp);
		}
		num /= hit.BattleInfo.AllyList.Count;
		foreach (BattleAlly ally2 in hit.BattleInfo.AllyList)
		{
			ally2.Info.Hp = (int)Misc.PerToNum(ally2.GetStat.maxhp, num);
		}
	}
}
