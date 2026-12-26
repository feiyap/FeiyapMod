using GameDataEditor;

public class B_Blade_2 : Buff, IP_Hit
{
	public void Hit(SkillParticle SP, int Dmg, bool Cri)
	{
		BChar.BuffRemove(GDEItemKeys.Buff_B_Blade_2);
	}

	public override void Init()
	{
		base.Init();
		PlusStat.def = 60f;
		PlusStat.cri = 100f;
	}
}
