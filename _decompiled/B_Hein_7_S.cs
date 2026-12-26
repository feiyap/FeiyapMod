public class B_Hein_7_S : Buff
{
	public override void Init()
	{
		base.Init();
	}

	public override void FixedUpdate()
	{
		if (BattleSystem.instance != null && BChar != null)
		{
			int num = BChar.HP;
			if (num <= 0)
			{
				num = 0;
			}
			float per = (Misc.NumToPer(BChar.GetStat.maxhp, num) - 100f) * -1f;
			per = Misc.PerToNum(33f, per);
			PlusStat.HEALTaken = (int)per;
			PlusPerStat.Damage = (int)per;
		}
		base.FixedUpdate();
	}
}
