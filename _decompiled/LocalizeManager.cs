using System.IO;
using System.Text;
using I2.Loc;
using UnityEngine;

public class LocalizeManager : MonoBehaviour
{
	public static LocalizeManager Ins;

	public static LanguageSourceData MainFile;

	public static LanguageSourceData DBFile;

	public static LanguageSourceData DialogueFile;

	public static LanguageSourceData RecordFile;

	public void Awake()
	{
		if (Ins == null)
		{
			Ins = this;
			MainFile = Resources.Load<LanguageSourceAsset>("LangSystemDB").SourceData;
			DBFile = Resources.Load<LanguageSourceAsset>("LangDataDB").SourceData;
			DialogueFile = Resources.Load<LanguageSourceAsset>("LangDialogueDB").SourceData;
			RecordFile = Resources.Load<LanguageSourceAsset>("LangRecordsDB").SourceData;
			string cSVstring = LocalizationReader.ReadCSVfile(Application.dataPath + "/StreamingAssets/LangSystemDB.csv", Encoding.UTF8);
			MainFile.Import_CSV(string.Empty, cSVstring, eSpreadsheetUpdateMode.Merge);
			string cSVstring2 = LocalizationReader.ReadCSVfile(Application.dataPath + "/StreamingAssets/LangDataDB.csv", Encoding.UTF8);
			DBFile.Import_CSV(string.Empty, cSVstring2, eSpreadsheetUpdateMode.Merge);
			string cSVstring3 = LocalizationReader.ReadCSVfile(Application.dataPath + "/StreamingAssets/LangDialogueDB.csv", Encoding.UTF8);
			DialogueFile.Import_CSV(string.Empty, cSVstring3, eSpreadsheetUpdateMode.Merge);
			string cSVstring4 = LocalizationReader.ReadCSVfile(Application.dataPath + "/StreamingAssets/LangRecordsDB.csv", Encoding.UTF8);
			RecordFile.Import_CSV(string.Empty, cSVstring4, eSpreadsheetUpdateMode.Merge);
			DirectoryInfo directoryInfo = new DirectoryInfo(Application.dataPath + "/StreamingAssets/Mod/LangDataModCSV");
			if (directoryInfo.Exists)
			{
				FileInfo[] files = directoryInfo.GetFiles("*.csv");
				for (int i = 0; i < files.Length; i++)
				{
					string cSVstring5 = LocalizationReader.ReadCSVfile(files[i].FullName, Encoding.UTF8);
					DBFile.Import_CSV(string.Empty, cSVstring5, eSpreadsheetUpdateMode.Merge);
				}
			}
			DirectoryInfo directoryInfo2 = new DirectoryInfo(Application.dataPath + "/StreamingAssets/Mod/LangSystemModCSV");
			if (directoryInfo2.Exists)
			{
				FileInfo[] files = directoryInfo2.GetFiles("*.csv");
				for (int i = 0; i < files.Length; i++)
				{
					string cSVstring6 = LocalizationReader.ReadCSVfile(files[i].FullName, Encoding.UTF8);
					MainFile.Import_CSV(string.Empty, cSVstring6, eSpreadsheetUpdateMode.Merge);
				}
			}
		}
		else
		{
			Object.Destroy(this);
		}
	}

	private void Update()
	{
	}

	public static string DialogueKey(string treename, string title)
	{
		return "Dialogue/" + treename + "/" + title;
	}

	public static string RecordKey(string recordName, string title)
	{
		return "Record/" + recordName + "/" + title;
	}

	public static void LocalizeRecordUpdate(string Key, ref string LocalizeText)
	{
		string translation = RecordFile.GetTranslation(Key);
		if (!string.IsNullOrEmpty(translation))
		{
			LocalizeText = translation;
		}
	}
}
