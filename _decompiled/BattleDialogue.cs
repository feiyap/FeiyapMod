using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using DarkTonic.MasterAudio;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class BattleDialogue : BattleDialogue_Sample
{
	public List<Dialogue> Dialogues = new List<Dialogue>();

	public Sprite Lucy1;

	public Sprite Lucy2;

	public Sprite Lucy3;

	private void Start()
	{
		MasterAudio.PlaySound("04 Hope for Existence (Boss intro)");
		BattleSystem.instance.lucyM.Skin.GetComponent<Image>().sprite = Lucy1;
		foreach (BattleAlly ally in BattleSystem.instance.AllyList)
		{
			ally.Info.OriginStat.atk -= 7f;
		}
	}

	private void Update()
	{
	}

	public void LucyEndingLast()
	{
		UIManager.inst.StartCoroutine(WitchSceneEnd());
	}

	public IEnumerator WitchSceneEnd()
	{
		if (PlayData.TSavedata.IsReplay)
		{
			UIManager.inst.FadeBlack_Out(99f);
			yield return new WaitForSeconds(0.3f);
			SceneManager.UnloadSceneAsync("Battle");
			foreach (GameObject item in FieldSystem.instance.OffOnBattle)
			{
				item.SetActive(value: true);
			}
			FieldSystem.instance.FieldMap.SetActive(value: true);
			yield return new WaitForSeconds(1f);
			PlayData.StoryPart = false;
			FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
			FieldSystem.instance.ReturnToReplayUI();
		}
		else
		{
			UnknownText component = UIManager.InstantiateActive(UIManager.inst.UnknownText).GetComponent<UnknownText>();
			yield return UIManager.inst.StartCoroutine(component.LucyEnding1String());
		}
	}

	public void SoundChange1()
	{
		SaveManager.savemanager.MainAudio.DOSetFloat("BGMCutoff", 3000f, 7f);
		SaveManager.savemanager.MainAudio.DOSetFloat("BGMPitch", 0.8f, 5f);
		MasterAudio.PlaySound("BlackFogDarkAmi");
		BattleSystem.instance.lucyM.Skin.GetComponent<Image>().sprite = Lucy2;
		BattleSystem.instance.lucyM.Skin.GetComponent<_2dxFX_Jelly>().enabled = true;
	}

	public void SoundChange2()
	{
		SaveManager.savemanager.MainAudio.DOSetFloat("BGMCutoff", 1800f, 7f);
		SaveManager.savemanager.MainAudio.DOSetFloat("BGMPitch", 0.5f, 5f);
	}

	public void SoundChange3()
	{
		SaveManager.savemanager.MainAudio.DOSetFloat("BGMCutoff", 0f, 5f);
		SaveManager.savemanager.MainAudio.DOSetFloat("BGMPitch", 0.5f, 5f);
		MasterAudio.FadeOutAllOfSound("BlackFogDarkAmi", 5f);
	}

	public void SoundNomal()
	{
		SaveManager.AudioInit();
	}
}
