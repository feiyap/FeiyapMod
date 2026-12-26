using I2.Loc;

public class P_TheDealer : Buff, IP_BattleStart_Ones, IP_Awake
{
	public static P_TheDealer instance;

	public bool isBlackJackFirst;

	public override void FixedUpdate()
	{
		base.FixedUpdate();
		if (B_CasinoGame.instance != null)
		{
			BattleSystem.instance.CantTurnEnd = true;
		}
		else
		{
			BattleSystem.instance.CantTurnEnd = false;
		}
	}

	public void Awake()
	{
		instance = this;
		isBlackJackFirst = true;
		B_CasinoGame.instance = null;
	}

	public void BattleStart(BattleSystem Ins)
	{
		BattleSystem.instance.StartCoroutine(BattleText.InstBattleText_Co(BChar, ScriptLocalization.Chartext_Enemy_Casino.BattleStart, targetlook: false, 0, 0f, NoWaitText: true));
	}
}
