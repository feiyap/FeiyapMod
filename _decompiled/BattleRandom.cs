using System.Collections.Generic;
using GameDataEditor;

public static class BattleRandom
{
	public static RandomClass BaseRandomClass;

	public static RandomClass Main;

	public static RandomClass DeckShuffle;

	public static RandomClass Curse;

	public static RandomClass AllyBase;

	public static RandomClass EnemyBase;

	public static RandomClass PriestDraw;

	public static RandomClass PassiveItem;

	public static RandomClass UseItem;

	public static RandomClass CrimsonDraw;

	public static RandomClass TeamCri;

	public static Dictionary<BattleChar, BattleCharRandom> CharRandom = new Dictionary<BattleChar, BattleCharRandom>();

	public static BattleCharRandom NullCharRandom;

	public static void init()
	{
		CharRandom.Clear();
		BaseRandomClass = RandomClass.CreateRandomClass(RandomSave.Instance.getRandomClass(RandomClassKey.InBattle));
		Main = RandomClass.CreateRandomClass(BaseRandomClass);
		DeckShuffle = RandomClass.CreateRandomClass(BaseRandomClass);
		Curse = RandomClass.CreateRandomClass(BaseRandomClass);
		AllyBase = RandomClass.CreateRandomClass(BaseRandomClass);
		EnemyBase = RandomClass.CreateRandomClass(BaseRandomClass);
		PriestDraw = RandomClass.CreateRandomClass(BaseRandomClass);
		PassiveItem = RandomClass.CreateRandomClass(BaseRandomClass);
		UseItem = RandomClass.CreateRandomClass(BaseRandomClass);
		CrimsonDraw = RandomClass.CreateRandomClass(BaseRandomClass);
		TeamCri = RandomClass.CreateRandomClass(BaseRandomClass);
	}

	public static void NextTurn()
	{
		PriestDraw.setCounter(BattleSystem.instance.TurnNum * 20);
		foreach (BattleCharRandom value in CharRandom.Values)
		{
			value.NextTurn();
		}
	}

	public static void CreateRandomClass(BattleChar battleChar)
	{
		BattleCharRandom value = new BattleCharRandom(battleChar.Info.Ally);
		CharRandom.TryAddOrUpdateValue(battleChar, value);
	}

	public static BattleCharRandom GetRandomClass(this BattleChar battleChar)
	{
		if (battleChar == null)
		{
			if (NullCharRandom == null)
			{
				NullCharRandom = new BattleCharRandom(Ally: true);
			}
			return NullCharRandom;
		}
		if (!CharRandom.ContainsKey(battleChar))
		{
			CreateRandomClass(battleChar);
		}
		CharRandom.TryGetValue(battleChar, out var value);
		return value;
	}

	public static BattleCharRandom GetRandomClass(this BattleEnemy battleEnemy)
	{
		return ((BattleChar)battleEnemy).GetRandomClass();
	}

	public static BattleCharRandom GetRandomClass(this BattleAlly battleAlly)
	{
		return ((BattleChar)battleAlly).GetRandomClass();
	}

	public static int Test()
	{
		return new List<int> { 0, 1, 2, 3, 4 }.Random(Skill.TempSkill("???").Master.GetRandomClass().Main);
	}
}
