using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class SaveLoadUI : MonoBehaviour
{
	public MainSceneScript Main;

	public GameObject BackupMain;

	public GameObject MainWindow;

	public GameObject SlotPrefab;

	public Transform SlotAlign;

	public List<GameObject> InSlotObjects;

	public TextMeshProUGUI BackupCountText;

	public GameObject SelectSlotObject;

	public Transform SelectSlotAlign;

	public Transform SelectBackupTr;

	public SelectSlotPrefab SelectPrefab;

	public SelectDataPrefab SelectDataObj;

	public DeleteSlotPrefab DeletePrefab;

	public GameObject SaveLoadPrefab;

	public Transform Align;

	public RectTransform ChoiceBox;

	public RectTransform SlotChoiceBox;

	public Sprite SlotOverSprite;

	public Sprite SlotNormalSprite;

	public Sprite OverSprite;

	public Sprite NormalSprite;

	public GameObject InfoWindow;

	public TextMeshProUGUI InfoText;

	public GameObject DeleteInfoWindow;

	public TextMeshProUGUI DeleteInfoText;

	private SaveLoadPrefab NowSelectBackup;

	public SelectSlotPrefab NowSelectSlot;

	public DeleteSlotPrefab NowDeleteSlot;

	private SaveSlot NowSaveSlot;

	public GameObject SlotLoadObj;

	public TextMeshProUGUI SlotLoadText;

	public GameObject SlotLoadTextSub;

	public GameObject DeleteSlotObj;

	public Transform DeleteSlotAlign;

	public GameObject Line;

	private bool IsMain = true;

	public HorizontalLayoutGroup KeyAlign;

	private List<SaveSlot> SlotList = new List<SaveSlot>();

	private List<FileInfo> Files = new List<FileInfo>();

	private List<SaveLoadPrefab> ItemList = new List<SaveLoadPrefab>();

	public Dictionary<string, PadLayout> Layouts = new Dictionary<string, PadLayout>();

	public List<RectTransform> MainBtns = new List<RectTransform>();

	public List<RectTransform> BackupBtns = new List<RectTransform>();

	public List<RectTransform> DeleteBtns = new List<RectTransform>();

	public PadScrollView PSV;

	private bool IncludeBtn = true;

	private List<RectTransform> MainSlotTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (SaveSlot slot in SlotList)
			{
				list.Add(slot.GetComponent<RectTransform>());
			}
			if (IncludeBtn)
			{
				list.Add(InSlotObjects[1].GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> BackupTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			foreach (SaveLoadPrefab item in ItemList)
			{
				list.Add(item.GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> BackupSlotTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < SelectSlotAlign.childCount; i++)
			{
				list.Add(SelectSlotAlign.GetChild(i).GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private List<RectTransform> DeleteTrs
	{
		get
		{
			List<RectTransform> list = new List<RectTransform>();
			for (int i = 0; i < DeleteSlotAlign.childCount; i++)
			{
				list.Add(DeleteSlotAlign.GetChild(i).GetComponent<RectTransform>());
			}
			return list;
		}
	}

	private IEnumerator Co_DelayLayoutSetting()
	{
		yield return null;
		GamepadManager.ListClear();
		if (Layouts.Count == 0)
		{
			int layoutMax = GamepadManager.LayoutMax;
			PadLayout value = new PadLayout
			{
				Index = layoutMax++,
				ColumnNum = 1,
				LayoutType = typeof(SaveLoadUI),
				TargetType = typeof(SaveSlot),
				UseBox = false,
				CanChangeLayout = false
			};
			Layouts.Add("MainLayout", value);
			PadLayout padLayout = new PadLayout
			{
				Index = layoutMax++,
				ColumnNum = 2,
				LayoutType = typeof(SaveLoadUI),
				TargetType = typeof(ButtonHighliteV2),
				UseBox = false,
				CanChangeLayout = false
			};
			padLayout.Targets = MainBtns;
			Layouts.Add("MainBtnLayout", padLayout);
			PadLayout value2 = new PadLayout
			{
				Index = layoutMax++,
				ColumnNum = 1,
				LayoutType = typeof(SaveLoadUI),
				TargetType = typeof(SaveLoadPrefab),
				UseBox = false,
				CanChangeLayout = false
			};
			Layouts.Add("BackupLayout", value2);
			PadLayout value3 = new PadLayout
			{
				Index = layoutMax++,
				ColumnNum = 1,
				LayoutType = typeof(SaveLoadUI),
				TargetType = typeof(SelectSlotPrefab),
				UseBox = false,
				CanChangeLayout = false
			};
			Layouts.Add("BackupApplyLayout", value3);
			PadLayout padLayout2 = new PadLayout
			{
				Index = layoutMax++,
				ColumnNum = 2,
				LayoutType = typeof(SaveLoadUI),
				TargetType = typeof(ButtonHighliteV2),
				UseBox = false,
				CanChangeLayout = false
			};
			padLayout2.Targets = BackupBtns;
			Layouts.Add("BackupBtnLayout", padLayout2);
			PadLayout value4 = new PadLayout
			{
				Index = layoutMax++,
				ColumnNum = 1,
				LayoutType = typeof(SaveLoadUI),
				TargetType = typeof(DeleteSlotPrefab),
				UseBox = false,
				CanChangeLayout = false
			};
			Layouts.Add("DeleteLayout", value4);
			PadLayout padLayout3 = new PadLayout
			{
				Index = layoutMax,
				ColumnNum = 2,
				LayoutType = typeof(SaveLoadUI),
				TargetType = typeof(ButtonHighliteV2),
				UseBox = false,
				CanChangeLayout = false
			};
			padLayout3.Targets = DeleteBtns;
			Layouts.Add("DeleteBtnLayout", padLayout3);
		}
		GamepadManager.AddRange(Layouts.Values.ToList());
		if (GamepadManager.IsPad)
		{
			GamepadManager.IsLayoutMode = true;
			ChangeLayout("MainLayout");
		}
	}

	private void OnEnable()
	{
		StartCoroutine(Co_DelayLayoutSetting());
	}

	private void OnDisable()
	{
		GamepadManager.ListClear();
		GamepadManager.Add(Main.layout);
		GamepadManager.SetTargetIndex(0);
		GamepadManager.IsLayoutMode = true;
		GamepadManager.ChangeLayout(Main.layout, IndexChange: true);
	}

	public void ChangeLayoutBtnToSlot(int n)
	{
		switch (n)
		{
		case 0:
			ChangeLayout("MainLayout");
			break;
		case 1:
			ChangeLayout("BackupApplyLayout");
			break;
		case 2:
			ChangeLayout("DeleteLayout");
			break;
		}
	}

	public void ChangeLayout(string name)
	{
		GamepadManager.SetTargetIndex(0);
		GamepadManager.ChangeLayout(Layouts[name], IndexChange: true);
	}

	private void Start()
	{
		Init();
	}

	private void Init()
	{
		GetComponent<CanvasGroup>().interactable = true;
		SaveManager.savemanager.SaveSlotSave(SaveManager.NowSaveSlot);
		string persistentDataPath = Application.persistentDataPath;
		int num = 0;
		ChoiceBox.SetParent(base.transform);
		ChoiceBox.gameObject.SetActive(value: false);
		foreach (GameObject inSlotObject in InSlotObjects)
		{
			inSlotObject.transform.SetParent(base.transform);
			inSlotObject.SetActive(value: false);
		}
		ChildClear.Clear(SlotAlign);
		ChildClear.Clear(Align);
		SlotList.Clear();
		ItemList.Clear();
		Files.Clear();
		for (int i = 0; i < 3; i++)
		{
			SaveSlot component = UnityEngine.Object.Instantiate(SlotPrefab, SlotAlign).GetComponent<SaveSlot>();
			component.Main = this;
			string text = "Save" + (i + 1);
			try
			{
				if (File.Exists(persistentDataPath + "/" + text + ".sav"))
				{
					NewSaveData data = SaveManager.savemanager.XMLDeserialize(persistentDataPath + "/" + text + ".sav", isSafe: false);
					component.Init(data, text, text + "BackUp", i);
				}
				else
				{
					component.Init(null, text, text + "BackUp", i);
				}
				if (SaveManager.NowSaveSlot.SaveSlotNum == i)
				{
					component.NowData.SetActive(value: true);
				}
			}
			catch (Exception message)
			{
				component.ErrorInit(text, text + "BackUp", i);
				Debug.LogError(message);
			}
			finally
			{
				SlotList.Add(component);
			}
		}
		foreach (GameObject inSlotObject2 in InSlotObjects)
		{
			inSlotObject2.transform.SetParent(SlotAlign);
			inSlotObject2.SetActive(value: true);
		}
		List<string> list = new List<string>();
		for (int j = 0; j < SlotList.Count; j++)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(persistentDataPath + "/" + SlotList[j].SlotBackupName);
			if (!directoryInfo.Exists)
			{
				Directory.CreateDirectory(persistentDataPath + "/" + SlotList[j].SlotBackupName);
			}
			FileInfo[] files = directoryInfo.GetFiles();
			foreach (FileInfo item in files)
			{
				Files.Add(item);
			}
		}
		for (int l = 0; l < Files.Count; l++)
		{
			if (Files[l].Name.Contains("BackUp") && Files[l].Name.Contains(".sav"))
			{
				list.Add(Files[l].Name);
			}
		}
		for (int m = 0; m < SlotList.Count; m++)
		{
			List<string> list2 = new List<string>();
			foreach (string item2 in list)
			{
				if (item2.Contains(SlotList[m].SlotName))
				{
					list2.Add(item2);
				}
			}
			num = ((list2.Count >= 15) ? (num + 15) : (num + list2.Count));
			Main.StartCoroutine(Co_BackupListLoad(list2, m));
		}
		BackupCountText.text = string.Format(ScriptLocalization.UI_SaveLoad.BackupDataCount, num);
		if (num == 0)
		{
			InSlotObjects[1].GetComponent<CanvasGroup>().interactable = false;
			InSlotObjects[1].GetComponent<CanvasGroup>().blocksRaycasts = false;
			IncludeBtn = false;
		}
	}

	private IEnumerator Co_BackupListLoad(List<string> temp, int i)
	{
		yield return new WaitUntil(() => BackupMain != null && BackupMain.activeSelf);
		Debug.Log("BackupMain loading.");
		string persistentDataPath = Application.persistentDataPath;
		for (int num = temp.Count - 1; num >= 0; num--)
		{
			if (num <= temp.Count - 16)
			{
				for (int num2 = 0; num2 < Files.Count; num2++)
				{
					if (Files[num2].Name.Contains(temp[num]))
					{
						File.Delete(persistentDataPath + "/" + SlotList[i].SlotBackupName + "/" + temp[num]);
					}
				}
				continue;
			}
			SaveLoadPrefab component = UnityEngine.Object.Instantiate(SaveLoadPrefab, Align).GetComponent<SaveLoadPrefab>();
			component.NumText.text = "No." + (ItemList.Count + 1);
			component.Main = this;
			component.GetComponent<ScrollEvent>().SR = PSV.Main;
			NewSaveData newSaveData;
			try
			{
				newSaveData = SaveManager.savemanager.XMLDeserialize(persistentDataPath + "/" + SlotList[i].SlotBackupName + "/" + temp[num], isSafe: false);
			}
			catch
			{
				UnityEngine.Object.Destroy(component.gameObject);
				Debug.LogError("손상된 데이터 삭제");
				continue;
			}
			bool flag = false;
			if (newSaveData == null)
			{
				UnityEngine.Object.Destroy(component.gameObject);
				continue;
			}
			if (!newSaveData.IntrolEnd)
			{
				UnityEngine.Object.Destroy(component.gameObject);
				File.Delete(persistentDataPath + "/" + SlotList[i].SlotBackupName + "/" + temp[num]);
				if (i < SlotList.Count - 1)
				{
					if (num == 0)
					{
						flag = true;
					}
					if (num == temp.Count - 15)
					{
						flag = true;
					}
				}
				if (flag)
				{
					UnityEngine.Object.Instantiate(Line, Align).SetActive(value: true);
				}
				continue;
			}
			if (newSaveData.SaveTime == null)
			{
				UnityEngine.Object.Destroy(component.gameObject);
				File.Delete(persistentDataPath + "/" + SlotList[i].SlotBackupName + "/" + temp[num]);
				if (i < SlotList.Count - 1)
				{
					if (num == 0)
					{
						flag = true;
					}
					if (num == temp.Count - 15)
					{
						flag = true;
					}
				}
				if (flag)
				{
					UnityEngine.Object.Instantiate(Line, Align).SetActive(value: true);
				}
				continue;
			}
			component.name = SlotList[i].SlotBackupName;
			component.Index = ItemList.Count;
			component.FileName = SlotList[i].SlotBackupName + "/" + temp[num];
			component.DateText.text = newSaveData.SaveTime;
			component.On.SetActive(value: true);
			component.Off.SetActive(value: false);
			component.MainImage.color = new Color(1f, 1f, 1f, 1f);
			component.NumText.color = new Color(1f, 1f, 1f, 1f);
			component.LoopText.text = string.Format(ScriptLocalization.UI_SaveLoad.LoopNum, newSaveData.LoopNum + newSaveData.TryNum);
			component.CraditText.text = newSaveData.TimeMoney.ToString();
			ItemList.Add(component);
			if (i < SlotList.Count - 1)
			{
				if (num == 0)
				{
					flag = true;
				}
				if (num == temp.Count - 15)
				{
					flag = true;
				}
			}
			if (flag)
			{
				UnityEngine.Object.Instantiate(Line, Align).SetActive(value: true);
			}
		}
		PSV.MainList = ItemList.Cast<object>().ToList();
	}

	private void Update()
	{
		KeyAlign.enabled = !KeyAlign.enabled;
		if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(GamepadManager.XBOX_B_KEY))
		{
			ESCEvent();
		}
		if ((Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(GamepadManager.XBOX_X_KEY)) && IsMain)
		{
			DeleteSlotOn();
		}
		if (GamepadManager.IsPad && Layouts.Count > 0)
		{
			Layouts["MainLayout"].Targets = MainSlotTrs;
			Layouts["BackupLayout"].Targets = BackupTrs;
			Layouts["BackupApplyLayout"].Targets = BackupSlotTrs;
			Layouts["DeleteLayout"].Targets = DeleteTrs;
			if (GamepadManager.Get() == Layouts["BackupLayout"])
			{
				PSV.enabled = true;
			}
			else
			{
				PSV.enabled = false;
			}
		}
	}

	private void ESCEvent()
	{
		if (IsMain)
		{
			base.gameObject.SetActive(value: false);
			Main.CloseSaveLoadUI();
			return;
		}
		IsMain = true;
		MainWindow.SetActive(value: true);
		InfoWindow.SetActive(value: false);
		DeleteInfoWindow.SetActive(value: false);
		SlotLoadObj.SetActive(value: false);
		DeleteSlotObj.SetActive(value: false);
		BackupMain.SetActive(value: false);
		SelectSlotObject.SetActive(value: false);
		ChangeLayout("MainLayout");
	}

	public void Over(SaveLoadPrefab s)
	{
		if (!s.Off.activeSelf)
		{
			s.MainImage.sprite = OverSprite;
		}
	}

	public void Exit(SaveLoadPrefab s)
	{
		if (!s.Off.activeSelf)
		{
			s.MainImage.sprite = NormalSprite;
		}
	}

	public void Click(SaveLoadPrefab s)
	{
		if (!s.Off.activeSelf)
		{
			ChoiceBox.SetParent(s.transform);
			ChoiceBox.anchoredPosition = Vector2.zero;
			ChoiceBox.gameObject.SetActive(value: true);
			NowSelectBackup = s;
			ChildClear.Clear(SelectSlotAlign);
			for (int i = 0; i < SlotList.Count; i++)
			{
				SelectSlotPrefab component = UnityEngine.Object.Instantiate(SelectPrefab, SelectSlotAlign).GetComponent<SelectSlotPrefab>();
				component.Index = i;
				component.Main = this;
				component.Init(SlotList[i]);
			}
			SelectDataObj.Init(s);
			SelectDataObj.gameObject.SetActive(value: true);
			IsMain = false;
			ChangeLayout("BackupApplyLayout");
			SelectSlotObject.gameObject.SetActive(value: true);
		}
	}

	public void SelectSlotObjOff()
	{
		SelectSlotObject.gameObject.SetActive(value: false);
		ChangeLayout("BackupApplyLayout");
	}

	public void ApplyBackupData()
	{
		GetComponent<CanvasGroup>().interactable = false;
		SaveSlot mySlot = NowSelectSlot.MySlot;
		string text = Application.persistentDataPath + "/" + mySlot.SlotName + ".sav";
		if (mySlot.On.activeSelf)
		{
			File.Delete(text);
		}
		if (new FileInfo(Application.persistentDataPath + "/" + NowSelectBackup.FileName).Length >= 1024)
		{
			File.Copy(Application.persistentDataPath + "/" + NowSelectBackup.FileName, text, overwrite: true);
		}
		InfoWindow.SetActive(value: false);
		SelectSlotObject.SetActive(value: false);
		ESCEvent();
		Init();
	}

	public void SlotLoadWindowOn(SaveSlot s)
	{
		NowSaveSlot = s;
		if (s.Off.activeSelf)
		{
			SlotLoadText.text = ScriptLocalization.UI_SaveLoad.NewSlotData;
			SlotLoadTextSub.SetActive(value: false);
		}
		else
		{
			SlotLoadText.text = string.Format(ScriptLocalization.UI_SaveLoad.LoadSlot, s.Index + 1);
			SlotLoadTextSub.SetActive(value: true);
		}
		ChangeLayout("MainBtnLayout");
		SlotLoadObj.SetActive(value: true);
		IsMain = false;
	}

	public void ApplySlotLoad()
	{
		GetComponent<CanvasGroup>().interactable = false;
		SaveManager.savemanager.SetDataPath_Steam_XML(Application.persistentDataPath + "/" + NowSaveSlot.SlotName + ".sav");
		SaveManager.savemanager.SetDataPath_Steam_XML_BackUp(Application.persistentDataPath + "/" + NowSaveSlot.SlotBackupName + "/" + NowSaveSlot.SlotBackupName);
		SaveManager.savemanager.TempSave = new TempSaveData();
		SaveManager.DeleteOneSave();
		if (SaveManager.NowSaveSlot == null)
		{
			SaveManager.NowSaveSlot = new SaveSlotData();
		}
		SaveManager.NowSaveSlot.SaveSlotNum = NowSaveSlot.Index;
		SaveManager.savemanager.SaveSlotSave(SaveManager.NowSaveSlot);
		if (NowSaveSlot.Off.activeSelf)
		{
			SaveManager.NowData = new NewSaveData();
			SaveManager.NowData.SaveInit();
			SaveManager.NowSaveSlot.SaveOptionData();
			Main.CloseSaveLoadUI();
			Main.StartFunc();
			UnityEngine.Object.Destroy(base.gameObject);
		}
		else
		{
			SaveManager.NowData = SaveManager.savemanager.XMLDeserialize(Application.persistentDataPath + "/" + NowSaveSlot.SlotName + ".sav");
			SaveManager.NowSaveSlot.SaveOptionData();
			Main.CloseSaveLoadUI();
			Main.StartFunc();
			UnityEngine.Object.Destroy(base.gameObject);
		}
	}

	private IEnumerator Co_ApplySlotLoad()
	{
		SceneManager.LoadScene("IntroScene", LoadSceneMode.Single);
		yield return new WaitForSeconds(0.2f);
		UIManager.inst.TimeMoney.SetActive(value: false);
		UIManager.inst.PartyInven.gameObject.SetActive(value: false);
		Main.CloseSaveLoadUI();
		try
		{
			UnityEngine.Object.Destroy(base.gameObject);
		}
		catch
		{
		}
	}

	public void DeleteSlotOn()
	{
		ChildClear.Clear(DeleteSlotAlign);
		for (int i = 0; i < SlotList.Count; i++)
		{
			if (!SlotList[i].Off.activeSelf)
			{
				DeleteSlotPrefab component = UnityEngine.Object.Instantiate(DeletePrefab, DeleteSlotAlign).GetComponent<DeleteSlotPrefab>();
				component.Index = i;
				component.Main = this;
				component.Init(SlotList[i]);
			}
		}
		ChangeLayout("DeleteLayout");
		DeleteSlotObj.SetActive(value: true);
		IsMain = false;
	}

	public void DeleteData()
	{
		SaveManager.savemanager.TempSave = new TempSaveData();
		SaveManager.DeleteOneSave();
		File.Delete(Application.persistentDataPath + "/" + NowDeleteSlot.MySlot.SlotName + ".sav");
		DeleteSlotObj.SetActive(value: false);
		DeleteInfoWindow.SetActive(value: false);
		Init();
		ChangeLayout("MainLayout");
	}

	public void ESC()
	{
		Main.CloseSaveLoadUI();
		base.gameObject.SetActive(value: false);
	}

	public void OpenBackupListClick()
	{
		BackupMain.SetActive(value: true);
		IsMain = false;
		ChangeLayout("BackupLayout");
		MainWindow.SetActive(value: false);
	}
}
