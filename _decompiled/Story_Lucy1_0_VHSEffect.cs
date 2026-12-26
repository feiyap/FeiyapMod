using GameDataEditor;
using Spine.Unity;
using UnityEngine;

public class Story_Lucy1_0_VHSEffect : MonoBehaviour
{
	public GameObject Fog;

	public SkeletonAnimation Lian;

	public void VHSEnd()
	{
		UIManager.inst.UIcameraAni.Play("UI_VHSEnd");
	}

	public void Fogon()
	{
		Fog.SetActive(value: true);
	}

	public void Battle()
	{
		FieldSystem.instance.BattleStart(new GDEEnemyQueueData(GDEItemKeys.EnemyQueue_Queue_Story_Witch), GDEItemKeys.BattleMaps_TestMap, NomalBattle: false, Curse: false, "", GDEItemKeys.Preset_LucyStory_WitchBattlePreset);
	}

	public void LianSpine()
	{
		Lian.loop = false;
		Lian.AnimationName = "Enemy";
	}
}
