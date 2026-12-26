using System.Collections.Generic;
using GameDataEditor;

public class S_Hein_8 : Skill_Extended
{
	private Buff Tempbuff;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", ((int)Misc.PerToNum(BChar.GetStat.maxhp, 50f)).ToString());
	}

	public override void AttackEffectSingle(BattleChar hit, SkillParticle SP, int DMG, int Heal)
	{
		if (Tempbuff != null)
		{
			Tempbuff.SelfDestroy();
		}
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		BChar.Damage(BChar, (int)Misc.PerToNum(BChar.GetStat.maxhp, 50f), Cri: false, Pain: true, NOEFFECT: true);
		SkillBasePlus.Target_BaseDMG = (BChar.HP - BChar.GetStat.maxhp) * 2 * -1;
		Tempbuff = Targets[0].BuffAdd(GDEItemKeys.Buff_B_Hein_8, BChar, hide: true);
		(Tempbuff as B_Hein_8).MainSkill = MySkill;
	}

	public override bool Terms()
	{
		if (BChar.HP <= 0)
		{
			return false;
		}
		return true;
	}
}
