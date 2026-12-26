using GameDataEditor;

public class RE_MaidsHouse : RandomEventBaseScript
{
	public override void UseButton1()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_S1_MaidHouse), StageSystem.instance.StageData.BattleMap.Key, NomalBattle: false);
		ChangeDesc(base.Orderstrings[0], buttonoff: true);
		EventDisable();
	}
}
