using System.Collections;
using DarkTonic.MasterAudio;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class EndlessScene : UI
{
	public VideoPlayer FirstClearRestartScene;

	public string TempText;

	public TextMeshProUGUI TPro;

	public GameObject LastScene;

	public RawImage render;

	public GameObject EndlessText;

	private bool flag;

	public override void Start()
	{
		for (int i = 0; i < 200; i++)
		{
			TPro.text += TempText;
		}
		FirstClearRestartScene.Play();
		StartCoroutine(FirstEndingSceneEnd());
		base.Start();
	}

	public IEnumerator FirstEndingSceneEnd()
	{
		yield return new WaitForSecondsRealtime(7.4f);
		FirstClearRestartScene.Pause();
		yield return new WaitForSecondsRealtime(1f);
		render.gameObject.SetActive(value: false);
		MasterAudio.PlaySound("Intro_GlitchEnd");
		UIManager.inst.UIcameraAni.Play("UI_Endless");
		LastScene.SetActive(value: true);
		GameObject gameObject = Object.Instantiate(EndlessText);
		gameObject.GetComponent<Animator>().Play("UI_EndlessMainStringStart");
		StartCoroutine(gameObject.GetComponent<UnknownText>().FirstEndingString());
	}

	private void Update()
	{
	}
}
