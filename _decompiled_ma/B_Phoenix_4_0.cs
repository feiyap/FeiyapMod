using GameDataEditor;

public class B_Phoenix_4_0 : Buff, IP_HPChange, IP_Awake
{
	public override void Init()
	{
		base.Init();
		PlusStat.DeadImmune = 100;
	}

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (!base.Usestate_F.BuffFind(GDEItemKeys.Buff_B_Phoenix_4_S))
		{
			SelfDestroy();
		}
	}

	public void HPChange(BattleChar Char, bool Healed)
	{
		if (BChar.Recovery <= 0)
		{
			BChar.Recovery = 1;
		}
		if (BChar.HP <= 0)
		{
			BChar.HP = 1;
		}
	}

	public void Awake()
	{
		if (BChar.Recovery <= 0)
		{
			BChar.Recovery = 1;
		}
		if (BChar.HP <= 0)
		{
			BChar.HP = 1;
		}
	}
}
