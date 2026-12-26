using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LoadManager : MonoBehaviour
{
	public static LoadManager Ins;

	public Image FadeImage;

	public FadeScript ScreenFade;

	public bool SceneLoad;

	private AsyncOperation Aoperation;

	[HideInInspector]
	public string NowSelectStoryPart = "";

	private void Awake()
	{
		if (Ins != null)
		{
			Object.Destroy(base.gameObject);
			return;
		}
		Ins = this;
		Object.DontDestroyOnLoad(this);
	}

	public IEnumerator LoadFade(string Name, LoadSceneMode Mode = LoadSceneMode.Single)
	{
		SceneLoad = true;
		Aoperation = SceneManager.LoadSceneAsync(Name);
		yield return null;
	}

	private void Update()
	{
		FadeImage.color = new Color(0f, 0f, 0f, ScreenFade.Alpha);
	}

	private void FixedUpdate()
	{
		FadeImage.color = new Color(0f, 0f, 0f, ScreenFade.Alpha);
		if (SceneLoad && Aoperation != null && Aoperation.isDone)
		{
			Aoperation = null;
			SceneLoad = false;
			ScreenFade.Alpha = 1f;
			ScreenFade.Fade = false;
		}
	}

	public void FadeSimpleOut()
	{
		ScreenFade.Alpha = 1f;
		ScreenFade.Fade = false;
	}

	public void FadeSimpleIn()
	{
		ScreenFade.Alpha = 0f;
		ScreenFade.Fade = true;
	}
}
