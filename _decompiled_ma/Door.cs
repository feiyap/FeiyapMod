using System.Collections;
using DarkTonic.MasterAudio;
using UnityEngine;

public class Door : MonoBehaviour
{
	private void Start()
	{
	}

	private void Update()
	{
	}

	private IEnumerator StageEnter()
	{
		foreach (SoundGroupVariation allPlayingVariationsInBu in MasterAudio.GetAllPlayingVariationsInBus("Ambi"))
		{
			allPlayingVariationsInBu.FadeOutNow();
		}
		foreach (SoundGroupVariation allPlayingVariationsInBu2 in MasterAudio.GetAllPlayingVariationsInBus("BGM"))
		{
			allPlayingVariationsInBu2.FadeOutNow();
		}
		MasterAudio.FadeOutAllOfSound("bangjoo_side_loop", 4f);
		MasterAudio.FadeOutAllOfSound("bangjoo_side_ambience", 4f);
		yield return StartCoroutine(UIManager.inst.FadeSquare_Out());
		yield return new WaitForSeconds(1f);
		if (SaveManager.NowData.GameOptions.CasualMode && SaveManager.savemanager.TempSave != null && SaveManager.savemanager.TempSave.Party.Count != 0)
		{
			SaveManager.savemanager.OneSaveLoad();
			FieldSystem.LoadOneSaveMap();
			yield return new WaitForSeconds(3f);
		}
		else
		{
			FieldSystem.instance.StageStart();
			yield return new WaitForSeconds(3f);
		}
	}

	public void Trigger()
	{
		StartCoroutine(StageEnter());
	}
}
