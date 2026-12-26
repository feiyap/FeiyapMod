using System.Collections;
using System.Collections.Generic;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public class S_Queen_7 : Skill_Extended
{
	private BattleText MyBT;

	private bool flag;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)(BChar.GetStat.reg * 1.4f)).ToString());
	}

	public override void Special_PointerEnter(BattleChar Char)
	{
		base.Special_PointerEnter(Char);
		Special_PointerExit();
		if (Char.Info.KeyData == GDEItemKeys.Character_Phoenix && Char.HP <= 0)
		{
			MyBT = BattleText.CustomText(Char.GetTopPos(), ScriptLocalization.UI_Skill.PhoenixText_1);
		}
	}

	public override bool Special_TargetSelectClick(BattleChar Char)
	{
		if (Char.Info.KeyData == GDEItemKeys.Character_Phoenix && Char.HP <= 0)
		{
			return false;
		}
		return base.Special_TargetSelectClick(Char);
	}

	public override void Special_PointerExit()
	{
		if (MyBT != null)
		{
			MyBT.End();
			MyBT = null;
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		base.SkillUseSingle(SkillD, Targets);
	}

	public IEnumerator Phoenix(BattleChar PhoenixChar)
	{
		if (PhoenixChar != null)
		{
			switch (Random.Range(0, 4))
			{
			case 0:
				yield return BattleText.InstBattleTextAlly_Co(PhoenixChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Queen_Phoenix_2).Name, Event: true);
				break;
			case 1:
				yield return BattleText.InstBattleTextAlly_Co(PhoenixChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Queen_Phoenix_3).Name, Event: true);
				break;
			case 2:
				yield return BattleText.InstBattleTextAlly_Co(PhoenixChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Queen_Phoenix_4).Name, Event: true);
				break;
			case 3:
				yield return BattleText.InstBattleTextAlly_Co(PhoenixChar, new GDESpecialKeyData(GDEItemKeys.SpecialKey_SPK_Queen_Phoenix_5).Name, Event: true);
				break;
			}
			yield return new WaitForSecondsRealtime(1f);
		}
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (flag)
		{
			return;
		}
		int num = hit.Damage(BChar, (int)(BChar.GetStat.reg * 1.4f), Cri: false, Pain: true);
		foreach (Buff buff in hit.GetBuffs(BattleChar.GETBUFFTYPE.CC, IsDisable: true))
		{
			buff.SelfDestroy();
		}
		BattleSystem.instance.AllyTeam.partybarrier.BarrierHP += num;
		if (hit.Info.KeyData == GDEItemKeys.Character_Phoenix)
		{
			BattleSystem.DelayInput(Phoenix(hit));
		}
	}
}
