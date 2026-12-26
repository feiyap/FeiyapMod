using System.Collections;
using GameDataEditor;
using UnityEngine;

public class P_S4_Guard : Buff, IP_Hit, IP_PlayerTurn
{
	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (BChar.Info.Ally != SP.UseStatus.Info.Ally && Dmg >= 1 && !SP.SkillData.PlusHit)
		{
			if (base.StackNum >= 3)
			{
				BattleSystem.DelayInput(AttackTwice());
			}
			BChar.BuffAdd(GDEItemKeys.Buff_P_S4_Guard, BChar);
		}
	}

	public void Turn()
	{
		if (base.StackNum > 1)
		{
			for (int i = 0; i < base.StackNum - 1; i++)
			{
				SelfStackDestroy();
			}
		}
	}

	public IEnumerator AttackTwice()
	{
		Skill MainSkill = ((BChar.Info.KeyData == GDEItemKeys.Enemy_S4_Guard_0) ? Skill.TempSkill(GDEItemKeys.Skill_S_S4_Guard_0_1, BChar, BChar.MyTeam) : ((!(BChar.Info.KeyData == GDEItemKeys.Enemy_S4_Guard_1)) ? Skill.TempSkill(GDEItemKeys.Skill_S_S4_Guard_2_1, BChar, BChar.MyTeam) : Skill.TempSkill(GDEItemKeys.Skill_S_S4_Guard_1_1, BChar, BChar.MyTeam)));
		BattleChar Tempchar = BattleSystem.instance.AllyList.Random(BChar.GetRandomClass().Main);
		BChar.ParticleOut(MainSkill, Tempchar);
		yield return new WaitForSecondsRealtime(0.35f);
		BChar.ParticleOut(MainSkill, Tempchar);
	}
}
