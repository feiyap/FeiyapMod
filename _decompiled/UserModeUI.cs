using System.Collections.Generic;
using System.IO;
using ChronoArkMod;
using ChronoArkMod.ModData;
using Newtonsoft.Json;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UserModeUI : MonoBehaviour
{
	public MainSceneScript Main;

	public GameObject UserModePrefab;

	public TextMeshProUGUI ModeNameText;

	public TextMeshProUGUI ModeCreaterNameText;

	public TextMeshProUGUI ModeVersionNameText;

	public TextMeshProUGUI ModeDescText;

	public Image ModeImage;

	public Transform ModeAlign;

	public HorizontalLayoutGroup KeyAlign;

	private List<UserModePrefab> ModeList = new List<UserModePrefab>();

	private int NowSelectIndex = -1;

	private void Start()
	{
		Init();
	}

	private void Init()
	{
		List<ModInfo> list = new List<ModInfo>();
		list.AddRange(ModManager.AllMods);
		ModManager.ModSettingSave modSettingSave = JsonConvert.DeserializeObject<ModManager.ModSettingSave>(File.ReadAllText(ModManager.configPath));
		List<string> list2 = new List<string>();
		list2.AddRange(modSettingSave.enabled_Mods);
		for (int i = 0; i < list.Count; i++)
		{
			UserModePrefab component = Object.Instantiate(UserModePrefab, ModeAlign).GetComponent<UserModePrefab>();
			component.ModeName.text = i.ToString();
			component.index = i;
			component.Main = this;
			component.Init(list[i]);
			if (list2.Contains(list[i].id))
			{
				component.ModOn = true;
			}
			ModeList.Add(component);
		}
	}

	private void Update()
	{
		KeyAlign.enabled = !KeyAlign.enabled;
		if (Input.GetKeyDown(KeyCode.Escape))
		{
			ESC();
		}
		if (Input.GetKeyDown(KeyCode.T))
		{
			ModeIndexUp();
		}
		if (Input.GetKeyDown(KeyCode.G))
		{
			ModeIndexDown();
		}
	}

	public void ModeClick(int index)
	{
		bool modOn = ModeList[index].ModOn;
		ModeList[index].CheckObj.SetActive(!modOn);
		NowSelectIndex = index;
		ModInfo modeData = ModeList[index].ModeData;
		ModeNameText.text = modeData.Title;
		ModeCreaterNameText.text = modeData.Author;
		ModeVersionNameText.text = modeData.Version;
		ModeDescText.text = modeData.Description;
	}

	public void ModeIndexUp()
	{
		if (NowSelectIndex > 0)
		{
			UserModePrefab item = ModeList[NowSelectIndex];
			ModeList.Remove(item);
			ModeList.Insert(NowSelectIndex - 1, item);
			NowSelectIndex--;
			AlignUpdate();
		}
	}

	public void ModeIndexDown()
	{
		if (NowSelectIndex != -1 && NowSelectIndex < ModeList.Count - 1)
		{
			UserModePrefab item = ModeList[NowSelectIndex];
			ModeList.Remove(item);
			ModeList.Insert(NowSelectIndex + 1, item);
			NowSelectIndex++;
			AlignUpdate();
		}
	}

	private void AlignUpdate()
	{
		foreach (UserModePrefab mode in ModeList)
		{
			mode.gameObject.transform.SetParent(null);
		}
		for (int i = 0; i < ModeList.Count; i++)
		{
			ModeList[i].gameObject.transform.SetParent(ModeAlign);
			ModeList[i].index = i;
			ModeList[i].transform.localPosition = Vector3.one;
		}
	}

	private void ShowModeInfo(int index)
	{
		UserModePrefab userModePrefab = ModeList[index];
		ModeNameText.text = userModePrefab.ModeName.text;
	}

	public void ESC()
	{
		ModManager.EnabledMods.Clear();
		ModManager.LoadedMods.Clear();
		foreach (UserModePrefab mode in ModeList)
		{
			if (mode.ModOn)
			{
				ModManager.EnabledMods.Add(mode.ModeData.id);
			}
			else
			{
				ModManager.LoadedMods.Add(mode.ModeData.id);
			}
		}
		ModManager.SaveModSettings();
		ModManager.LoadAllEnabledAtStarting();
		Main.CloseUserModeUI();
		base.gameObject.SetActive(value: false);
	}
}
