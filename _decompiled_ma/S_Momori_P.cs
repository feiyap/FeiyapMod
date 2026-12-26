using System.Collections.Generic;
using GameDataEditor;

public class S_Momori_P : Skill_Extended, IP_TurnEnd
{
	public int SaveDMG;

	public bool turn;

	public bool S_Momori_6effect;

	public override string DescExtended(string desc)
	{
		return base.DescExtended(desc).Replace("&a", SaveDMG.ToString()).Replace("&b", BChar.GetStat.maxhp.ToString());
	}

	public override void SkillUseSingle(Skill SkillD, List<BattleChar> Targets)
	{
		if (SaveDMG >= 1)
		{
			Buff buff = Targets[0].BuffAdd(GDEItemKeys.Buff_B_Momori_P_NoDead, BChar);
			Targets[0].Damage(BChar, SaveDMG, Cri: false, Pain: true);
			buff.SelfDestroy();
		}
		base.SkillUseSingle(SkillD, Targets);
	}

	public override void DiscardSingle(bool Click)
	{
		if (SaveDMG >= 1)
		{
			Buff buff = BChar.BuffAdd(GDEItemKeys.Buff_B_Momori_P_NoDead, BChar);
			BChar.Damage(BChar, SaveDMG, Cri: false, Pain: true);
			buff.SelfDestroy();
		}
	}

	public override bool Terms()
	{
		return turn;
	}

	public void TurnEnd()
	{
		turn = true;
	}
}
