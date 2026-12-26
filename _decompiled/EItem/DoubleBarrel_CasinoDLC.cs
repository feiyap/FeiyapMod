using System.Collections;
using System.Collections.Generic;
using GameDataEditor;

namespace EItem;

public class DoubleBarrel_CasinoDLC : EquipBase, IP_DamageChange_sumoperation, IP_ParticleOut_After
{
	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusStat.hit = 3f;
		PlusStat.RES_CC = 20f;
		PlusStat.Penetration = 10f;
	}

	public IEnumerator ParticleOut_After(Skill SkillD, List<BattleChar> Targets)
	{
		if (SkillD.Master == BChar && (SkillD.PlusHit || SkillD.ExtendedFind("Lian_Ex_Counter") != null))
		{
			Buff buff = BChar.BuffReturn(GDEItemKeys.Buff_B_DoubleBarrel);
			if (buff == null || buff.StackNum < buff.BuffData.MaxStack)
			{
				BChar.BuffAdd(GDEItemKeys.Buff_B_DoubleBarrel, BChar);
			}
		}
		yield break;
	}

	public void DamageChange_sumoperation(Skill SkillD, BattleChar Target, int Damage, ref bool Cri, bool View, ref int PlusDamage)
	{
		if (SkillD.Master == BChar && !Target.Info.Ally && (SkillD.PlusHit || SkillD.ExtendedFind("Lian_Ex_Counter") != null))
		{
			PlusDamage += 4;
		}
	}
}
