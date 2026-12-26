using System.Collections.Generic;

public class Extended_Priest_6 : PriestPBase
{
	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		Buffremove(hit);
		if (PassiveDraw)
		{
			Buffremove(hit);
		}
	}

	public static void Buffremove(BattleChar hit)
	{
		List<Buff> list = new List<Buff>();
		foreach (Buff buff in hit.Buffs)
		{
			if (buff.BuffData.Debuff && !buff.BuffData.Cantdisable && !buff.BuffData.Hide && !buff.DestroyBuff)
			{
				list.Add(buff);
			}
		}
		if (list.Count != 0)
		{
			hit.BuffRemove(list.Random(hit.GetRandomClass().Main).BuffData.Key);
		}
	}
}
