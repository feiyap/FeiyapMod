namespace EItem;

public class Analyticalscope : EquipBase, IP_DamageChange
{
	public int DamageChange(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View)
	{
		if (!SkillD.FreeUse && Target is BattleEnemy)
		{
			BattleEnemy battleEnemy = Target as BattleEnemy;
			if (battleEnemy.SkillQueue.Count != 0 && (battleEnemy.SkillQueue[0].CastSpeed == 0 || battleEnemy.SkillQueue[0].CastSpeed == 1))
			{
				Cri = true;
			}
		}
		return Damage;
	}

	public override void Init()
	{
		base.Init();
		PlusStat.hit = 7f;
		PlusPerStat.Damage = 15;
	}
}
