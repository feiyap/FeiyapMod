using UnityEngine;

public class TrueEnding_ClockTowerScene : MonoBehaviour
{
	public Dialogue TrueEnd_0;

	private void Start()
	{
		PlayData.IsSkip = false;
		FieldSystem.instance.Player.SetActive(value: false);
		UIManager.FieldUIOff();
		UIManager.inst.CallSkipNotice(14f);
	}

	private void Update()
	{
		UIManager.FieldUIOff();
	}

	public void TrueEnd_0Active()
	{
	}

	public void DialogueEnd()
	{
		FieldSystem.instance.MainCamera.gameObject.SetActive(value: true);
		UIManager.inst.PartyInven.gameObject.SetActive(value: true);
		UIManager.FieldUIOn();
		UIManager.inst.StartCoroutine(UIManager.inst.FadeBlack_In(0.5f));
		FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
		FieldSystem.instance.MiniMap.MapMode = false;
		if (!PlayData.TSavedata.IsReplay)
		{
			FieldSystem.instance.LucyM.gameObject.SetActive(value: true);
			FieldSystem.instance.GoMasterSDMap3();
		}
		else
		{
			FieldSystem.instance.GoMasterFinal3DMap_2();
		}
	}
}
