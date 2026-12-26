using GameDataEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ArkReturnDoor : MonoBehaviour
{
	public void AckReturnDoor_Act()
	{
		if (StageSystem.instance.StageData.Key == GDEItemKeys.Stage_StageDemo_Tutorial)
		{
			SaveManager.savemanager.Save();
			SceneManager.UnloadSceneAsync("Field");
			StartCoroutine(LoadManager.Ins.LoadFade("Field"));
		}
		else
		{
			FieldSystem.instance.NextStage();
			StageSystem.instance.DemoNextStage.SetActive(value: false);
		}
	}
}
