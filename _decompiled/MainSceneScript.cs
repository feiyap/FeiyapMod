using System.Collections;
using System.Collections.Generic;
using ChronoArkMod;
using DarkTonic.MasterAudio;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using UnityStandardAssets.ImageEffects;

public class MainSceneScript : MonoBehaviour
{
	private bool MenuFlag;

	private bool Startflag;

	public Animator UI;

	public Animator Cam;

	public TextMeshProUGUI StartGameText;

	public TextMeshProUGUI Version;

	public Canvas MainCanvas;

	public GameObject SceneFirst;

	public GameObject SceneError;

	public GameObject SceneFirst_Error;

	public Camera Scene1Cam_first;

	public Camera Scene2Cam_error;

	public Camera Scene3Cam_firsterror;

	public Image Logo;

	public Material LogoChangedMaterial;

	public GameObject Fade2;

	public GameObject Error2MainMap;

	public TextMeshProUGUI DestinyText;

	public GameObject KeepPlayingUIPrefab;

	public GameObject SaveLoadUIPrefab;

	public GameObject UserModeUIPrefab;

	private GameObject KeepPlayingObj;

	private GameObject SaveLoadObj;

	private GameObject UserModeObj;

	private bool isUpdateStop;

	public bool isMain = true;

	public bool IsKeepPlaying;

	public Transform ButtonAlign;

	public GameObject WorkshopObj;

	public GameObject DiscordObj;

	public GameObject PadDetectObj;

	public GameObject PadOptionObj;

	public CanvasGroup PadDetectFade;

	[HideInInspector]
	public PadLayout layout;

	private List<RectTransform> ButtonRts
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < ButtonAlign.childCount; i++)
			{
				if (ButtonAlign.GetChild(i).gameObject.activeSelf)
				{
					list.Add(ButtonAlign.GetChild(i).GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	public void DiscordClick()
	{
		Application.OpenURL("https://discord.gg/HKx4V3K3aH");
	}

	public void TwitterClick()
	{
		Application.OpenURL("https://twitter.com/ChronoArk_game");
	}

	private IEnumerator Start()
	{
		PadDetectObj.SetActive(value: false);
		PadOptionObj.SetActive(value: false);
		yield return new WaitForFixedUpdate();
		if (UIManager.inst != null)
		{
			UIManager.inst.ForceFadeIn();
		}
		SceneFirst.SetActive(value: false);
		SceneError.SetActive(value: false);
		SceneFirst_Error.SetActive(value: false);
		if (SaveManager.savemanager.TempSave != null && SaveManager.savemanager.TempSave.Party.Count != 0)
		{
			IsKeepPlaying = true;
			StartGameText.text = ScriptLocalization.UI_Main.Continue;
		}
		GamepadManager.GetList().Clear();
		GamepadManager.IsLayoutMode = false;
		GamepadManager.CursorSpeed = 50f;
		MasterAudio.SetBusVolumeByName("BGM", 1f);
		Version.text = Application.version;
		StartCoroutine(StartDelay());
		WorkshopObj.SetActive(!GameObject.Find("StovePCSDKManager"));
	}

	public IEnumerator StartDelay()
	{
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForFixedUpdate();
		yield return new WaitForSeconds(0.5f);
		if (SaveManager.NowData.storydata.MainStoryProgress == 0)
		{
			MasterAudio.PlaySound("MainMenu");
			SceneFirst.SetActive(value: true);
			MainCanvas.worldCamera = Scene1Cam_first;
		}
		if (SaveManager.NowData.storydata.MainStoryProgress == 1)
		{
			SaveManager.NowData.storydata.MainStoryProgress = 2;
		}
		if (SaveManager.NowData.storydata.MainStoryProgress == 2)
		{
			SceneError.SetActive(value: true);
			MainCanvas.worldCamera = Scene2Cam_error;
			Logo.material = LogoChangedMaterial;
			MasterAudio.PlaySound("Noise 2", 0.9f, 0.2f);
		}
		if (SaveManager.NowData.storydata.MainStoryProgress >= 3)
		{
			SceneFirst_Error.SetActive(value: true);
			MainCanvas.worldCamera = Scene3Cam_firsterror;
			MasterAudio.PlaySound("MainMenu");
		}
		Cam = MainCanvas.worldCamera.transform.parent.GetComponent<Animator>();
	}

	public IEnumerator StartFlag()
	{
		yield return new WaitForSeconds(2f);
		LoadManager.Ins.ScreenFade.Fade = true;
		StartCoroutine(LoadManager.Ins.LoadFade("Load"));
		yield return null;
		isUpdateStop = true;
		GamepadManager.GetList().Clear();
		GamepadManager.IsLayoutMode = false;
		GamepadManager.CursorSpeed = 5f;
	}

	public IEnumerator StoryStartFlag()
	{
		yield return new WaitForSeconds(2f);
		LoadManager.Ins.ScreenFade.Fade = true;
		StartCoroutine(LoadManager.Ins.LoadFade("Load_StoryInit"));
		GamepadManager.GetList().Clear();
		yield return null;
	}

	private void Update()
	{
		if (!MenuFlag && Input.anyKeyDown)
		{
			MenuFlag = true;
			UI.SetBool("Start", value: true);
			return;
		}
		if (MenuFlag && layout == null)
		{
			layout = new PadLayout
			{
				Index = 0,
				ColumnNum = 1,
				LayoutType = typeof(MainSceneScript),
				TargetType = typeof(TextMeshProUGUI),
				UseBox = false,
				CanChangeLayout = false,
				OnlyMoveVertical = true
			};
			GamepadManager.Add(layout);
			if (GamepadManager.IsPad)
			{
				GamepadManager.SetTargetIndex(0);
				GamepadManager.ChangeLayout(layout, IndexChange: true);
			}
		}
		if (isUpdateStop)
		{
			return;
		}
		if (UIManager.MainOptionOut)
		{
			isMain = false;
		}
		DiscordObj.SetActive(isMain);
		if (PadDetectObj.activeInHierarchy)
		{
			PadDetectFade.alpha = (isMain ? 1 : 0);
		}
		if (MenuFlag)
		{
			GamepadManager.IsLayoutMode = GamepadManager.IsPad;
			if (!PadDetectObj.activeInHierarchy && !GamepadManager.IsPad)
			{
				PadDetectObj.SetActive(GamepadManager.IsPadDetect);
				PadOptionObj.SetActive(GamepadManager.IsPadDetect && !GamepadManager.PadOn);
			}
		}
		if (layout != null)
		{
			layout.Targets = ButtonRts;
		}
		if (isMain)
		{
			if (UI.GetBool("Cradit"))
			{
				GamepadManager.LayoutStop = true;
			}
			else
			{
				GamepadManager.LayoutStop = false;
			}
		}
	}

	public void GameStart()
	{
		if (!Startflag)
		{
			if (SaveManager.NowData.storydata.MainStoryProgress == 2)
			{
				MasterAudio.FadeOutAllOfSound("Noise 2", 0f);
				Startflag = true;
				UI.Play("EnterLoad");
				StartCoroutine(StartFlag());
				Fade2.SetActive(value: true);
				Error2MainMap.SetActive(value: false);
			}
			else if (IsKeepPlaying)
			{
				OpenKeepPlayingUI();
			}
			else
			{
				OpenSaveLoadUI();
			}
		}
	}

	public void StartFunc()
	{
		MasterAudio.FadeOutAllOfSound("MainMenu", 1f);
		Startflag = true;
		Cam.Play("StartCam");
		UI.Play("EnterLoad");
		SaveManager.savemanager.OptionApply(Graphicset: false, LangSet: false);
		StartCoroutine(StartFlag());
	}

	public void Option()
	{
		UIManager.OpenOption();
	}

	public void QuitGame()
	{
		Application.Quit();
	}

	public void CraditOpen()
	{
		UI.SetBool("Cradit", value: true);
	}

	public void CraditBack()
	{
		UI.SetBool("Cradit", value: false);
	}

	public void LanguageButton()
	{
		UIManager.MainOptionOut = true;
		StartCoroutine(Lang());
	}

	public IEnumerator Lang()
	{
		yield return SceneManager.LoadSceneAsync("MainOption", LoadSceneMode.Additive);
		OptionSetting component = GameObject.Find("OptionSetting").GetComponent<OptionSetting>();
		component.MainOptions.SetActive(value: false);
		component.GamePlayOptions.SetActive(value: true);
		component.GamePlayOptions.GetComponent<GamePlayOption>().Open();
	}

	public void CloseStoryPartStartUI()
	{
		Scene3Cam_firsterror.GetComponent<Bloom>().enabled = true;
		Scene3Cam_firsterror.GetComponent<VignetteAndChromaticAberration>().enabled = true;
	}

	public void StoryLoadScene()
	{
		MasterAudio.FadeOutAllOfSound("MainMenu", 1f);
		Startflag = true;
		Cam.Play("StartCam");
		UI.Play("EnterLoad");
		StartCoroutine(StoryStartFlag());
	}

	public void OpenKeepPlayingUI()
	{
		if (KeepPlayingObj == null)
		{
			KeepPlayingObj = Object.Instantiate(KeepPlayingUIPrefab, MainCanvas.transform);
			KeepPlayingObj.GetComponent<KeepPlayingUI>().Main = this;
		}
		else
		{
			KeepPlayingObj.SetActive(value: true);
		}
		SetCameraSetting(b: false);
	}

	public void CloseKeepPlayingUI()
	{
		SetCameraSetting(b: true);
	}

	public void OpenSaveLoadUI()
	{
		if (SaveLoadObj == null)
		{
			SaveLoadObj = Object.Instantiate(SaveLoadUIPrefab, MainCanvas.transform);
			SaveLoadObj.GetComponent<SaveLoadUI>().Main = this;
		}
		else
		{
			SaveLoadObj.SetActive(value: true);
		}
		SetCameraSetting(b: false);
	}

	public void CloseSaveLoadUI()
	{
		SetCameraSetting(b: true);
	}

	private void SetCameraSetting(bool b)
	{
		Scene1Cam_first.GetComponent<Bloom>().enabled = b;
		Scene3Cam_firsterror.GetComponent<Bloom>().enabled = b;
		Scene1Cam_first.GetComponent<VignetteAndChromaticAberration>().enabled = b;
		Scene2Cam_error.GetComponent<VignetteAndChromaticAberration>().enabled = b;
		Scene3Cam_firsterror.GetComponent<VignetteAndChromaticAberration>().enabled = b;
		isMain = b;
		GamepadManager.LayoutStop = false;
	}

	public void OpenUserModeUI()
	{
		if (UserModeObj == null)
		{
			UserModeObj = Object.Instantiate(UserModeUIPrefab, MainCanvas.transform);
			UserModeObj.GetComponent<ModUI>().Main = this;
		}
		else
		{
			UserModeObj.SetActive(value: true);
		}
		SetCameraSetting(b: false);
	}

	public void CloseUserModeUI()
	{
		SetCameraSetting(b: true);
		if (GamepadManager.IsPad)
		{
			GamepadManager.ChangeLayout(layout, IndexChange: true);
		}
	}
}
