using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.Serialization.Formatters.Binary;
using System.Security.Cryptography;
using System.Text;
using System.Xml.Serialization;
using ChronoArkMod;
using ChronoArkMod.ModEditor.CSProject;
using DG.Tweening;
using DarkTonic.MasterAudio;
using Dialogical;
using GameDataEditor;
using I2.Loc;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.SceneManagement;

public class SaveManager : MonoBehaviour
{
	public AudioMixer MainAudio;

	public bool _DebugMode;

	public bool GameplayDemoMode;

	private XmlSerializer serializer;

	internal Type[] PassiveCharTypes;

	private static XmlSerializer _cachedNewSaveDataSerializer;

	private static XmlSerializer _cachedSaveSlotDataSerializer;

	private static XmlSerializer _cachedTempSaveDataSerializer;

	private static Type[] _cachedTempSaveDataSerializerExtraTypes;

	public Dialogue MainDialogue;

	public TempSaveData TempSave;

	public static SaveManager savemanager;

	private SymmetricAlgorithm Secretkey;

	public NewSaveData _NowData = new NewSaveData();

	public SaveSlotData _NowSaveSlot = new SaveSlotData();

	private string DataPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/My Games/Chrono Ark/Save.sav";

	private string DataPath2 = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments) + "/My Games/Chrono Ark/Save0.xml";

	private string DataPath_Steam;

	private string DataPath_Steam_XML;

	private string DataPath_Steam_XML_BackUp;

	private string DataPath_SaveSlot_XML;

	public string DataPath2_Steam;

	public string HopeModeDataPath_Steam;

	public GameObject SoundManagerOriginal;

	public GameObject SoundmanagerNowOn;

	private static List<Resolution> _ResolutionList = new List<Resolution>();

	public static int LoopNum
	{
		get
		{
			if (NowData.LoopNum <= 499)
			{
				NowData.LoopNum = 499;
			}
			return NowData.LoopNum;
		}
	}

	public static int Difficalty => NowData.GameOptions.Difficulty;

	public static NewSaveData NowData
	{
		get
		{
			try
			{
				return savemanager._NowData;
			}
			catch
			{
				return new NewSaveData();
			}
		}
		set
		{
			savemanager._NowData = value;
		}
	}

	public static SaveSlotData NowSaveSlot
	{
		get
		{
			try
			{
				return savemanager._NowSaveSlot;
			}
			catch
			{
				return new SaveSlotData();
			}
		}
		set
		{
			savemanager._NowSaveSlot = value;
		}
	}

	public static List<Resolution> ResolutionList
	{
		get
		{
			if (_ResolutionList.Count == 0)
			{
				_ResolutionList = new List<Resolution>();
				Resolution[] resolutions = Screen.resolutions;
				for (int i = 0; i < resolutions.Length; i++)
				{
					Resolution item = resolutions[i];
					_ = item.width + "x" + item.height;
					float num = (float)item.width / (float)item.height;
					if (item.width <= Display.main.systemWidth && item.height <= Display.main.systemHeight && num > 1.7f && num < 1.8f)
					{
						_ResolutionList.Add(item);
					}
				}
				return _ResolutionList;
			}
			return _ResolutionList;
		}
	}

	private static XmlSerializer GetNewSaveDataSerializer()
	{
		if (_cachedNewSaveDataSerializer == null)
		{
			_cachedNewSaveDataSerializer = new XmlSerializer(typeof(NewSaveData));
		}
		return _cachedNewSaveDataSerializer;
	}

	private static XmlSerializer GetSaveSlotDataSerializer()
	{
		if (_cachedSaveSlotDataSerializer == null)
		{
			_cachedSaveSlotDataSerializer = new XmlSerializer(typeof(SaveSlotData));
		}
		return _cachedSaveSlotDataSerializer;
	}

	private static XmlSerializer GetTempSaveDataSerializer(Type[] extraTypes)
	{
		if (_cachedTempSaveDataSerializer == null || _cachedTempSaveDataSerializerExtraTypes != extraTypes)
		{
			_cachedTempSaveDataSerializer = new XmlSerializer(typeof(TempSaveData), extraTypes);
			_cachedTempSaveDataSerializerExtraTypes = extraTypes;
		}
		return _cachedTempSaveDataSerializer;
	}

	public static Dialogue DialoguePlay(DialogueTree Tree)
	{
		savemanager.MainDialogue.DialogueEnd.RemoveAllListeners();
		savemanager.MainDialogue.tree = Tree;
		savemanager.MainDialogue.Activate();
		return savemanager.MainDialogue;
	}

	public static void AudioInit()
	{
		savemanager.MainAudio.DOSetFloat("BGMCutoff", 22000f, 1f);
		savemanager.MainAudio.DOSetFloat("BGMPitch", 1f, 1f);
	}

	public string GetDataPath_Steam_XML()
	{
		return DataPath_Steam_XML;
	}

	public void SetDataPath_Steam_XML(string s)
	{
		DataPath_Steam_XML = s;
	}

	public void SetDataPath_Steam_XML_BackUp(string s)
	{
		DataPath_Steam_XML_BackUp = s;
	}

	public void DeleteTempSave()
	{
		if (!NowData.GameOptions.CasualMode)
		{
			DeleteOneSave();
		}
	}

	public void InputNoneDataSavefile()
	{
	}

	public static void TryNumPlus()
	{
		NowData.TryNum++;
		if (PlayData.TSavedata.SavedNowItems.Count != 0)
		{
			NowData.SavedPreviousItems.Clear();
			NowData.SavedPreviousItems.AddRange(PlayData.TSavedata.SavedNowItems);
			PlayData.TSavedata.SavedNowItems.Clear();
		}
	}

	public static void QuitSave()
	{
		if (SceneManager.GetActiveScene().name == "Main" || SceneManager.GetActiveScene().name == "MainOption" || (SceneManager.GetActiveScene().name == "Battle" && BattleSystem.instance != null))
		{
			return;
		}
		if (SceneManager.GetActiveScene().name != "Battle" && SceneManager.GetActiveScene().name == "Field" && PlayData.GameStarted && !PlayData.StoryPart)
		{
			savemanager.ProgressOneSave();
			return;
		}
		if (PlayData.GameStarted && savemanager._NowData.TryNum >= 5)
		{
			savemanager._NowData.TryNum++;
		}
		if (PlayData.TSavedata.SavedNowItems.Count != 0)
		{
			NowData.SavedPreviousItems.Clear();
			NowData.SavedPreviousItems.AddRange(PlayData.TSavedata.SavedNowItems);
			PlayData.TSavedata.SavedNowItems.Clear();
		}
		savemanager.DeleteTempSave();
		savemanager.Save();
	}

	public void OnApplicationQuit()
	{
		QuitSave();
		Debug.Log("QuitSave: " + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));
		if (SceneManager.GetActiveScene().name != "Main")
		{
			string destFileName = DataPath_Steam_XML_BackUp + DateTime.Now.ToString("yyyy-MM-dd-HH") + ".sav";
			if (File.Exists(DataPath_Steam_XML) && new FileInfo(DataPath_Steam_XML).Length >= 1024)
			{
				File.Copy(DataPath_Steam_XML, destFileName, overwrite: true);
			}
		}
		try
		{
			string text = Path.Combine(Application.persistentDataPath, "UnityLogOutPut");
			Directory.CreateDirectory(text);
			FileInfo[] files = new DirectoryInfo(text).GetFiles();
			File.Copy(destFileName: Path.Combine(text, (files.Length > 4) ? files.OrderByDescending((FileInfo file) => file.LastWriteTime).Last().Name : $"output_log_{files.Length}.txt"), sourceFileName: Path.Combine(Application.persistentDataPath, "output_log.txt"), overwrite: true);
			Debug.Log("outputlog made");
			CSProjectManager.KillProcess();
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
			Debug.Log("outputlog error");
		}
		AddressableLoadManager.UnloadAllAddressableData();
		Debug.Log("종료됨");
	}

	public void InitSavepath()
	{
		Secretkey = new DESCryptoServiceProvider();
		Secretkey.Key = Encoding.ASCII.GetBytes("dkrldkwj");
		Secretkey.IV = Encoding.ASCII.GetBytes("dkrldkwj");
		DataPath_Steam = Application.persistentDataPath + "/Save.sav";
		DataPath2_Steam = Application.persistentDataPath + "/Save0.sav";
		HopeModeDataPath_Steam = Application.persistentDataPath + "/Hopemode.sav";
		DataPath_Steam_XML = Application.persistentDataPath + "/Save1.sav";
		DataPath_Steam_XML_BackUp = Application.persistentDataPath + "/Save1BackUp/Save1BackUp.sav";
		DataPath_SaveSlot_XML = Application.persistentDataPath + "/SaveSlot.sav";
	}

	private void Awake()
	{
		Application.targetFrameRate = 144;
		SceneManager.sceneLoaded += OnSceneLoaded;
		if (savemanager == null)
		{
			Application.SetStackTraceLogType(LogType.Exception, StackTraceLogType.ScriptOnly);
			Application.SetStackTraceLogType(LogType.Error, StackTraceLogType.ScriptOnly);
			Application.SetStackTraceLogType(LogType.Assert, StackTraceLogType.ScriptOnly);
			InitSavepath();
			if (savemanager == null)
			{
				UnityEngine.Object.DontDestroyOnLoad(base.gameObject);
				savemanager = this;
				if (SceneManager.GetActiveScene().name == "Battle")
				{
					base.gameObject.AddComponent<LocalizeManager>();
				}
			}
			else if (savemanager != this)
			{
				UnityEngine.Object.Destroy(base.gameObject);
				return;
			}
			try
			{
				ModManager.Init();
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
			}
			try
			{
				MasterAudio.SetBusVolumeByName("Ambi", 1f);
				MasterAudio.SetBusVolumeByName("SE", 1f);
				MasterAudio.SetBusVolumeByName("BGM", 1f);
				MasterAudio.SetBusVolumeByName("StoryBGM", 1f);
				MasterAudio.SetBusVolumeByName("3DSE", 1f);
				MasterAudio.SetBusVolumeByName("SE2", 1f);
			}
			catch
			{
			}
			GDEDataManager.Init();
		}
		else if (savemanager != this)
		{
			UnityEngine.Object.Destroy(base.gameObject);
			return;
		}
		if (SoundmanagerNowOn == null)
		{
			SoundmanagerNowOn = UnityEngine.Object.Instantiate(SoundManagerOriginal);
		}
	}

	private void OnApplicationFocus(bool hasFocus)
	{
		if (hasFocus)
		{
			Application.targetFrameRate = (NowData.GameOptions.LowSpecMode ? 60 : 144);
		}
	}

	private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
	{
		Application.targetFrameRate = (NowData.GameOptions.LowSpecMode ? 60 : 144);
	}

	public void Start()
	{
		Application.targetFrameRate = 144;
		InitSavepath();
		SaveSlotLoad();
		Load();
		Application.targetFrameRate = 144;
		Mod_StatChangeMod.LoadFile();
		OptionApply(Graphicset: true, LangSet: true);
	}

	private string GetFileSize(double byteCount)
	{
		string result = "0 Bytes";
		if (byteCount >= 1073741824.0)
		{
			result = $"{byteCount / 1073741824.0:##.##}" + " GB";
		}
		else if (byteCount >= 1048576.0)
		{
			result = $"{byteCount / 1048576.0:##.##}" + " MB";
		}
		else if (byteCount >= 1024.0)
		{
			result = $"{byteCount / 1024.0:##.##}" + " KB";
		}
		else if (byteCount > 0.0 && byteCount < 1024.0)
		{
			result = byteCount + " Bytes";
		}
		return result;
	}

	public void Save()
	{
		try
		{
			if (File.Exists(DataPath_Steam_XML))
			{
				FileInfo fileInfo = new FileInfo(DataPath_Steam_XML);
				Debug.Log(DataPath_Steam_XML + " 백업파일남김 시작 현재 세이브 파일의 크기 : " + GetFileSize(fileInfo.Length));
				if (fileInfo.Length >= 1024)
				{
					File.Copy(DataPath_Steam_XML, DataPath_Steam_XML_BackUp + DateTime.Now.ToString("yyyy-MM-dd-HH") + ".sav", overwrite: true);
					Debug.Log(DataPath_Steam_XML_BackUp + " 백업파일 카피완료 크기 : " + GetFileSize(fileInfo.Length));
				}
			}
		}
		catch
		{
		}
		try
		{
			NowData.SaveTime = DateTime.Now.ToString("yyyy / MM / dd  HH:mm");
			XMLSerialize(NowData, DataPath_Steam_XML);
		}
		catch
		{
		}
	}

	public void Save(string dataPath, string dataPath_Backup, NewSaveData saveData)
	{
		try
		{
			if (File.Exists(dataPath))
			{
				FileInfo fileInfo = new FileInfo(dataPath);
				Debug.Log(DataPath_Steam_XML + " 백업파일남김 시작 현재 세이브 파일의 크기 : " + GetFileSize(fileInfo.Length));
				if (fileInfo.Length >= 1024)
				{
					File.Copy(dataPath, dataPath_Backup, overwrite: true);
					Debug.Log(DataPath_Steam_XML_BackUp + " 백업파일 카피완료 크기 : " + GetFileSize(fileInfo.Length));
				}
			}
		}
		catch
		{
		}
		try
		{
			saveData.SaveTime = DateTime.Now.ToString("yyyy / MM / dd  HH:mm");
			XMLSerialize(saveData, dataPath);
		}
		catch
		{
		}
	}

	public void ProgressOneSaveDebug()
	{
		TempSave = PlayData.TSavedata;
		TempSave.Save();
		TempSaveData tempSave = TempSave;
		if (tempSave != null)
		{
			DirectoryInfo directoryInfo = new DirectoryInfo(Application.persistentDataPath + "/Debug");
			if (!directoryInfo.Exists)
			{
				directoryInfo.Create();
			}
			serializer = GetTempSaveDataSerializer(PassiveCharTypes);
			using TextWriter textWriter = new StreamWriter(Application.persistentDataPath + "/Debug/" + DateTime.Now.ToString("MM-dd-HH-mm") + ".sav");
			serializer.Serialize(textWriter, tempSave);
		}
	}

	public void ProgressOneSave()
	{
		TempSave = PlayData.TSavedata;
		Debug.Log("일회성 세이브 작성 시작");
		TempSave.Save();
		TempSaveData tempSave = TempSave;
		Debug.Log("일회성 세이브 파싱 완료");
		if (tempSave != null)
		{
			XMLSerialize(tempSave, DataPath2_Steam);
		}
	}

	public void OneSaveLoad()
	{
		TempSave.Load();
	}

	public static void DeleteOneSave()
	{
		TempSaveData tempSaveData = new TempSaveData();
		tempSaveData.DeletedFile = true;
		if (tempSaveData != null)
		{
			savemanager.XMLSerialize(tempSaveData, savemanager.DataPath2_Steam);
		}
	}

	public void SaveSlotSave(SaveSlotData data)
	{
		try
		{
			if (!File.Exists(DataPath_SaveSlot_XML))
			{
				File.Create(DataPath_SaveSlot_XML);
			}
		}
		catch
		{
		}
		try
		{
			serializer = GetSaveSlotDataSerializer();
			using TextWriter textWriter = new StreamWriter(DataPath_SaveSlot_XML);
			serializer.Serialize(textWriter, data);
		}
		catch
		{
		}
	}

	public void SaveSlotLoad()
	{
		if (!File.Exists(DataPath_SaveSlot_XML))
		{
			MakeNewSaveSlotData();
			return;
		}
		NowSaveSlot = XMLDeserialize_SaveSlot(DataPath_SaveSlot_XML);
		switch (NowSaveSlot.SaveSlotNum)
		{
		case 0:
			SetDataPath_Steam_XML(Application.persistentDataPath + "/Save1.sav");
			SetDataPath_Steam_XML_BackUp(Application.persistentDataPath + "/Save1BackUp/Save1BackUp");
			break;
		case 1:
			SetDataPath_Steam_XML(Application.persistentDataPath + "/Save2.sav");
			SetDataPath_Steam_XML_BackUp(Application.persistentDataPath + "/Save2BackUp/Save2BackUp");
			break;
		case 2:
			SetDataPath_Steam_XML(Application.persistentDataPath + "/Save3.sav");
			SetDataPath_Steam_XML_BackUp(Application.persistentDataPath + "/Save3BackUp/Save3BackUp");
			break;
		}
		Debug.Log(savemanager.GetDataPath_Steam_XML());
	}

	public void MakeNewSaveSlotData()
	{
		if (NowSaveSlot == null)
		{
			NowSaveSlot = new SaveSlotData();
			NowSaveSlot.SaveInit();
		}
		NowSaveSlot.SoundMainVolume = 90;
		NowSaveSlot.SoundEffectVolume = 70;
		NowSaveSlot.SoundBGMVolume = 100;
		OptionApply(Graphicset: false, LangSet: false);
		SaveSlotSave(NowSaveSlot);
	}

	private SaveSlotData XMLDeserialize_SaveSlot(string filePath)
	{
		SaveSlotData saveSlotData = null;
		FileStream fileStream = null;
		XmlSerializer saveSlotDataSerializer = GetSaveSlotDataSerializer();
		fileStream = new FileStream(filePath, FileMode.Open);
		try
		{
			saveSlotData = (SaveSlotData)saveSlotDataSerializer.Deserialize(fileStream);
			fileStream.Close();
			return saveSlotData;
		}
		catch
		{
			fileStream.Close();
			MakeNewSaveSlotData();
			Debug.Log("SlotLoad Error");
			return NowSaveSlot;
		}
	}

	private void XMLSerialize(NewSaveData data, string filePath)
	{
		serializer = GetNewSaveDataSerializer();
		try
		{
			Debug.Log("세이브 시작");
			using (FileStream stream = File.Open(filePath, FileMode.Create, FileAccess.Write, FileShare.None))
			{
				using StreamWriter textWriter = new StreamWriter(stream);
				serializer.Serialize(textWriter, data);
			}
			if (File.Exists(filePath))
			{
				FileInfo fileInfo = new FileInfo(filePath);
				Debug.Log("세이브 완료. 파일 크기 : " + GetFileSize(fileInfo.Length));
			}
		}
		catch (Exception arg)
		{
			Debug.LogError($"Failed to serialize data: {arg}");
		}
	}

	private void XMLSerialize(TempSaveData data, string filePath)
	{
		using FileStream fileStream = File.Open(filePath, FileMode.Create, FileAccess.Write, FileShare.None);
		using CryptoStream stream = new CryptoStream(fileStream, Secretkey.CreateEncryptor(), CryptoStreamMode.Write);
		using StreamWriter textWriter = new StreamWriter(stream, Encoding.UTF8);
		try
		{
			serializer = GetTempSaveDataSerializer(PassiveCharTypes);
			serializer.Serialize(textWriter, data);
			Debug.Log("일회성 세이브 작성 완료 파일크기 : " + GetFileSize(fileStream.Length));
		}
		catch
		{
			Debug.Log("일회성 세이브 작성 실패");
		}
	}

	public NewSaveData XMLDeserialize(string filePath, bool isSafe = true)
	{
		NewSaveData result = null;
		XmlSerializer newSaveDataSerializer = GetNewSaveDataSerializer();
		if (isSafe)
		{
			try
			{
				using FileStream stream = new FileStream(filePath, FileMode.Open);
				result = (NewSaveData)newSaveDataSerializer.Deserialize(stream);
			}
			catch
			{
				Debug.Log("Load2 Error");
			}
		}
		else
		{
			using FileStream stream2 = new FileStream(filePath, FileMode.Open);
			result = (NewSaveData)newSaveDataSerializer.Deserialize(stream2);
		}
		return result;
	}

	public TempSaveData XMLDeserialize_TempData(string filePath, bool NonCrypto)
	{
		Debug.Log("일회성 세이브 로드 시작");
		if (NonCrypto)
		{
			FileStream fileStream = null;
			serializer = GetTempSaveDataSerializer(PassiveCharTypes);
			fileStream = new FileStream(filePath, FileMode.Open);
			try
			{
				TempSave = (TempSaveData)serializer.Deserialize(fileStream);
				fileStream.Close();
			}
			catch
			{
				fileStream.Close();
				Debug.Log("Load2 Error");
				TempSave = null;
				try
				{
					File.Delete(filePath);
				}
				catch
				{
				}
				Debug.Log("손상된 일회성 세이브 파일 삭제 완료");
			}
		}
		else
		{
			try
			{
				using FileStream fileStream2 = File.Open(filePath, FileMode.Open);
				Debug.Log("감지된 일회성 세이브 파일 크기 : " + GetFileSize(fileStream2.Length));
				using CryptoStream stream = new CryptoStream(fileStream2, Secretkey.CreateDecryptor(), CryptoStreamMode.Read);
				using StreamReader textReader = new StreamReader(stream, Encoding.UTF8);
				serializer = GetTempSaveDataSerializer(PassiveCharTypes);
				TempSave = (TempSaveData)serializer.Deserialize(textReader);
				Debug.Log("일회성 세이브 로드 완료");
			}
			catch
			{
				Debug.Log("일회성 세이브 로드 실패. 손상된 파일 삭제.");
				TempSave = null;
				try
				{
					File.Delete(filePath);
				}
				catch
				{
				}
			}
		}
		return TempSave;
	}

	public void Load()
	{
		if (!File.Exists(DataPath_Steam_XML) && !File.Exists(DataPath_Steam))
		{
			NowData = new NewSaveData();
			NowData.SaveInit();
			Debug.Log("로드시 세이브 파일 감지되지 않음. 신규 세이브 작성");
			return;
		}
		if (File.Exists(DataPath_Steam))
		{
			try
			{
				BinaryFormatter binaryFormatter = new BinaryFormatter();
				FileStream fileStream = File.Open(DataPath_Steam, FileMode.Open);
				SaveData oldsave = binaryFormatter.Deserialize(fileStream) as SaveData;
				NowData.OldDataInput(oldsave);
				fileStream.Close();
			}
			finally
			{
				File.Copy(DataPath_Steam, DataPath_Steam + "backup", overwrite: true);
			}
			if (NowData.GameVersion == 0)
			{
				SaveDelete();
			}
			if (NowData.GameVersion == 1)
			{
				NowData.GameOptions.SoundMainVolume = 90;
				NowData.GameOptions.SoundBGMVolume = 70;
				NowData.GameOptions.SoundEffectVolume = 100;
				NowData.GameVersion = 2;
			}
			if (NowData.GameVersion == 2)
			{
				NowData.Try1Ark = false;
				NowData.LoopNum = 499;
				NowData.TryNum = 0;
				NowData.ViewDream1 = false;
				NowData.TutorialEnd = false;
				NowData.GameOptions.Difficulty = 0;
				NowData.GameVersion = 3;
			}
			if (NowData.unlockList.UnlockBoss == null)
			{
				NowData.unlockList.UnlockBoss = new List<string>();
				NowData.unlockList.SkillPreView = new List<string>();
				NowData.unlockList.UnlockCharacter = new List<string>();
			}
			NowData.Try1Ark = false;
			Debug.Log("Load");
			TempSaveLoadFile();
			File.Delete(DataPath_Steam);
			Save();
		}
		if (File.Exists(DataPath_Steam_XML))
		{
			FileInfo fileInfo = new FileInfo(DataPath_Steam_XML);
			Debug.Log("로드 : 세이브 파일 감지됨. 세이브 파일 크기 : " + GetFileSize(fileInfo.Length));
			NowData = XMLDeserialize(DataPath_Steam_XML);
			if (NowData == null && File.Exists(DataPath_Steam_XML_BackUp))
			{
				NowData = XMLDeserialize(DataPath_Steam_XML_BackUp);
			}
			if (NowData == null)
			{
				NowData = new NewSaveData();
				NowData.SaveInit();
				return;
			}
		}
		bool flag = false;
		if (NowData != null && NowData.GameVersion <= 4)
		{
			flag = true;
			NowData.GameVersion = 5;
			if (NowData.storydata == null || (NowData.storydata != null && NowData.storydata.MainStoryProgress < 4))
			{
				NowData.GameOptions.Difficulty = 0;
				NowData.TryNum = 1;
				NowData.ViewDream1 = false;
				NowData.TutorialEnd = true;
				NowData.IntrolEnd = false;
				NowData.ViewLoop = false;
				NowData.ViewReti = false;
				NowData.ModeSelectView = false;
				NowData.GameOptions.Language = NowSaveSlot.SaveLanguage;
				NowSaveSlot.SaveOptionData();
				if (NowData.storydata == null)
				{
					NowData.storydata = new StoryData();
				}
				if (NowData.storydata != null)
				{
					NowData.storydata.MainStoryProgress = 0;
					NowData.storydata.NowPart = StoryProgress.NONE;
				}
			}
		}
		if (NowData != null && NowData.GameVersion <= 5)
		{
			flag = true;
			NowData.GameVersion = 6;
		}
		if (NowData != null && NowData.GameVersion <= 6)
		{
			flag = true;
			NowData.GameVersion = 7;
			if (NowData.storydata != null && NowData.storydata.MainStoryProgress < 4 && NowData.storydata.MainStoryProgress >= 2)
			{
				NowData.storydata.MainStoryProgress = 2;
			}
		}
		if (NowData != null && NowData.GameVersion <= 7)
		{
			flag = true;
			NowData.GameVersion = 8;
		}
		if (NowData != null && NowData.GameVersion <= 8)
		{
			flag = true;
			if (NowData.storydata.MainStoryProgress >= 4)
			{
				NowData.statistics.BossKIllAdd(GDEItemKeys.EnemyQueue_Queue_S4_King);
			}
			NowData.GameVersion = 9;
		}
		if (NowData != null && NowData.GameVersion <= 9)
		{
			flag = true;
			RecordUpdateKey();
			NowData.GameVersion = 10;
		}
		if (NowData != null && NowData.GameVersion <= 10)
		{
			flag = true;
			int num = 60;
			if (ResolutionList.Count <= NowData.GameOptions.resolution)
			{
				NowData.GameOptions.resolution = 0;
			}
			if (-1 >= NowData.GameOptions.resolution)
			{
				NowData.GameOptions.resolution = 0;
			}
			num = ((Screen.currentResolution.refreshRate < 60) ? Screen.resolutions[NowData.GameOptions.resolution].refreshRate : Screen.currentResolution.refreshRate);
			NowData.GameOptions.resolution = 0;
			for (int i = 0; i < ResolutionList.Count; i++)
			{
				if (ResolutionList[i].width == Display.main.systemWidth && ResolutionList[i].height == Display.main.systemHeight && ResolutionList[i].refreshRate == num)
				{
					NowData.GameOptions.resolution = i;
					break;
				}
			}
			NowData.GameVersion = 11;
		}
		if (NowData != null && NowData.GameVersion <= 11)
		{
			flag = true;
			if (NowData.storydata.MainStoryProgress >= 3)
			{
				NowData.storydata.IsStoryNotice = false;
			}
			NowData.GameVersion = 12;
		}
		if (NowData != null && NowData.GameVersion <= 12)
		{
			flag = true;
			if (NowData.storydata.MainStoryProgress == 9)
			{
				NowData.statistics.NormalEndingClear = true;
			}
			NowData.GameVersion = 13;
		}
		if (NowData != null && NowData.GameVersion <= 13)
		{
			flag = true;
			NowData.EnableSkins.Clear();
			NowData.GameVersion = 14;
		}
		if (NowData.storydata.MainStoryProgress == 7 && NowData.storydata.IsNotice)
		{
			flag = true;
			NowData.storydata.IsNotice = false;
		}
		if (flag)
		{
			Save();
		}
		List<int> list = new List<int>();
		list.Add(1);
		list.Add(2);
		list.Add(3);
		list.Remove(NowSaveSlot.SaveSlotNum + 1);
		foreach (int item in list)
		{
			VersionUpdate(item);
		}
		TempSaveLoad();
		if (FontLoader.inst != null)
		{
			FontLoader.inst.fontload();
		}
		else if (UIManager.inst != null)
		{
			UIManager.inst.fontload();
		}
	}

	private void VersionUpdate(int saveNum)
	{
		string text = Application.persistentDataPath + "/Save" + saveNum + ".sav";
		string dataPath_Backup = Application.persistentDataPath + "/Save" + saveNum + "BackUp/Save" + saveNum + "BackUp .sav";
		NewSaveData newSaveData = null;
		try
		{
			if (File.Exists(text))
			{
				newSaveData = XMLDeserialize(text, isSafe: false);
			}
		}
		catch
		{
			return;
		}
		if (newSaveData == null)
		{
			return;
		}
		if (newSaveData.GameVersion == 1)
		{
			newSaveData.GameOptions.SoundMainVolume = 90;
			newSaveData.GameOptions.SoundBGMVolume = 70;
			newSaveData.GameOptions.SoundEffectVolume = 100;
			newSaveData.GameVersion = 2;
		}
		if (newSaveData.GameVersion == 2)
		{
			newSaveData.Try1Ark = false;
			newSaveData.LoopNum = 499;
			newSaveData.TryNum = 0;
			newSaveData.ViewDream1 = false;
			newSaveData.TutorialEnd = false;
			newSaveData.GameOptions.Difficulty = 0;
			newSaveData.GameVersion = 3;
		}
		if (newSaveData.unlockList.UnlockBoss == null)
		{
			newSaveData.unlockList.UnlockBoss = new List<string>();
			newSaveData.unlockList.SkillPreView = new List<string>();
			newSaveData.unlockList.UnlockCharacter = new List<string>();
		}
		newSaveData.Try1Ark = false;
		bool flag = false;
		if (newSaveData != null && newSaveData.GameVersion <= 4)
		{
			flag = true;
			newSaveData.GameVersion = 5;
			if (newSaveData.storydata == null)
			{
				newSaveData.storydata = new StoryData();
			}
			if (newSaveData.storydata != null)
			{
				newSaveData.storydata.MainStoryProgress = 0;
				newSaveData.storydata.NowPart = StoryProgress.NONE;
			}
		}
		if (newSaveData != null && newSaveData.GameVersion <= 5)
		{
			flag = true;
			newSaveData.GameVersion = 6;
		}
		if (newSaveData != null && newSaveData.GameVersion <= 6)
		{
			flag = true;
			newSaveData.GameVersion = 7;
		}
		if (newSaveData != null && newSaveData.GameVersion <= 7)
		{
			flag = true;
			newSaveData.GameVersion = 8;
		}
		if (newSaveData != null && newSaveData.GameVersion <= 8)
		{
			flag = true;
			if (newSaveData.storydata.MainStoryProgress >= 4)
			{
				newSaveData.statistics.BossKIllAdd(GDEItemKeys.EnemyQueue_Queue_S4_King);
			}
			newSaveData.GameVersion = 9;
		}
		if (newSaveData != null && newSaveData.GameVersion <= 9)
		{
			flag = true;
			RecordUpdateKey();
			newSaveData.GameVersion = 10;
		}
		if (newSaveData != null && newSaveData.GameVersion <= 10)
		{
			flag = true;
			int num = 60;
			if (ResolutionList.Count <= newSaveData.GameOptions.resolution)
			{
				newSaveData.GameOptions.resolution = 0;
			}
			if (-1 >= newSaveData.GameOptions.resolution)
			{
				newSaveData.GameOptions.resolution = 0;
			}
			num = ((Screen.currentResolution.refreshRate < 60) ? Screen.resolutions[newSaveData.GameOptions.resolution].refreshRate : Screen.currentResolution.refreshRate);
			newSaveData.GameOptions.resolution = 0;
			for (int i = 0; i < ResolutionList.Count; i++)
			{
				if (ResolutionList[i].width == Display.main.systemWidth && ResolutionList[i].height == Display.main.systemHeight && ResolutionList[i].refreshRate == num)
				{
					newSaveData.GameOptions.resolution = i;
					break;
				}
			}
			newSaveData.GameVersion = 11;
		}
		if (newSaveData != null && newSaveData.GameVersion <= 11)
		{
			flag = true;
			if (newSaveData.storydata.MainStoryProgress >= 3)
			{
				newSaveData.storydata.IsStoryNotice = false;
			}
			newSaveData.GameVersion = 12;
		}
		if (newSaveData != null && newSaveData.GameVersion <= 12)
		{
			flag = true;
			if (newSaveData.storydata.MainStoryProgress == 9)
			{
				newSaveData.statistics.NormalEndingClear = true;
			}
			newSaveData.GameVersion = 13;
		}
		if (newSaveData.storydata.MainStoryProgress == 7 && newSaveData.storydata.IsNotice)
		{
			flag = true;
			newSaveData.storydata.IsNotice = false;
		}
		if (flag)
		{
			Save(text, dataPath_Backup, newSaveData);
		}
	}

	public void TempSaveLoadFile()
	{
		if (File.Exists(DataPath2_Steam))
		{
			TempSave = XMLDeserialize_TempData(DataPath2_Steam, NonCrypto: false);
			Debug.Log("Load2");
		}
	}

	private void RecordUpdateKey()
	{
		List<string> list = new List<string>();
		if (NowData.unlockList.UnlockRecord.Contains(GDEItemKeys.Item_Misc_Record_1))
		{
			list.Add(ScriptRecordLocalization.RecordKeys.ProjectProgress_Key);
			NowData.unlockList.UnlockRecord.Remove(GDEItemKeys.Item_Misc_Record_1);
		}
		if (NowData.unlockList.UnlockRecord.Contains(GDEItemKeys.Item_Misc_Record_2))
		{
			list.Add(ScriptRecordLocalization.RecordKeys.Project2_Key);
			NowData.unlockList.UnlockRecord.Remove(GDEItemKeys.Item_Misc_Record_2);
		}
		if (NowData.unlockList.UnlockRecord.Contains(GDEItemKeys.Item_Misc_Record_3))
		{
			list.Add(ScriptRecordLocalization.RecordKeys.WarmDay_Key);
			NowData.unlockList.UnlockRecord.Remove(GDEItemKeys.Item_Misc_Record_3);
		}
		if (NowData.unlockList.UnlockRecord.Contains(GDEItemKeys.Item_Misc_Record_4))
		{
			list.Add(ScriptRecordLocalization.RecordKeys.With66as7JWI_Key);
			NowData.unlockList.UnlockRecord.Remove(GDEItemKeys.Item_Misc_Record_4);
		}
		if (NowData.unlockList.UnlockRecord.Contains(GDEItemKeys.Item_Misc_Record_5))
		{
			list.Add(ScriptRecordLocalization.RecordKeys.OldPicture_Key);
			NowData.unlockList.UnlockRecord.Remove(GDEItemKeys.Item_Misc_Record_5);
		}
		if (NowData.unlockList.UnlockRecord.Contains(GDEItemKeys.Item_Misc_Record_6))
		{
			list.Add(ScriptRecordLocalization.RecordKeys.LucyDiary_Key);
			NowData.unlockList.UnlockRecord.Remove(GDEItemKeys.Item_Misc_Record_6);
		}
		if (NowData.unlockList.UnlockRecord.Contains(GDEItemKeys.Item_Misc_Record_7))
		{
			list.Add(ScriptRecordLocalization.RecordKeys.Betrayal_Key);
			NowData.unlockList.UnlockRecord.Remove(GDEItemKeys.Item_Misc_Record_7);
		}
		if (NowData.unlockList.UnlockRecord.Contains(GDEItemKeys.Item_Misc_Record_8))
		{
			list.Add(ScriptRecordLocalization.RecordKeys.OldDiary_Key);
			NowData.unlockList.UnlockRecord.Remove(GDEItemKeys.Item_Misc_Record_8);
		}
		if (NowData.unlockList.UnlockRecord.Contains(GDEItemKeys.Item_Misc_Record_9))
		{
			list.Add(ScriptRecordLocalization.RecordKeys.News_Key);
			NowData.unlockList.UnlockRecord.Remove(GDEItemKeys.Item_Misc_Record_9);
		}
		if (list.Count <= 0)
		{
			return;
		}
		foreach (string item in list)
		{
			NowData.unlockList.UnlockRecord.Add(item);
		}
	}

	public void TempSaveLoad()
	{
		if (!File.Exists(DataPath2_Steam))
		{
			return;
		}
		TempSave = XMLDeserialize_TempData(DataPath2_Steam, NonCrypto: false);
		Debug.Log("LoadTempSave");
		if (ModManager.LoadedMods.Count > 0)
		{
			Debug.Log("Loading mods list:\n");
			foreach (string loadedMod in ModManager.LoadedMods)
			{
				Debug.Log(loadedMod + "\n");
			}
		}
		if (TempSave != null && TempSave.StageNum == 0)
		{
			TempSave = new TempSaveData();
		}
	}

	public TempSaveData TempSaveCheck()
	{
		TempSaveData tempSaveData = null;
		try
		{
			return XMLDeserialize_TempData(DataPath2_Steam, NonCrypto: false);
		}
		catch
		{
			return null;
		}
	}

	public void SaveDelete()
	{
		Option gameOptions = NowData.GameOptions;
		gameOptions.Difficulty = 0;
		NowData = new NewSaveData();
		NowData.SaveInit(gameOptions);
		Save();
	}

	public void OptionApply(bool Graphicset, bool LangSet)
	{
		MainAudio.SetFloat("MasterVolume", Mathf.Log10((float)((double)Misc.PerToNum(1f, NowData.GameOptions.SoundMainVolume) + 0.0001)) * 20f);
		MainAudio.SetFloat("BGMVolume", Mathf.Log10((float)((double)Misc.PerToNum(1f, NowData.GameOptions.SoundBGMVolume) + 0.0001)) * 20f);
		MainAudio.SetFloat("SEVolume", Mathf.Log10((float)((double)Misc.PerToNum(1f, NowData.GameOptions.SoundEffectVolume) + 0.0001)) * 20f);
		if (Graphicset)
		{
			if (ResolutionList.Count <= NowData.GameOptions.resolution)
			{
				NowData.GameOptions.resolution = 0;
			}
			Resolution resolution = ResolutionList[NowData.GameOptions.resolution];
			if (NowData.GameOptions.ScreenMode == 0)
			{
				Screen.fullScreen = true;
				Screen.SetResolution(resolution.width, resolution.height, FullScreenMode.FullScreenWindow, resolution.refreshRate);
			}
			else if (NowData.GameOptions.ScreenMode == 1)
			{
				Screen.fullScreen = false;
				Screen.SetResolution(resolution.width, resolution.height, FullScreenMode.FullScreenWindow, resolution.refreshRate);
			}
			else if (NowData.GameOptions.ScreenMode == 2)
			{
				Screen.fullScreen = false;
				Screen.SetResolution(resolution.width, resolution.height, FullScreenMode.Windowed, resolution.refreshRate);
			}
			if (NowData.GameOptions.TextureQuality == 0)
			{
				QualitySettings.masterTextureLimit = 0;
			}
			else if (NowData.GameOptions.LowSpecMode)
			{
				QualitySettings.masterTextureLimit = 2;
			}
			else
			{
				QualitySettings.masterTextureLimit = 1;
			}
			if (NowData.GameOptions.VSync)
			{
				QualitySettings.vSyncCount = 1;
			}
			else
			{
				QualitySettings.vSyncCount = 0;
			}
			if (NowData.GameOptions.Antialiasing)
			{
				QualitySettings.antiAliasing = 0;
			}
			else
			{
				QualitySettings.antiAliasing = 2;
			}
			if (NowData.GameOptions.Shadow)
			{
				QualitySettings.shadows = ShadowQuality.Disable;
			}
			else
			{
				QualitySettings.shadows = ShadowQuality.All;
			}
			if (NowData.GameOptions.LowSpecMode)
			{
				QualitySettings.anisotropicFiltering = AnisotropicFiltering.Disable;
				QualitySettings.pixelLightCount = 0;
			}
			else
			{
				QualitySettings.anisotropicFiltering = AnisotropicFiltering.ForceEnable;
				QualitySettings.pixelLightCount = 4;
			}
			GameObject[] array = GameObject.FindGameObjectsWithTag("MainCamera");
			foreach (GameObject gameObject in array)
			{
				if (gameObject.GetComponent<CameraOptionSetting>() != null)
				{
					gameObject.GetComponent<CameraOptionSetting>().Start();
				}
			}
			if (NowData.GameOptions.LowSpecMode)
			{
				Application.targetFrameRate = 60;
			}
			else
			{
				Application.targetFrameRate = 144;
			}
		}
		if (LangSet)
		{
			LangSetOnly();
		}
		Debug.Log("Setting");
	}

	public static void LangSetOnly()
	{
		if (NowSaveSlot != null)
		{
			switch (NowSaveSlot.SaveLanguage)
			{
			case 0:
				SetLanguage.ApplyLanguage("Korean");
				break;
			case 1:
				SetLanguage.ApplyLanguage("English");
				break;
			case 2:
				SetLanguage.ApplyLanguage("Japanese");
				break;
			case 3:
				SetLanguage.ApplyLanguage("Chinese");
				break;
			case 4:
				SetLanguage.ApplyLanguage("Chinese-TW");
				break;
			}
			savemanager.SaveSlotSave(NowSaveSlot);
			if (FontLoader.inst != null)
			{
				FontLoader.inst.fontload();
			}
			else if (UIManager.inst != null)
			{
				UIManager.inst.fontload();
			}
		}
		GDEDataManager.BuildDataKeysBySchemaList();
	}

	public static bool IsUnlock(params string[] obj)
	{
		foreach (string item in obj)
		{
			if (!savemanager._NowData.unlockList.UnlockItems.Contains(item))
			{
				return false;
			}
		}
		return true;
	}

	public static bool IsUnlock(string Key)
	{
		foreach (string unlockItem in savemanager._NowData.unlockList.UnlockItems)
		{
			if (unlockItem == Key)
			{
				return true;
			}
		}
		return false;
	}

	public static bool IsUnlock(GDESkillData skill)
	{
		if (skill.NoDrop)
		{
			return false;
		}
		if (!skill.Lock)
		{
			return true;
		}
		if (IsUnlock(skill.KeyID))
		{
			return true;
		}
		return false;
	}

	public static bool IsUnlock(string Key, List<string> UnlockPool)
	{
		foreach (string item in UnlockPool)
		{
			if (item == Key)
			{
				return true;
			}
		}
		return false;
	}

	public static void CharacterItemUnlock()
	{
		foreach (Character item in PlayData.TSavedata.Party)
		{
			if (NowData.GameOptions.Difficulty == 0 || NowData.GameOptions.Difficulty == 2)
			{
				if (item.KeyData == GDEItemKeys.Character_Azar)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_MessiahbladesPrototype, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Hein)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_Trailofmadness, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Joey)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_GasMask, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Lian)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Revenger, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_MissChain)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_FlameShieldGenerator, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Phoenix)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Featheroflife, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Priest)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_StickofFaith, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Prime)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_GuardsCertificate, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_ShadowPriest)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_DarkCross, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_SilverStein)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Analyticalscope, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Sizz)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_MagicThread, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Trisha)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_ShadowOrb, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Queen)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_blackRabbit, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Control)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_MindsEye, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_TW_Red)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_Bookofsun, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_TW_Blue)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Passive_Bookofmoon, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Mement)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Alicesgift, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Ilya)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Ilya_Sword_0, codeunlock: false);
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_Ilya_Sword_1, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Leryn)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_BarrierInk, codeunlock: false);
				}
				if (item.KeyData == GDEItemKeys.Character_Momori)
				{
					UnlockWindow.ItemUnlock(GDEItemKeys.Item_Equip_PyonHammer, codeunlock: false);
				}
			}
		}
	}

	public static void ClearUnlock()
	{
		if (PlayData.TSavedata.GameClear)
		{
			return;
		}
		PlayData.TSavedata.GameClear = true;
		PlayData.TSavedata.SavedNowItems.Clear();
		if (PlayData.TSavedata.SpRule != null && !PlayData.TSavedata.SpRule.RuleChange.EndisStage4)
		{
			PlayData.TSavedata.SpRule.ChellangeClear();
			savemanager.Save();
			return;
		}
		foreach (Character item in PlayData.TSavedata.Party)
		{
			Statistics_Character charData = NowData.statistics.GetCharData(item.KeyData);
			if (NowData.GameOptions.Difficulty == 0)
			{
				if (NowData.GameOptions.CasualMode)
				{
					charData.HopeNomalClear++;
				}
				else
				{
					charData.NomalClear++;
				}
			}
			if (NowData.GameOptions.Difficulty == 1)
			{
				charData.CasualClear++;
			}
			if (NowData.GameOptions.Difficulty == 2)
			{
				if (NowData.GameOptions.CasualMode)
				{
					charData.HopeExpertClear++;
				}
				else
				{
					charData.ExpertClear++;
					if (SteamManager.Initialized)
					{
						SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[2]);
					}
				}
			}
			if (NowData.GameOptions.Difficulty == 0 || NowData.GameOptions.Difficulty == 2)
			{
				if (item.KeyData == GDEItemKeys.Character_Azar && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[3]);
				}
				if (item.KeyData == GDEItemKeys.Character_Hein && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[9]);
				}
				if (item.KeyData == GDEItemKeys.Character_Joey && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[4]);
				}
				if (item.KeyData == GDEItemKeys.Character_Lian && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[5]);
				}
				if (item.KeyData == GDEItemKeys.Character_MissChain && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[6]);
				}
				if (item.KeyData == GDEItemKeys.Character_Phoenix && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[14]);
				}
				if (item.KeyData == GDEItemKeys.Character_Control && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[15]);
				}
				if (item.KeyData == GDEItemKeys.Character_Queen && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[16]);
				}
				if (item.KeyData == GDEItemKeys.Character_Priest && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[7]);
				}
				if (item.KeyData == GDEItemKeys.Character_Prime && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[10]);
				}
				if (item.KeyData == GDEItemKeys.Character_ShadowPriest && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[13]);
				}
				if (item.KeyData == GDEItemKeys.Character_SilverStein && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[11]);
				}
				if (item.KeyData == GDEItemKeys.Character_Sizz && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[12]);
				}
				if (item.KeyData == GDEItemKeys.Character_Trisha && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[8]);
				}
				if (item.KeyData == GDEItemKeys.Character_TW_Red && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[17]);
				}
				if (item.KeyData == GDEItemKeys.Character_Mement && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[18]);
				}
				if (item.KeyData == GDEItemKeys.Character_Ilya && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[19]);
				}
				if (item.KeyData == GDEItemKeys.Character_Leryn && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[25]);
				}
				if (item.KeyData == GDEItemKeys.Character_Momori && SteamManager.Initialized)
				{
					SteamStatsAndAchievements.UnlockAchievement(SteamStatsAndAchievements.m_Achievements[31]);
				}
			}
		}
		savemanager.Save();
	}

	public static void FriendShipItemAdd(string Key, int Num = 1)
	{
		FriendShipItem friendShipItem = default(FriendShipItem);
		int num = -1;
		for (int i = 0; i < NowData.FriendShipItems.Count; i++)
		{
			if (NowData.FriendShipItems[i].Key == Key)
			{
				friendShipItem = NowData.FriendShipItems[i];
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			friendShipItem.Stack += Num;
			NowData.FriendShipItems[num] = friendShipItem;
		}
		else
		{
			friendShipItem.Key = Key;
			friendShipItem.Stack += Num;
			NowData.FriendShipItems.Add(friendShipItem);
		}
		savemanager.Save();
	}

	public static void FriendShipItemRemove(string Key, int Num = 1)
	{
		FriendShipItem value = default(FriendShipItem);
		int num = -1;
		for (int i = 0; i < NowData.FriendShipItems.Count; i++)
		{
			if (NowData.FriendShipItems[i].Key == Key)
			{
				value = NowData.FriendShipItems[i];
				num = i;
				break;
			}
		}
		if (num != -1)
		{
			value.Stack -= Num;
			if (value.Stack <= 0)
			{
				value.Stack = 0;
			}
			NowData.FriendShipItems[num] = value;
		}
		savemanager.Save();
	}
}
