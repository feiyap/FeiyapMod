using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class P_Armor_1 : Buff, IP_Hit, IP_DamageTake
{
	public override void Init()
	{
		PlusStat.PerfectShield = true;
		base.Init();
	}

	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (Dmg >= 1 && !SP.UseStatus.BuffFind(GDEItemKeys.Buff_B_Armor_0_T))
		{
			GameObject gameObject = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
			if (BChar.Info.Ally)
			{
				gameObject.transform.position = BChar.GetPos();
			}
			else
			{
				gameObject.transform.position = BChar.GetTopPos();
			}
			gameObject.GetComponent<EffectView>().TextOut(BChar.Info.Ally, ScriptLocalization.CharText_ArmorBoss.Guard);
			SelfDestroy(Fast: true);
		}
	}

	public void DamageTake(BattleChar User, int Dmg, bool Cri, ref bool resist, bool NODEF = false, bool NOEFFECT = false, BattleChar Target = null)
	{
		if (Dmg >= 1 && !NODEF)
		{
			GameObject gameObject = Misc.UIInst(BChar.BattleInfo.EffectViewOb);
			if (BChar.Info.Ally)
			{
				gameObject.transform.position = BChar.GetPos();
			}
			else
			{
				gameObject.transform.position = BChar.GetTopPos();
			}
			gameObject.GetComponent<EffectView>().TextOut(BChar.Info.Ally, ScriptLocalization.CharText_ArmorBoss.Guard);
			SelfDestroy(Fast: true);
		}
	}
}
