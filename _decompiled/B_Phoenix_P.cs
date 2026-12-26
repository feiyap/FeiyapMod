using System.Collections;

public class B_Phoenix_P : Buff, IP_PlayerTurn
{
	public override void Init()
	{
		base.Init();
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.StartCoroutine(PhoenixHunger());
		}
	}

	public IEnumerator PhoenixHunger()
	{
		yield return BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), BChar.Info.GetData.Text_Character[1], Event: true);
	}

	public override void BuffStat()
	{
		base.BuffStat();
		PlusStat.dod = -20f;
		PlusStat.DMGTaken = 20f;
	}

	public void Turn()
	{
		if (Misc.RandomPer(100, 50))
		{
			BattleSystem.instance.StartCoroutine(PhoenixHunger2());
		}
	}

	public IEnumerator PhoenixHunger2()
	{
		yield return BattleText.InstBattleTextAlly_Co(BChar.GetTopPos(), BChar.Info.GetData.Text_Character[2], Event: true);
	}
}
