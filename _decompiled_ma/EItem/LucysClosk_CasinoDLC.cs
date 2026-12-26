using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

namespace EItem;

public class LucysClosk_CasinoDLC : EquipBase, IP_ParticleOut_After_Global
{
	public override void Init()
	{
		PlusPerStat.Damage = 10;
		PlusPerStat.Heal = 10;
		PlusPerStat.MaxHP = 10;
		base.Init();
	}

	public IEnumerator ParticleOut_After_Global(Skill SkillD, List<BattleChar> Targets)
	{
		if (!SkillD.Master.NullCheck() && SkillD.Master.Info.Ally && SkillD.Master != BChar && (SkillD.PlusHit || SkillD.ExtendedFind("Lian_Ex_Counter") != null) && !BChar.BuffFind(GDEItemKeys.Buff_B_LucysClosk_CasinoDLC))
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_LucysClosk_CasinoDLC, BChar);
		}
		yield break;
	}
}
