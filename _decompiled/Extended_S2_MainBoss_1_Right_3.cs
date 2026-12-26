using System.Collections.Generic;
using GameDataEditor;

public class Extended_S2_MainBoss_1_Right_3 : Skill_Extended
{
	public override List<BattleChar> Special_Target()
	{
		List<BattleChar> list = new List<BattleChar>();
		for (int i = 2; i < 4; i++)
		{
			if (i < BattleSystem.instance.AllyTeam.Chars.Count && !BattleSystem.instance.AllyTeam.Chars[i].IsDead)
			{
				list.Add(BattleSystem.instance.AllyTeam.Chars[i]);
			}
		}
		return list;
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		base.AttackEffectSingle(hit, SP, DMG, Heal);
		hit.BuffAdd(GDEItemKeys.Buff_B_S2_Mainboss_1_LeftDebuff, BChar);
	}
}
