using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

public class Extended_Reaper_Plushit : Skill_Extended, IP_ParticleOut_After
{
	public override void Init()
	{
		base.Init();
		PlusSkillStat.Penetration = 100f;
		if (BChar.BuffFind(GDEItemKeys.Buff_B_Boss_Reaper_P_1))
		{
			PlusSkillPerStat.Damage = BChar.BuffReturn(GDEItemKeys.Buff_B_Boss_Reaper_P_1).StackNum * 50;
		}
	}

	public IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)
	{
		if (SaveManager.NowData.GameOptions.Difficulty == 2)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Boss_Reaper_P_1, BChar);
		}
		yield return null;
	}
}
