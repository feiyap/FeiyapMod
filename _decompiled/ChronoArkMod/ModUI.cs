using System.Collections.Generic;
using System.Linq;
using ChronoArkMod.ModData;
using ChronoArkMod.ModData.Settings;
using DarkTonic.MasterAudio;
using I2.Loc;
using Steamworks;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace ChronoArkMod;

public class ModUI : MonoBehaviour
{
	private readonly List<GameObject> _settingEntriesList = new List<GameObject>();

	private List<string> _originModIdList = new List<string>();

	public MainSceneScript Main;

	public RectTransform SettingsHolder;

	public GameObject ModPanel_SettingEntry_Toggle_Prefab;

	public GameObject ModPanel_SettingEntry_Slider_Prefab;

	public GameObject ModPanel_SettingEntry_Dropdown_Prefab;

	public GameObject ModPanel_SettingEntry_InputField_Prefab;

	private bool _hasChangedSetting;

	private bool _needRestart;

	private bool _hasChangedEnable;

	public Button ApplyBtn;

	public Button EnableBtn;

	public Button DisableBtn;

	public Button UploadBtn;

	public Button ConfigButton;

	public string _curModId;

	public TextMeshProUGUI NameValue;

	public TextMeshProUGUI AuthorValue;

	public TextMeshProUGUI VersionValue;

	public TextMeshProUGUI ModIDValue;

	public TextMeshProUGUI WorkshopIDValue;

	public TextMeshProUGUI Description;

	public Image Cover;

	public GameObject ModScrollElementPrefab;

	public Transform ModScrollAlign;

	public Dictionary<string, ModScrollElementScript> ModscrolLElements = new Dictionary<string, ModScrollElementScript>();

	public List<string> ModscrolLElementsList = new List<string>();

	public HorizontalLayoutGroup KeyAlign;

	public Sprite DefaultCover;

	public List<TMP_InputField> SettingInputFields = new List<TMP_InputField>();

	public ConfirmUI confirmUI;

	public TMP_InputField SearchInputField;

	public TMP_Dropdown TagDropDown;

	public static List<string> FailedAtStarting = new List<string>();

	public RectTransform CollectionHolder;

	private PadLayout layout;

	public List<string> ModscrolLElementsList_NowShow
	{
		get
		{
			List<string> list = new List<string>();
			foreach (string modscrolLElements in ModscrolLElementsList)
			{
				if (CanShow(modscrolLElements))
				{
					list.Add(modscrolLElements);
				}
			}
			return list;
		}
	}

	private List<RectTransform> ElementsRt
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < ModScrollAlign.childCount; i++)
			{
				if (!Misc.NullCheck(ModScrollAlign.GetChild(i).gameObject))
				{
					list.Add(ModScrollAlign.GetChild(i).GetComponent<RectTransform>());
				}
			}
			return list;
		}
	}

	public void AlignUpdate()
	{
		foreach (ModScrollElementScript value in ModscrolLElements.Values)
		{
			value.transform.SetParent(null, worldPositionStays: false);
		}
		foreach (string modscrolLElements in ModscrolLElementsList)
		{
			if (CanShow(modscrolLElements))
			{
				ModscrolLElements[modscrolLElements].transform.SetParent(ModScrollAlign, worldPositionStays: false);
			}
		}
		if (!CanShow(_curModId) && ModscrolLElementsList_NowShow.Count > 0)
		{
			OnModsScrollItemClicked(ModscrolLElementsList_NowShow.First());
		}
		else if (!CanShow(_curModId))
		{
			ClearModInfo();
		}
	}

	public bool CanShow(string modid)
	{
		ModInfo modInfo = ModManager.getModInfo(modid);
		if (modInfo == null)
		{
			return false;
		}
		if (CanShow_Search(modInfo))
		{
			return CanShow_Tag(modInfo);
		}
		return false;
	}

	public bool CanShow_Search(ModInfo info)
	{
		string text = SearchInputField.text.ToLower();
		if (text.IsNullOrEmpty())
		{
			return true;
		}
		if (info.id.ToLower().Contains(text) || info.Title.ToLower().Contains(text))
		{
			return true;
		}
		return false;
	}

	public bool CanShow_Tag(ModInfo info)
	{
		int value = TagDropDown.value;
		if (value == 0)
		{
			return true;
		}
		if (value < TagDropDown.options.Count)
		{
			return info.TagList?.Contains(TagDropDown.options[value].text) ?? false;
		}
		return false;
	}

	public void AlignSort()
	{
		SearchInputField.text = "";
		List<string> list = new List<string>();
		foreach (ModScrollElementScript value in ModscrolLElements.Values)
		{
			value.transform.SetParent(null, worldPositionStays: false);
		}
		foreach (string enabledMod in ModManager.EnabledMods)
		{
			ModscrolLElements[enabledMod].transform.SetParent(ModScrollAlign, worldPositionStays: false);
			list.Add(enabledMod);
		}
		foreach (string modscrolLElements in ModscrolLElementsList)
		{
			if (!ModManager.EnabledMods.Contains(modscrolLElements))
			{
				ModscrolLElements[modscrolLElements].transform.SetParent(ModScrollAlign, worldPositionStays: false);
				list.Add(modscrolLElements);
			}
		}
		ModscrolLElementsList = list;
	}

	private void OnEnable()
	{
		if (ModManager.AllMods.Count == 0)
		{
			ClearModInfo();
			return;
		}
		Init();
		_originModIdList = new List<string>(ModManager.EnabledMods);
		ClearChangeState();
		AlignSort();
		RefreshApplyButton();
		if (ModscrolLElementsList.Count > 0)
		{
			OnModsScrollItemClicked(ModscrolLElementsList.First());
		}
		SteamWorkShop.CheckModNeedUpdate(confirmUI);
	}

	private void Init()
	{
		ModscrolLElements.Clear();
		ModScrollAlign.DestroyAllChildren();
		ModscrolLElementsList.Clear();
		HashSet<string> hashSet = new HashSet<string> { "All" };
		foreach (string allModID in ModManager.AllModIDs)
		{
			ModScrollElementScript component = Object.Instantiate(ModScrollElementPrefab, ModScrollAlign).GetComponent<ModScrollElementScript>();
			component.Set(allModID);
			component.Main = this;
			ModscrolLElements[allModID] = component;
			ModscrolLElementsList.Add(allModID);
			foreach (string item in component.modInfo.TagList ?? new List<string>())
			{
				if (!hashSet.Contains(item))
				{
					hashSet.Add(item);
				}
			}
		}
		ShowFailHint(FailedAtStarting);
		FailedAtStarting.Clear();
		TagDropDown.ClearOptions();
		TagDropDown.AddOptions(hashSet.ToList());
	}

	private void ClearChangeState()
	{
		_hasChangedEnable = false;
		_hasChangedSetting = false;
		_needRestart = false;
	}

	private void Update()
	{
		if (confirmUI.gameObject.activeSelf)
		{
			GamepadManager.LayoutStop = true;
			return;
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = false;
			if (ElementsRt.Count == 0)
			{
				return;
			}
			if (layout == null)
			{
				LayoutSetting();
			}
			GamepadManager.AlwaysAdd(layout);
			GamepadManager.MaintainLayout(layout);
			if (layout != null)
			{
				layout.Targets = ElementsRt;
			}
		}
		KeyAlign.enabled = !KeyAlign.enabled;
		foreach (TMP_InputField settingInputField in SettingInputFields)
		{
			if (settingInputField.isFocused)
			{
				return;
			}
		}
		if (SearchInputField.isFocused)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.P))
		{
			OnCollectionBtnClick();
		}
		if (CollectionHolder.gameObject.activeSelf)
		{
			return;
		}
		if (Input.GetKeyDown(KeyCode.Q))
		{
			OnSettingButtonClick();
		}
		if (SettingsHolder.gameObject.activeSelf)
		{
			return;
		}
		PadInput();
		if (Input.GetKeyDown(KeyCode.F) && ApplyBtn.gameObject.activeSelf)
		{
			OnApplyBtnClick();
		}
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			OnCloseBtnClick();
		}
		if (Input.GetKeyDown(KeyCode.T))
		{
			ModIndexUp();
		}
		if (Input.GetKeyDown(KeyCode.G))
		{
			ModIndexDown();
		}
		if (Input.GetKeyDown(KeyCode.U))
		{
			WorkShopUpload();
		}
		if (Input.GetKeyDown(KeyCode.E))
		{
			if (ModManager.EnabledMods.Contains(_curModId))
			{
				OnDisableBtnClick();
			}
			else
			{
				OnEnableBtnClick();
			}
		}
		if (Input.GetKeyDown(KeyCode.A))
		{
			TempModEditorUIStart();
		}
	}

	public void TempModEditorUIStart()
	{
		ModManager.EnabledMods = _originModIdList;
		ClearChangeState();
		ModManager.SaveModSettings(SaveFromEntry: false);
		SceneManager.LoadScene("ModEditorScene");
	}

	public void OnModsScrollItemClicked(string modid)
	{
		ModInfo modInfo = ModManager.getModInfo(modid);
		UpdateModInfo(modInfo);
	}

	public void ModIndexUp()
	{
		int num = ModscrolLElementsList_NowShow.IndexOf(_curModId);
		int new_index;
		switch (num)
		{
		case -1:
			return;
		case 0:
			new_index = ModscrolLElementsList.IndexOf(ModscrolLElementsList_NowShow.First());
			break;
		default:
			new_index = ModscrolLElementsList.IndexOf(ModscrolLElementsList_NowShow[num - 1]);
			break;
		}
		ModsScrollItemChangeIndex(_curModId, new_index);
	}

	public void ModIndexDown()
	{
		int num = ModscrolLElementsList_NowShow.IndexOf(_curModId);
		if (num != -1)
		{
			ModsScrollItemChangeIndex(new_index: (num != ModscrolLElementsList_NowShow.Count - 1) ? ModscrolLElementsList.IndexOf(ModscrolLElementsList_NowShow[num + 1]) : ModscrolLElementsList.IndexOf(ModscrolLElementsList_NowShow.Last()), modId: _curModId);
		}
	}

	public void ModsScrollItemChangeIndex(string modId, int new_index)
	{
		if (!modId.IsNullOrEmpty())
		{
			List<string> list = new List<string>();
			list.AddRange(ModscrolLElementsList);
			list.Remove(modId);
			if (new_index < 0)
			{
				list.Insert(0, modId);
			}
			else if (new_index > list.Count)
			{
				list.Insert(list.Count, modId);
			}
			else
			{
				list.Insert(new_index, modId);
			}
			ModscrolLElementsList = list;
			RefreshEnableChangeState();
		}
	}

	public void SetModEnabled(string modId, bool isEnabled)
	{
		Debug.Log(ModManager.EnabledMods.Count);
		ModManager.SetModEnabled(modId, isEnabled);
		EnableBtn.gameObject.SetActive(!isEnabled);
		DisableBtn.gameObject.SetActive(isEnabled);
		Debug.Log(ModManager.EnabledMods.Count);
		RefreshEnableChangeState();
	}

	public void UpdateModInfo(ModInfo modInfo)
	{
		_curModId = modInfo.id;
		NameValue.text = modInfo.Title;
		AuthorValue.text = modInfo.Author;
		VersionValue.text = modInfo.Version;
		if (modInfo.CoverSprite != null)
		{
			Cover.sprite = modInfo.CoverSprite;
		}
		else
		{
			Cover.sprite = DefaultCover;
		}
		Description.text = modInfo.Description;
		ModIDValue.text = modInfo.id;
		WorkshopIDValue.text = "Workshop ID: " + modInfo.WorkShopId;
		UpdateSettings(modInfo);
		UploadBtn.gameObject.SetActive(modInfo.isUploaderPlaying);
		bool flag = ModManager.EnabledMods.Contains(modInfo.id);
		EnableBtn.gameObject.SetActive(!flag);
		DisableBtn.gameObject.SetActive(flag);
		ConfigButton.gameObject.SetActive(modInfo.ModSettingEntries.Count > 0);
		foreach (ModScrollElementScript value in ModscrolLElements.Values)
		{
			if (value.modInfo.id != _curModId)
			{
				value.Box.sprite = value.Nchosenbox;
			}
		}
	}

	public void ClearModInfo()
	{
		_curModId = "";
		NameValue.text = "";
		AuthorValue.text = "";
		VersionValue.text = "";
		ModIDValue.text = "";
		Cover.sprite = DefaultCover;
		EnableBtn.gameObject.SetActive(value: false);
		DisableBtn.gameObject.SetActive(value: false);
		UploadBtn.gameObject.SetActive(value: false);
		Description.text = "";
		SettingsHolder.gameObject.SetActive(value: false);
		CollectionHolder.gameObject.SetActive(value: false);
		UpdateSettings(null);
	}

	public void OnSettingButtonClick()
	{
		SettingsHolder.gameObject.SetActive(!SettingsHolder.gameObject.activeSelf);
	}

	private void UpdateSettings(ModInfo modInfo)
	{
		foreach (GameObject settingEntries in _settingEntriesList)
		{
			Object.Destroy(settingEntries);
		}
		_settingEntriesList.Clear();
		SettingInputFields.Clear();
		if (modInfo == null || modInfo.ModSettingEntries.Count == 0)
		{
			return;
		}
		Transform content = SettingsHolder.GetComponent<ScrollRect>().content;
		foreach (SettingEntry modSettingEntry in modInfo.ModSettingEntries)
		{
			GameObject gameObject = null;
			Debug.Log(modSettingEntry.GetType());
			if (modSettingEntry is ToggleSetting)
			{
				ToggleSetting toggleSettingEntry = modSettingEntry as ToggleSetting;
				gameObject = Object.Instantiate(ModPanel_SettingEntry_Toggle_Prefab);
				Toggle component = gameObject.GetComponent<Toggle>();
				component.onValueChanged.RemoveAllListeners();
				component.isOn = toggleSettingEntry.Value;
				component.onValueChanged.AddListener(delegate(bool isOn)
				{
					if (isOn != toggleSettingEntry.Value)
					{
						SetSettingChangeState(changed: true, modInfo);
					}
					toggleSettingEntry.Value = isOn;
				});
			}
			else if (modSettingEntry is SliderSetting)
			{
				SliderSetting sliderSettingEntry = modSettingEntry as SliderSetting;
				gameObject = Object.Instantiate(ModPanel_SettingEntry_Slider_Prefab);
				Slider component2 = gameObject.GetComponent<Slider>();
				component2.onValueChanged.RemoveAllListeners();
				if (sliderSettingEntry.StepSize != 0f)
				{
					component2.wholeNumbers = true;
					component2.minValue = 0f;
					component2.maxValue = Mathf.Floor((float)((double)((sliderSettingEntry.MaxValue - sliderSettingEntry.MinValue) / sliderSettingEntry.StepSize) + 1E-05));
					component2.value = Mathf.Floor((float)((double)((sliderSettingEntry.Value - sliderSettingEntry.MinValue) / sliderSettingEntry.StepSize) + 1E-05));
					TextMeshProUGUI curValue = gameObject.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
					curValue.text = sliderSettingEntry.Value.ToString();
					component2.onValueChanged.AddListener(delegate(float val)
					{
						float num = val * sliderSettingEntry.StepSize + sliderSettingEntry.MinValue;
						if (sliderSettingEntry.Value != num)
						{
							SetSettingChangeState(changed: true, modInfo);
						}
						sliderSettingEntry.Value = num;
						curValue.text = sliderSettingEntry.Value.ToString();
					});
				}
				else
				{
					component2.maxValue = sliderSettingEntry.MaxValue;
					component2.minValue = sliderSettingEntry.MinValue;
					component2.value = sliderSettingEntry.Value;
					TextMeshProUGUI curValue2 = gameObject.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
					curValue2.text = sliderSettingEntry.Value.ToString();
					component2.onValueChanged.AddListener(delegate(float val)
					{
						if (sliderSettingEntry.Value != val)
						{
							SetSettingChangeState(changed: true, modInfo);
						}
						sliderSettingEntry.Value = val;
						curValue2.text = sliderSettingEntry.Value.ToString();
					});
				}
			}
			else if (modSettingEntry is DropdownSetting)
			{
				Debug.Log("DropDown");
				DropdownSetting dropdownSettingEntry = modSettingEntry as DropdownSetting;
				gameObject = Object.Instantiate(ModPanel_SettingEntry_Dropdown_Prefab);
				TMP_Dropdown component3 = gameObject.GetComponent<TMP_Dropdown>();
				component3.onValueChanged.RemoveAllListeners();
				component3.ClearOptions();
				component3.AddOptions(dropdownSettingEntry.Options);
				component3.value = dropdownSettingEntry.Value;
				component3.onValueChanged.AddListener(delegate(int val)
				{
					if (val != dropdownSettingEntry.Value)
					{
						SetSettingChangeState(changed: true, modInfo);
					}
					dropdownSettingEntry.Value = val;
				});
			}
			else if (modSettingEntry is InputFieldSetting)
			{
				InputFieldSetting inputFieldSettingEntry = modSettingEntry as InputFieldSetting;
				gameObject = Object.Instantiate(ModPanel_SettingEntry_InputField_Prefab);
				TMP_InputField component4 = gameObject.GetComponent<TMP_InputField>();
				component4.onEndEdit.RemoveAllListeners();
				component4.text = inputFieldSettingEntry.Value;
				((TextMeshProUGUI)component4.placeholder).text = LocalizationManager.GetTranslation("");
				component4.onEndEdit.AddListener(delegate(string val)
				{
					if (inputFieldSettingEntry.Value != val)
					{
						SetSettingChangeState(changed: true, modInfo);
					}
					inputFieldSettingEntry.Value = val;
				});
				SettingInputFields.Add(component4);
			}
			else if (modSettingEntry is InputFieldSetting_Int)
			{
				InputFieldSetting_Int inputFieldSettingEntry2 = modSettingEntry as InputFieldSetting_Int;
				gameObject = Object.Instantiate(ModPanel_SettingEntry_InputField_Prefab);
				TMP_InputField component5 = gameObject.GetComponent<TMP_InputField>();
				component5.onEndEdit.RemoveAllListeners();
				component5.contentType = TMP_InputField.ContentType.IntegerNumber;
				component5.text = inputFieldSettingEntry2.Value.ToString();
				((TextMeshProUGUI)component5.placeholder).text = LocalizationManager.GetTranslation("");
				component5.onEndEdit.AddListener(delegate(string val)
				{
					int num = 0;
					try
					{
						num = int.Parse(val);
					}
					catch
					{
					}
					if (inputFieldSettingEntry2.Value != num)
					{
						SetSettingChangeState(changed: true, modInfo);
					}
					inputFieldSettingEntry2.Value = num;
				});
				SettingInputFields.Add(component5);
			}
			if (gameObject != null)
			{
				gameObject.transform.GetChild(0).GetComponent<TextMeshProUGUI>().SetText(modSettingEntry.DisplayName);
				gameObject.transform.GetChild(0).GetComponent<SimpleTooltip>().TooltipString = modSettingEntry.Description;
				_settingEntriesList.Add(gameObject);
				Transform obj = gameObject.transform;
				obj.SetParent(content, worldPositionStays: false);
				obj.SetAsLastSibling();
				obj.localScale = Vector3.one;
			}
		}
	}

	private void RefreshEnableChangeState()
	{
		Debug.Log("RefreshEnableChangeState");
		List<string> list = new List<string>();
		foreach (string modscrolLElements in ModscrolLElementsList)
		{
			if (ModManager.EnabledMods.Contains(modscrolLElements))
			{
				list.Add(modscrolLElements);
			}
		}
		ModManager.EnabledMods = list;
		_hasChangedEnable = false;
		if (ModManager.EnabledMods.Count != _originModIdList.Count)
		{
			_hasChangedEnable = true;
		}
		else
		{
			for (int i = 0; i < ModManager.EnabledMods.Count; i++)
			{
				if (ModManager.EnabledMods[i] != _originModIdList[i])
				{
					_hasChangedEnable = true;
					break;
				}
			}
		}
		RefreshApplyButton();
	}

	private void SetSettingChangeState(bool changed, ModInfo modInfo = null)
	{
		_hasChangedSetting = changed;
		if (_hasChangedSetting && modInfo != null && modInfo.NeedRestartWhenSettingChanged)
		{
			_needRestart = true;
		}
		RefreshApplyButton();
	}

	private void RefreshApplyButton()
	{
		Debug.Log("RefreshApplyButto");
		AlignUpdate();
		ApplyBtn.gameObject.SetActive(_hasChangedSetting || _hasChangedEnable);
		bool flag = ModManager.EnabledMods.Contains(_curModId);
		EnableBtn.gameObject.SetActive(!flag);
		DisableBtn.gameObject.SetActive(flag);
	}

	public void OnCloseBtnClick()
	{
		UnityAction unityAction = delegate
		{
			ModManager.EnabledMods = _originModIdList;
			ClearChangeState();
			ModManager.SaveModSettings(SaveFromEntry: false);
			Main.CloseUserModeUI();
			base.gameObject.SetActive(value: false);
		};
		if (_hasChangedSetting || _hasChangedEnable)
		{
			confirmUI.Init("Still want to quit?", "The mod status has been changed, but has not been applied", unityAction);
		}
		else
		{
			unityAction();
		}
	}

	public void Restart()
	{
		ModManager.SaveModSettings();
		Debug.Log("Restart");
		Application.Quit();
	}

	public void ShowInvalidDenendency()
	{
		Dictionary<string, List<string>> dictionary = new Dictionary<string, List<string>>();
		for (int i = 0; i < ModManager.EnabledMods.Count; i++)
		{
			List<string> list = new List<string>();
			if (ModManager.getModInfo(ModManager.EnabledMods[i]).Dependencies != null)
			{
				list.AddRange(ModManager.getModInfo(ModManager.EnabledMods[i]).Dependencies);
			}
			for (int j = 0; j < i; j++)
			{
				list.Remove(ModManager.EnabledMods[j]);
			}
			if (list.Count > 0)
			{
				dictionary.Add(ModManager.EnabledMods[i], list);
			}
		}
		string text = "";
		foreach (string key in dictionary.Keys)
		{
			List<string> list2 = dictionary[key];
			text = text + ModManager.getModInfo(key).Title + "(" + key + ") depends on ";
			for (int k = 1; k < list2.Count + 1; k++)
			{
				string text2 = list2[k - 1];
				ModInfo modInfo = ModManager.getModInfo(text2);
				string text3 = " ";
				if (modInfo != null)
				{
					text3 = modInfo.Title;
				}
				text = text + text3 + "(" + text2 + "), ";
			}
		}
		confirmUI.Init("Invalid Denendency", text, null);
	}

	public void OnApplyBtnClick()
	{
		bool needReLoadAll = false;
		bool needRestart = false;
		bool invalid = false;
		AlignSort();
		ModManager.CheckEnabled(out needReLoadAll, out needRestart, out invalid);
		if (invalid)
		{
			ShowInvalidDenendency();
			return;
		}
		if (_needRestart || needRestart)
		{
			confirmUI.Init("Need Restart", "", Restart);
			return;
		}
		ModManager.SaveModSettings();
		List<string> list = ModManager.ModStatChanged(needReLoadAll);
		ShowFailHint(list);
		ClearChangeState();
		if (list.Count == 0)
		{
			Main.CloseUserModeUI();
			base.gameObject.SetActive(value: false);
		}
	}

	private void ShowFailHint(List<string> FailedMods)
	{
		string text = "";
		foreach (string FailedMod in FailedMods)
		{
			string text2 = ModManager.getModInfo(FailedMod)?.Title;
			text = text + text2 + "[" + FailedMod + "]\n";
		}
		if (!text.IsNullOrEmpty())
		{
			confirmUI.Init("Fail to Load", text, null);
		}
	}

	public void OnEnableBtnClick()
	{
		ModscrolLElements[_curModId].isEnabledTog.isOn = true;
	}

	public void OnDisableBtnClick()
	{
		ModscrolLElements[_curModId].isEnabledTog.isOn = false;
		SetModEnabled(_curModId, isEnabled: false);
	}

	public void WorkShopUpload()
	{
		ModInfo modInfo = ModManager.getModInfo(_curModId);
		if (!modInfo.isUploaderPlaying)
		{
			return;
		}
		UnityAction applyDelegate = delegate
		{
			if (modInfo.WorkShopId.IsNullOrEmpty())
			{
				SteamWorkShop.CreateItem(modInfo.DirectoryName, modInfo, EWorkshopFileType.k_EWorkshopFileTypeFirst, modInfo.Visibility, modInfo.ChangeNote, confirmUI);
			}
			else
			{
				SteamWorkShop.UploadItemUpdate(modInfo.DirectoryName, modInfo, EWorkshopFileType.k_EWorkshopFileTypeFirst, modInfo.Visibility, modInfo.ChangeNote, confirmUI);
			}
		};
		confirmUI.Init("Upload", modInfo.Title, applyDelegate);
	}

	public void OnCollectionBtnClick()
	{
		CollectionHolder.gameObject.SetActive(!CollectionHolder.gameObject.activeSelf);
	}

	private void LayoutSetting()
	{
		layout = new PadLayout
		{
			ColumnNum = 1,
			Index = GamepadManager.LayoutMax,
			LayoutType = typeof(ModUI),
			TargetType = typeof(ModScrollElementScript),
			UseBox = false,
			CanChangeLayout = false,
			OnlyMoveVertical = true,
			OverChangeToClick = true
		};
	}

	private void PadInput()
	{
		if (Input.GetKeyDown(GamepadManager.XBOX_MENU_KEY) && ApplyBtn.gameObject.activeSelf)
		{
			OnApplyBtnClick();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			OnCloseBtnClick();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_Y_KEY))
		{
			ModIndexUp();
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_X_KEY))
		{
			ModIndexDown();
		}
	}
}
