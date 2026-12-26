using System.Collections.Generic;

public class EnemyTeam : BattleTeam
{
	public List<BattleEnemy> NowActionList = new List<BattleEnemy>();

	public BattleEnemy DummyCharEnemy;

	public bool IsInit;

	public override BattleChar DummyChar
	{
		get
		{
			InitDummyCharEnemy();
			return DummyCharEnemy;
		}
	}

	private void InitDummyCharEnemy()
	{
		if (DummyCharEnemy == null)
		{
			DummyCharEnemy = new BattleEnemy();
			DummyCharEnemy.Dummy = true;
			DummyCharEnemy.Info.OriginStat.hit = 100f;
		}
	}

	public override void init(List<BattleChar> InputChars, bool Field = false)
	{
		UpdateEnemyList();
		DummyCharEnemy = BattleSystem.instance.gameObject.AddComponent<BattleEnemy>();
		DummyCharEnemy.enabled = false;
		DummyCharEnemy.Info.Ally = false;
		DummyCharEnemy.MyTeam = this;
		DummyCharEnemy.BattleInfo = BattleSystem.instance;
		DummyCharEnemy.Dummy = true;
		DummyCharEnemy.Info.OriginStat.hit = 100f;
		BattleRandom.CreateRandomClass(DummyCharEnemy);
	}

	public void UpdateEnemyList()
	{
		if (!IsInit)
		{
			IsInit = true;
			init(null);
			return;
		}
		foreach (BattleChar @char in Chars)
		{
			@char.MyTeam = this;
		}
	}

	public override void OneUpdate()
	{
	}

	public override void MyTurn()
	{
	}

	public override void NewTurn()
	{
		List<BattleChar> aliveChars = GetAliveChars();
		for (int i = 0; i < aliveChars.Count; i++)
		{
			aliveChars[i].ActionCount = 1 + aliveChars[i].Info.PlusActCount.Count;
			aliveChars[i].NewTurn();
		}
		foreach (IP_EnemyNewTurn item in BattleSystem.instance.IReturn<IP_EnemyNewTurn>())
		{
			item?.EnemyNewTurn();
		}
	}
}
