using GameDataEditor;
using UnityEngine;

public class BattleDochiTemp : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void StartBattle()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_TestQueue), GDEItemKeys.BattleMaps_BattleMap_King, NomalBattle: false, Curse: false, "Noreward");
	}
}
