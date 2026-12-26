using System.Linq;
using GameDataEditor;
using UnityEngine;

public class MasterMapFinal_StoryOnly2 : MonoBehaviour
{
	public Dialogue MainDialogue;

	private void Start()
	{
		UIManager.FieldUIOff();
		MainDialogue.Activate();
		FieldSystem.instance.Player.SetActive(value: false);
		UIManager.inst.CallSkipNotice(1f);
	}

	private void Update()
	{
	}

	public void EndBattleStart()
	{
		if (PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.ReturnToReplayUI();
			return;
		}
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_LastBoss_MasterBattle_2_StoryOnly), GDEItemKeys.BattleMaps_BattleMap_LastBattle, NomalBattle: false, Curse: false, "Noreward", "", NoGameover: true);
		FieldSystem.instance.OffOnBattle.Remove(FieldSystem.instance.OffOnBattle.First((GameObject v) => v.name == "Player"));
		FieldSystem.BattleAfterDel battleAfterDelegate = BattleAfterDialogue;
		FieldSystem.instance.BattleAfterDelegate = battleAfterDelegate;
	}

	public void BattleAfterDialogue()
	{
		FieldSystem.instance.GoMasterFinal3DMap_3();
	}
}
