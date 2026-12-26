using System.Collections;
using System.Text;
using DarkTonic.MasterAudio;
using I2.Loc;
using TMPro;
using UnityEngine;

public class AzarCutscene : MonoBehaviour
{
	public GameObject Illust;

	private GameObject ingame;

	public Animator Lightani;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void CutOpen()
	{
		UIManager.inst.TextDialogue.Pause();
		StartCoroutine(_CutOpen());
	}

	public IEnumerator _CutOpen()
	{
		yield return new WaitForSecondsRealtime(0.8f);
		ingame = Object.Instantiate(Illust, UIManager.inst.FadeUp.transform);
		ingame.transform.SetAsFirstSibling();
		yield return new WaitForSecondsRealtime(0.8f);
		UIManager.inst.TextDialogue.Play();
	}

	public IEnumerator _CutExit()
	{
		yield return new WaitForSecondsRealtime(0.8f);
		ingame.GetComponent<Animator>().Play("IllustCutScene_Off");
		yield return new WaitForSecondsRealtime(0.8f);
		UIManager.inst.TextDialogue.Play();
	}

	public void CutExit()
	{
		UIManager.inst.TextDialogue.Pause();
		StartCoroutine(_CutExit());
	}

	public void dest()
	{
		Object.Destroy(base.gameObject);
	}

	public void Light()
	{
		Lightani.SetBool("On", value: true);
		MasterAudio.PlaySound("NeckLight");
	}

	public void Unlight()
	{
		Lightani.SetBool("On", value: false);
	}

	public void memstart(DialogueUI dialogue)
	{
		dialogue.FlashEffect.Play("Dialogue_LucyStackMemory");
		MasterAudio.PlaySound("Tinnitus");
		MasterAudio.PlaySound("TVNoise");
	}

	public void Event2()
	{
		UIManager.inst.TextDialogue.PauseOnStnading();
		StartCoroutine(TurnToblood());
	}

	public void EventEnd()
	{
		UIManager.inst.TextDialogue.Pause();
		StartCoroutine(eventend());
	}

	public void BGOff()
	{
		MasterAudio.FadeBusToVolume("FieldBGM", 0f, 2f);
	}

	public void BGOn()
	{
		MasterAudio.PlaySound("CA_Field01_2");
		MasterAudio.PlaySound("Ambi_Garden");
		MasterAudio.PlaySound("CA_Battle01");
		MasterAudio.SetBusVolumeByName("BattleBGM", 0f);
		MasterAudio.FadeBusToVolume("FieldBGM", 1f, 1f);
	}

	public void Auto()
	{
		StartCoroutine(_Auto());
	}

	public void Test()
	{
		Debug.Log("테스트");
	}

	public void Intro1Test()
	{
		StartCoroutine(Intro1TestCo());
	}

	private IEnumerator Intro1TestCo()
	{
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		yield return new WaitForSecondsRealtime(0.8f);
		UnknownText component = UIManager.InstantiateActive(UIManager.inst.UnknownText).GetComponent<UnknownText>();
		yield return StartCoroutine(component.IntroString3());
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		yield return new WaitForSecondsRealtime(1f);
	}

	public IEnumerator _Auto()
	{
		yield return new WaitForFixedUpdate();
		MasterAudio.PlaySound("Insidious Reverse");
		string lucyTell_ = ScriptLocalization.Story.LucyTell_1;
		StringBuilder stringBuilder = new StringBuilder();
		for (int i = 0; i < 350; i++)
		{
			stringBuilder.Append(lucyTell_);
		}
		UIManager.inst.TextDialogue.MaxText += stringBuilder.ToString();
		yield return new WaitForSecondsRealtime(1f);
		UIManager.inst.TextDialogue.DelayTimeUse = true;
		UIManager.inst.TextDialogue.DelayTimeChange = 0.025f;
		yield return new WaitForSecondsRealtime(0.5f);
		UIManager.inst.TextDialogue.DelayTimeChange = 0.012f;
		yield return new WaitForSecondsRealtime(1f);
		UIManager.inst.TextDialogue.DelayTimeChange = 0.006f;
		yield return new WaitForSecondsRealtime(1.5f);
		UIManager.inst.TextDialogue.DelayTimeChange = 0.003f;
		yield return new WaitForSecondsRealtime(2.5f);
		UIManager.inst.TextDialogue.TextIndex = -1;
	}

	public IEnumerator eventend()
	{
		UIManager.inst.TextDialogue.TextBoxSound = "";
		UIManager.inst.TextDialogue.FlashEffect.Rebind();
		UIManager.inst.TextDialogue.FlashEffect.Play("DIalogueFlash");
		UIManager.inst.TextDialogue.transform.SetParent(UIManager.inst.FadeLayer.transform);
		yield return StartCoroutine(UIManager.inst.FadeWhite_Out(3f));
		UIManager.inst.TextDialogue.NowUseStanding.GetComponent<_2dxFX_Blood>().enabled = false;
		UIManager.inst.TextDialogue.WindowShake.GetComponent<_2dxFX_Hologram>().enabled = false;
		yield return new WaitForSecondsRealtime(0.5f);
		UIManager.inst.TextDialogue.MainText.alignment = TextAlignmentOptions.TopLeft;
		UIManager.inst.TextDialogue.Play();
		yield return StartCoroutine(UIManager.inst.FadeWhite_In(0.08f));
		UIManager.inst.TextDialogue.transform.SetParent(UIManager.inst.FadeUp.transform);
		MasterAudio.StopAllOfSound("Tinnitus");
		MasterAudio.StopAllOfSound("TVNoise");
		MasterAudio.StopAllOfSound("HeartBeat");
		MasterAudio.StopAllOfSound("Noise4");
	}

	public IEnumerator TurnToblood()
	{
		yield return new WaitForSecondsRealtime(1f);
		MasterAudio.PlaySound("Flood");
		MasterAudio.PlaySound("HeartBeat");
		UIManager.inst.TextDialogue.TextBoxSound = "UnknownText";
		UIManager.inst.TextDialogue.NowUseStanding.GetComponent<_2dxFX_Blood>().enabled = true;
		while (true)
		{
			UIManager.inst.TextDialogue.NowUseStanding.GetComponent<_2dxFX_Blood>().TurnToBlood += 0.025f;
			if (UIManager.inst.TextDialogue.NowUseStanding.GetComponent<_2dxFX_Blood>().TurnToBlood >= 1f)
			{
				break;
			}
			yield return new WaitForFixedUpdate();
		}
		yield return new WaitForSecondsRealtime(2f);
		UIManager.inst.TextDialogue.WindowShake.GetComponent<_2dxFX_Hologram>().enabled = true;
		UIManager.inst.TextDialogue.MainText.alignment = TextAlignmentOptions.BottomLeft;
		UIManager.inst.TextDialogue.Play();
	}
}
