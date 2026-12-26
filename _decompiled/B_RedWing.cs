using GameDataEditor;

public class B_RedWing : Buff, IP_Dodge
{
	public void Dodge(BattleChar Char, SkillParticle SP)
	{
		if (BChar.BuffFind(GDEItemKeys.Buff_B_RedWing) && Char == BChar)
		{
			BChar.BuffRemove(GDEItemKeys.Buff_B_RedWing);
		}
	}

	public override void Init()
	{
		base.Init();
		OnePassive = true;
		PlusStat.PerfectDodge = true;
	}
}
