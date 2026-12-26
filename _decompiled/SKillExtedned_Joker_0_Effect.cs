using System.Collections.Generic;
using DarkTonic.MasterAudio;
using GameDataEditor;

public class SKillExtedned_Joker_0_Effect : Skill_Extended, IP_ParticleOut_Before
{
	private int Dmg;

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
		if (Targets[0].HP <= 0)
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
	}

	public void ParticleOut_Before(Skill SkillD, List<BattleChar> Targets)
	{
		Dmg = 0;
		if (Targets[0].BuffFind(GDEItemKeys.Buff_B_Common_Rest) || Targets[0].BuffFind(GDEItemKeys.Buff_B_Joker_1_T))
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
