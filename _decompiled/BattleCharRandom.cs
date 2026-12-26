using System.Collections.Generic;

public class BattleCharRandom
{
	public RandomClass BaseRandomClass;

	public RandomClass Main;

	public RandomClass SkillSelect;

	public RandomClass Target;

	public RandomClass Speed;

	public RandomClass Dodge;

	public RandomClass HealCri;

	public RandomClass DeadImmune;

	public RandomClass DebuffHit;

	public RandomClass DamageCri;

	public Dictionary<string, RandomClass> CustomRandomClass = new Dictionary<string, RandomClass>();

	public BattleCharRandom(bool Ally)
	{
		RandomClass baseRandomClass = BattleRandom.AllyBase;
		if (!Ally)
		{
			baseRandomClass = BattleRandom.EnemyBase;
		}
		BaseRandomClass = RandomClass.CreateRandomClass(baseRandomClass);
		Main = RandomClass.CreateRandomClass(BaseRandomClass);
		SkillSelect = RandomClass.CreateRandomClass(BaseRandomClass);
		Target = RandomClass.CreateRandomClass(BaseRandomClass);
		Speed = RandomClass.CreateRandomClass(BaseRandomClass);
		Dodge = RandomClass.CreateRandomClass(BaseRandomClass);
		HealCri = RandomClass.CreateRandomClass(BaseRandomClass);
		DeadImmune = RandomClass.CreateRandomClass(BaseRandomClass);
		DebuffHit = RandomClass.CreateRandomClass(BaseRandomClass);
		DamageCri = RandomClass.CreateRandomClass(BaseRandomClass);
	}

	public void NextTurn()
	{
		if (BattleSystem.instance != null)
		{
			SkillSelect.setCounter(BattleSystem.instance.TurnNum * 20);
			Target.setCounter(BattleSystem.instance.TurnNum * 20);
			Speed.setCounter(BattleSystem.instance.TurnNum * 20);
		}
	}
}
