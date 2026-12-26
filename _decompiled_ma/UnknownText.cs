using System;
using System.Collections;
using System.Globalization;
using System.Runtime.InteropServices;
using DG.Tweening;
using DarkTonic.MasterAudio;
using Dialogical;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UnknownText : UI
{
	public TextMeshProUGUI NowUseText;

	public string MaxText;

	public int TextIndex;

	public Transform Content;

	public bool SoundOff;

	[DllImport("user32.dll")]
	public static extern bool SetCursorPos(int X, int Y);

	private new void Start()
	{
	}

	private void Update()
	{
	}

	public IEnumerator LucyEnding1String()
	{
		if (SaveManager.NowData.storydata.MainStoryProgress == 2)
		{
			SaveManager.NowData.storydata.MainStoryProgress = 3;
		}
		PlayData.DreamWakeScene = true;
		MasterAudio.StopEverything();
		yield return new WaitForSecondsRealtime(1f);
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		yield return new WaitForSecondsRealtime(0.5f);
		NowUseText.text = "";
		SceneManager.UnloadSceneAsync("Battle");
		yield return new WaitForSecondsRealtime(2f);
		SceneManager.LoadScene("Field");
		yield return new WaitForSecondsRealtime(1f);
		SelfDestroy();
		PlayData.StoryPart = false;
		FieldSystem.instance.Playercontrol.Spinedata.CustomMaterialOverride.Clear();
		FieldSystem.instance.LucyRoomInit();
		SaveManager.savemanager.Save();
	}

	public IEnumerator FirstEndingString()
	{
		SaveManager.savemanager.Save();
		MaxText = ScriptLocalization.Story_Intro_0.UnknownText1;
		yield return new WaitForSecondsRealtime(4f);
		SoundOff = true;
		MasterAudio.StopEverything();
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(3f);
		NowUseText.text = "";
		yield return new WaitForSecondsRealtime(3f);
		UIManager.inst.UIcameraAni.Play("UIDefult");
		UIManager.inst.ForceFadeOut();
		yield return new WaitForSecondsRealtime(3f);
		UIManager.inst.TimeMoney.SetActive(value: false);
		UIManager.inst.PartyInven.gameObject.SetActive(value: false);
		if (PlayData.StoryPart)
		{
			SaveManager.NowData.TutorialEnd = true;
			PlayData.StoryPart = false;
		}
		SaveManager.savemanager.TempSave = new TempSaveData();
		SaveManager.DeleteOneSave();
		SceneManager.LoadScene("IntroScene", LoadSceneMode.Single);
		UIManager.inst.ForceFadeIn();
		UIManager.DestroyAllUI();
	}

	public IEnumerator IntroString1()
	{
		MasterAudio.PlaySound("Intro_Noise");
		UIManager.inst.UIcameraAni.Play("UI_TextGlitch");
		yield return new WaitForSecondsRealtime(3f);
		MaxText = ScriptLocalization.Story_Intro_0.UnknownText1;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(1.5f);
		NowUseText.text = "";
		yield return new WaitForSecondsRealtime(0.3f);
		NowUseText.text = "";
		TextIndex = 0;
		MaxText = ScriptLocalization.Story_Intro_0.UnknownText2;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(1.5f);
		NowUseText.text = "";
		yield return new WaitForSecondsRealtime(0.3f);
		NowUseText.text = "";
		TextIndex = 0;
		MaxText = ScriptLocalization.Story_Intro_0.UnknownText3;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(1.5f);
		NowUseText.text = "";
		yield return new WaitForSecondsRealtime(0.3f);
		NowUseText.text = "";
		TextIndex = 0;
		MaxText = ScriptLocalization.Story_Intro_0.UnknownText4;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(1.5f);
		NowUseText.text = "";
		yield return new WaitForSecondsRealtime(0.3f);
		NowUseText.text = "";
		TextIndex = 0;
		MaxText = ScriptLocalization.Story_Intro_0.UnknownText5;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(1.8f);
		UIManager.inst.UIcameraAni.Play("UI_TextGlitchEnd");
		yield return new WaitForSecondsRealtime(0.66f);
		MasterAudio.StopAllOfSound("Intro_Noise");
		yield return new WaitForSecondsRealtime(0.33f);
		SelfDestroy();
	}

	public IEnumerator IntroString2(Sprite LucySprite)
	{
		UIManager.inst.UIcameraAni.Play("UI_TextGlitch");
		yield return new WaitForSecondsRealtime(3f);
		DE_CutScene dE_CutScene = new DE_CutScene();
		dE_CutScene.FadeSpeed = 10f;
		dE_CutScene.CutSceneSprite = LucySprite;
		UIManager.inst.TextDialogue.CutBlack.SetActive(value: true);
		yield return StartCoroutine(dE_CutScene.EventOn());
		_2dxFX_DestroyedFX dest = UIManager.inst.TextDialogue.BG.gameObject.AddComponent<_2dxFX_DestroyedFX>();
		dest.Destroyed = 0f;
		MaxText = ScriptLocalization.Story_Intro_1.UnknownText1;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(1.5f);
		NowUseText.text = "";
		TextIndex = 0;
		UIManager.inst.UIcameraAni.Play("UIDefult");
		UIManager.inst.TextDialogue.BG.gameObject.SetActive(value: true);
		Content.gameObject.SetActive(value: false);
		yield return new WaitForSecondsRealtime(1.2f);
		DOTween.To(() => dest.Destroyed, delegate(float x)
		{
			dest.Destroyed = x;
		}, 1f, 1.5f);
		MasterAudio.PlaySound("low_whoosh");
		yield return new WaitForSecondsRealtime(1.8f);
		UIManager.inst.TextDialogue.BG.gameObject.SetActive(value: false);
		Content.gameObject.SetActive(value: true);
		UnityEngine.Object.Destroy(dest);
		UIManager.inst.UIcameraAni.Play("UI_TextGlitch");
		UIManager.inst.TextDialogue.CutBlack.SetActive(value: false);
		MaxText = ScriptLocalization.Story_Intro_1.UnknownText2;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(4f);
		UIManager.inst.UIcameraAni.Play("UIDefult");
		yield return FieldSystem.instance.StartCoroutine(UIManager.inst.FadeBlack_Out(10f));
		MasterAudio.StopAllOfSound("Intro_Noise");
		SelfDestroy();
	}

	public IEnumerator IntroString3()
	{
		MasterAudio.StopEverything();
		MasterAudio.PlaySound("DigitalNoise");
		UIManager.inst.UIcameraAni.Play("UI_TextGlitch");
		yield return new WaitForSecondsRealtime(1.5f);
		NowUseText.text = "";
		TextIndex = 0;
		MaxText = ScriptLocalization.Story_Intro_2.UnknownText1;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(3f);
		yield return new WaitForSecondsRealtime(0.3f);
		NowUseText.text = "";
		TextIndex = 0;
		MaxText = ScriptLocalization.Story_Intro_2.UnknownText2;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(5f);
		UIManager.inst.TextDialogue.CutBlack.SetActive(value: false);
		Content.gameObject.SetActive(value: false);
		MasterAudio.StopEverything();
		UIManager.inst.UIcameraAni.Play("UIDefult");
		SelfDestroy();
	}

	public IEnumerator NomalString(string st)
	{
		MaxText = st;
		MasterAudio.StopBus("SE");
		MasterAudio.MuteBus("BattleBGM");
		MasterAudio.MuteBus("BGM");
		MasterAudio.MuteBus("FieldBGM");
		MasterAudio.PlaySound("Noise 2");
		yield return new WaitForSecondsRealtime(0.5f);
		MasterAudio.StopBus("SE");
		yield return StartCoroutine(_TextOut());
		SelfDestroy();
		UIManager.InstantiateActiveAddressable(UIManager.inst.AR_PauseUI, AddressableLoadManager.ManageType.Stage).GetComponent<PauseWindow>().Buttons[2].Content.GetChild(0).GetComponent<TextMeshProUGUI>().color = Color.red;
	}

	public void TutorialString()
	{
		StartCoroutine(_TutorialString());
	}

	public IEnumerator _TutorialString()
	{
		MasterAudio.StopEverything();
		MasterAudio.PlaySound("Noise 2");
		yield return new WaitForSecondsRealtime(0.5f);
		MasterAudio.StopBus("SE");
		NowUseText.color = Color.red;
		MaxText = ScriptLocalization.System_Unknown.Tuto;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(2f);
		Application.Quit();
	}

	public IEnumerator _TextOut()
	{
		WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();
		float Next = Time.time;
		bool DelayTimeUse = false;
		float DelayTimeChange = 0f;
		while (MaxText != NowUseText.text && TextIndex != -1)
		{
			float num = 0.06f;
			if (MaxText.IndexOf('[', TextIndex) == TextIndex && MaxText.IndexOf(']', TextIndex) != -1)
			{
				string[] separator = new string[2] { "[", "]" };
				string text = MaxText;
				if (TextIndex != 0)
				{
					text = MaxText.Replace(MaxText.Remove(TextIndex), "");
				}
				string text2 = text.Split(separator, 4, StringSplitOptions.None)[1];
				if (text2.Contains("long"))
				{
					string[] separator2 = new string[2] { "long", "]" };
					string[] array = text2.Split(separator2, 3, StringSplitOptions.None);
					DelayTimeUse = true;
					DelayTimeChange = float.Parse(array[1], CultureInfo.InvariantCulture);
				}
				if (text2[0] == 't')
				{
					char[] separator3 = new char[2] { 't', ']' };
					num = float.Parse(text2.Split(separator3, 3)[1], CultureInfo.InvariantCulture);
				}
				int num2 = MaxText.IndexOf(']', TextIndex);
				MaxText = MaxText.Remove(TextIndex, num2 - TextIndex + 1);
			}
			if (Time.time >= Next)
			{
				Next = ((!DelayTimeUse) ? (Next + num) : (Next + DelayTimeChange));
				while (!(Time.time >= Next))
				{
					yield return waitForFixedUpdate;
				}
				NowUseText.text = NowUseText.text.Insert(TextIndex, MaxText[TextIndex].ToString());
				TextIndex++;
				bool flag = false;
				if (DelayTimeUse && DelayTimeChange == 0f)
				{
					flag = true;
				}
				if (!SoundOff && !flag)
				{
					MasterAudio.PlaySound("UnknownText");
				}
			}
			else
			{
				yield return waitForFixedUpdate;
			}
		}
		yield return new WaitForSecondsRealtime(1f);
	}

	public IEnumerator LucyFirstWakeup()
	{
		MaxText = ScriptLocalization.Story.LucyFirstWakeup_0;
		yield return new WaitForSecondsRealtime(3f);
		SoundOff = true;
		MasterAudio.StopEverything();
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(2f);
		NowUseText.text = "";
		MaxText = ScriptLocalization.Story.LucyFirstWakeup_1;
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(2f);
		UIManager.DestroyAllUI();
	}

	public IEnumerator Co_FirstDeath()
	{
		StartCoroutine(UIManager.inst.FadeBlack_Out(99f));
		yield return new WaitForSecondsRealtime(2.5f);
		MaxText = ScriptLocalization.Story.LucyFirstWakeup_0;
		yield return new WaitForSecondsRealtime(1f);
		SoundOff = true;
		MasterAudio.StopEverything();
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(1f);
		NowUseText.text = "";
		TextIndex = 0;
		MaxText = ScriptLocalization.Story.LucyFirstWakeup_1;
		yield return new WaitForSecondsRealtime(1f);
		SoundOff = true;
		MasterAudio.StopEverything();
		yield return StartCoroutine(_TextOut());
		yield return new WaitForSecondsRealtime(1.5f);
		NowUseText.text = "";
		TextIndex = 0;
		SelfDestroy();
	}
}
