using GameDataEditor;
using UnityEngine;

public class BetaBossTest : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Battle()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_TestQueue), GDEItemKeys.BattleMaps_BattleMap_King, NomalBattle: false, Curse: false, "Noreward");
	}
}
