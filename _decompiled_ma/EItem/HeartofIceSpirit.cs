using GameDataEditor;

namespace EItem;

public class HeartofIceSpirit : EquipBase, IP_Hit
{
	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		if (SP.UseStatus != null && !SP.UseStatus.Dummy && !SP.UseStatus.Info.Ally && Dmg >= 1)
		{
			SP.UseStatus.BuffAdd(GDEItemKeys.Buff_B_Common_Rest, BChar, hide: false, 33);
		}
	}

	public override void Init()
	{
		PlusStat.dod = -25f;
		PlusStat.hit = 10f;
		PlusPerStat.MaxHP = 15;
		PlusStat.spd = 2;
		PlusStat.def = 15f;
		base.Init();
	}
}
