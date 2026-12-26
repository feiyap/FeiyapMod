using System;
using System.Collections;
using System.IO;
using System.Linq;
using ChronoArkMod.ModEditor.CSProject;
using DarkTonic.MasterAudio;
using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;
using UnityEngine.SceneManagement;
using UnityEngine.U2D;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class ModEditorV2 : MonoBehaviour
{
	public static ModEditorV2 instance;

	private ModEditorInfo _info;

	private ModEditorPanel[] Panels = new ModEditorPanel[0];

	private Type _NowPanel;

	public Transform PanelSelectBtnAlign;

	public Transform SubPanelSelectBtnAlign;

	public GameObject PanelSelectBtnPrefab;

	public GameObject SubPanelSelectBtnPrefab;

	public ConfirmUI confirmUI;

	public ChooseKeyID ChooseKeyIDUI;

	internal AsyncOperationHandle<SpriteAtlas> atlasHandle;

	public GameObject variationprefab;

	public GameObject groupprefab;

	public static string TestBattleQueue = "";

	public GameObject RootGameObject;

	public GameObject Content;

	public Transform CameraTransform;

	public ModEditorInfo info
	{
		get
		{
			return _info;
		}
		set
		{
			ClearInfo();
			_info = value;
			UpdateInfo();
		}
	}

	public Type NowPanel
	{
		get
		{
			return _NowPanel;
		}
		set
		{
			if (_NowPanel != value)
			{
				_NowPanel = value;
				ShowPanel(GetPanel(value));
				Refresh();
			}
		}
	}

	private void Start()
	{
		if (instance == null)
		{
			instance = this;
		}
		if (!instance == (bool)this)
		{
			UnityEngine.Object.Destroy(this);
		}
		SpriteAtlasManager.atlasRequested += AtlasRequested;
		Init();
		Refresh();
	}

	private async void AtlasRequested(string tag, Action<SpriteAtlas> atlasAction)
	{
		AsyncOperationHandle<SpriteAtlas> handle = Addressables.LoadAssetAsync<SpriteAtlas>("Assets/UI/Collections/CollectionsAtlas.spriteatlas");
		await handle.Task;
		if (handle.Status == AsyncOperationStatus.Succeeded)
		{
			atlasAction(handle.Result);
		}
	}

	private void OnDisable()
	{
		SpriteAtlasManager.atlasRequested -= AtlasRequested;
	}

	public void UpdateInfo()
	{
		if (info != null && info.Crash)
		{
			confirmUI.Init("Error", "Please check Unity Log", null);
			ClearInfo();
		}
		Refresh();
		ModEditorPanel[] panels = Panels;
		for (int i = 0; i < panels.Length; i++)
		{
			panels[i].UpdateInfo();
		}
	}

	public void ClearInfo()
	{
		_info = null;
		ModEditorPanel[] panels = Panels;
		for (int i = 0; i < panels.Length; i++)
		{
			panels[i].ClearInfo();
		}
	}

	public void Init()
	{
		MasterAudio.StopBus("BGM");
		foreach (GroupBus groupBuse in MasterAudio.GroupBuses)
		{
			MasterAudio.FadeBusToVolume(groupBuse.busName, 1f, 0f);
		}
		UIManager.inst.TimeMoney.SetActive(value: false);
		UIManager.inst.PartyInven.gameObject.SetActive(value: false);
		Panels = base.transform.GetComponentsInChildren<ModEditorPanel>(includeInactive: true);
		PanelSelectBtnAlign.DestroyAllChildren();
		ModEditorPanel[] panels = Panels;
		foreach (ModEditorPanel panel in panels)
		{
			if (panel.NoButton)
			{
				continue;
			}
			panel.Init();
			Toggle component = UnityEngine.Object.Instantiate(PanelSelectBtnPrefab, PanelSelectBtnAlign).GetComponent<Toggle>();
			component.onValueChanged.AddListener(delegate(bool v)
			{
				if (v)
				{
					NowPanel = panel.GetType();
				}
			});
			component.GetComponent<TextMeshProUGUI>()?.SetText(panel.PanelTitle);
			panel.PanelToggle = component;
		}
		if (Panels.Length != 0)
		{
			NowPanel = Panels.First().GetType();
		}
	}

	public void Refresh()
	{
		ModEditorPanel[] panels = Panels;
		for (int i = 0; i < panels.Length; i++)
		{
			panels[i].Refresh();
		}
		if (!Panels.Any((ModEditorPanel p) => p.gameObject.activeSelf) && Panels.Length != 0)
		{
			NowPanel = Panels.First().GetType();
		}
	}

	public void ShowPanel(ModEditorPanel panel)
	{
		SubPanelSelectBtnAlign.DestroyAllChildren();
		ModEditorSubPanel[] subPanels = panel.SubPanels;
		foreach (ModEditorSubPanel subpanel in subPanels)
		{
			Toggle component = UnityEngine.Object.Instantiate(SubPanelSelectBtnPrefab, SubPanelSelectBtnAlign).GetComponent<Toggle>();
			component.onValueChanged.AddListener(delegate(bool v)
			{
				if (v)
				{
					panel.NowSubPanel = subpanel.GetType();
				}
			});
			component.GetComponent<TextMeshProUGUI>()?.SetText(subpanel.SubPanelTitle);
			subpanel.SubPanelToggle = component;
		}
	}

	public ModEditorPanel GetPanel(Type type)
	{
		return Panels.FirstOrDefault((ModEditorPanel x) => x.GetType() == type);
	}

	public T GetPanel<T>() where T : ModEditorPanel
	{
		return Panels.FirstOrDefault((ModEditorPanel x) => x.GetType() == typeof(T)) as T;
	}

	public ModEditorPanel_Schema GetPanel(string Schema)
	{
		return Panels.FirstOrDefault((ModEditorPanel p) => p is ModEditorPanel_Schema && (p as ModEditorPanel_Schema).Schema == Schema && !(p as ModEditorPanel_Schema).IsDirty) as ModEditorPanel_Schema;
	}

	private void Update()
	{
		ModEditorInfo modEditorInfo = info;
		if (modEditorInfo != null && modEditorInfo.NeedReload)
		{
			info.NeedReload = false;
			StartCoroutine(HotUpdate());
		}
	}

	public IEnumerator HotUpdate()
	{
		yield return CSProjectManager.CopyAssembly();
		yield return new WaitForSecondsRealtime(1f);
		UpdateInfo();
		info?.NowLoadMod();
	}

	public void OpenModFolder()
	{
		if (info == null)
		{
			confirmUI.Init("Empty Mod", "", null);
		}
		else
		{
			info?.OpenModFolder();
		}
	}

	public void OpenBackupFolder()
	{
		Application.OpenURL("file:///" + ModEditorInfo.BackupFolder);
		Application.OpenURL("file:///" + ModEditorInfo.BackupFolder2);
		Application.OpenURL("file:///" + ModEditorInfo.BackupFolder3);
	}

	public void Save()
	{
		if (info == null)
		{
			confirmUI.Init("Empty Mod", "", null);
			return;
		}
		confirmUI.Init("Are you sure to save?", "If you have manual changes outside of the editor, it is recommended to make a backup before saving.", delegate
		{
			info?.Save();
		});
	}

	public void Esc()
	{
		confirmUI.Init("Are you sure to quit?", "Changes that are not saved will be lost.", delegate
		{
			SceneManager.LoadScene("Main");
		});
	}

	public void TestBattle()
	{
		confirmUI.Init("Save & TestBattle?", "If you have manual changes outside of the editor, it is recommended to make a backup before saving", delegate
		{
			info?.Save();
			PlayData.init();
			TestBattleQueue = GDEItemKeys.EnemyQueue_TestQueue;
			SceneManager.LoadSceneAsync("Battle", LoadSceneMode.Additive).completed += delegate
			{
				RootGameObject.SetActive(value: false);
				SceneManager.SetActiveScene(SceneManager.GetSceneByName("Battle"));
				UIManager.inst?.TimeMoney?.SetActive(value: true);
				UIManager.inst?.PartyInven?.gameObject.SetActive(value: true);
			};
		});
	}

	public void CheckUnityLog()
	{
		Application.OpenURL("file:///" + Path.Combine(Application.persistentDataPath, "output_log.txt"));
	}

	public void UnloadBattle()
	{
		RootGameObject.SetActive(value: true);
		SceneManager.UnloadSceneAsync("Battle");
		SceneManager.SetActiveScene(SceneManager.GetSceneByName("ModEditorScene"));
		UpdateInfo();
	}
}
