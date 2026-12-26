using System.Collections;
using GameDataEditor;
using UnityEngine;

namespace EItem;

public class Revenger : EquipBase, IP_Hit, IP_Dodge
{
	public override void Init()
	{
		base.Init();
		PlusStat.AggroPer = 33;
		PlusStat.def = 25f;
		PlusStat.atk = 3f;
		PlusStat.dod = -15f;
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.SkillData.IsDamage && SP.UseStatus.Info.Ally != BChar.Info.Ally && !SP.SkillData.PlusHit)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Revenger, BChar);
		}
	}

	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (Char == BChar && SP.SkillData.IsDamage && SP.UseStatus.Info.Ally != BChar.Info.Ally && !SP.SkillData.PlusHit)
		{
			BChar.BuffAdd(GDEItemKeys.Buff_B_Revenger, BChar);
		}
	}

	public IEnumerator Wait()
	{
		yield return new WaitForSeconds(0.5f);
	}
}
