using UnityEngine;

public class StageCamp_RedWaste : CampUI
{
	public GameObject CampView;

	public StageCamp_Redmain mainob;

	private new void Start()
	{
		MainCampScript.Save = mainob.Save;
	}

	public void OpenUseItem()
	{
		UIManager.InstantiateActive(CampView).GetComponent<UI_Camp>().Main = this;
		isCrimson = true;
	}
}
