using System.Collections.Generic;
using DarkTonic.MasterAudio;

public class Extended_JokerCard_Enemy : Skill_Extended, IP_ParticleOut_Before
{
	private int Dmg;

	public override void SkillKill(SkillParticle SP)
	{
		if (RandomManager.RandomPer(BChar.GetRandomClass().Main, 100, 50))
		{
			MasterAudio.PlaySound("Laugh_02");
		}
		else
		{
			MasterAudio.PlaySound("Laugh_04");
		}
	}

	public void ParticleOut_Before(Skill SkillD, List<BattleChar> Targets)
	{
		Dmg = 0;
		if (Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: false).Count != 0)
		{
			Dmg += 15;
		}
		if (Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.DEBUFF, IsDisable: false).Count != 0)
		{
			Dmg += 15;
		}
		if (Targets[0].GetBuffs(BattleChar.GETBUFFTYPE.DOT, IsDisable: false).Count != 0)
		{
			Dmg += 15;
		}
		SkillBasePlus.Target_BaseDMG = Dmg;
		if (Dmg != 0)
		{
			IsDamage = true;
		}
	}
}
