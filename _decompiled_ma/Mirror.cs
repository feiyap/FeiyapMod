using System.Collections;
using UnityEngine;

public class Mirror : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	public void NomalCostume()
	{
	}

	public void CatCostume()
	{
	}

	public void NeedCat()
	{
		if (!SaveManager.IsUnlock("skin_3"))
		{
			Dialogue.conversationOptionIsDisabled = true;
		}
	}

	public void ChangeCat()
	{
		FieldSystem.DelayInput(ChangeCat_());
	}

	public void ChangeNomal()
	{
		FieldSystem.DelayInput(ChangeNomal_());
	}

	public IEnumerator ChangeCat_()
	{
		yield return UIManager.inst.FadeBlack_Out();
		FieldSystem.instance.Playercontrol.Spinedata.initialSkinName = "skin_3";
		SaveManager.NowData.LucySkin = "skin_3";
		FieldSystem.instance.Playercontrol.Spinedata.Initialize(overwrite: true);
		FieldSystem.instance.LucyM.Skin.SkinUpdate();
		yield return new WaitForSecondsRealtime(1f);
		yield return UIManager.inst.FadeBlack_In();
	}

	public IEnumerator ChangeNomal_()
	{
		yield return UIManager.inst.FadeBlack_Out();
		FieldSystem.instance.Playercontrol.Spinedata.initialSkinName = "skin_1";
		SaveManager.NowData.LucySkin = "skin_1";
		FieldSystem.instance.Playercontrol.Spinedata.Initialize(overwrite: true);
		FieldSystem.instance.LucyM.Skin.SkinUpdate();
		yield return new WaitForSecondsRealtime(1f);
		yield return UIManager.inst.FadeBlack_In();
	}

	public void Test()
	{
		FieldSystem.instance.MainCamera.GetComponent<Animator>().Play("ClockTowerEnable");
	}
}
