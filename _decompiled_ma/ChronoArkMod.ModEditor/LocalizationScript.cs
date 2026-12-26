using System.Collections.Generic;
using System.IO;
using System.Linq;
using I2.Loc;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class LocalizationScript : ModEditorSubPanel
{
	public ListEditorV2 TermEditor;

	public TMP_InputField TermNew;

	public override string SubPanelTitle => "Script Localize";

	public override bool interactable => base.info != null;

	public LanguageSourceData MainFile => base.info.LocalizationMainFile;

	public override void UpdateInfo()
	{
		if (interactable)
		{
			List<LocalizationElement> datas = MainFile?.mTerms.Select((TermData t) => new LocalizationElement
			{
				Key = t.Term,
				Korean = (t.GetTranslation(0) ?? ""),
				English = (t.GetTranslation(1) ?? ""),
				Japanese = (t.GetTranslation(2) ?? ""),
				Chinese = (t.GetTranslation(3) ?? ""),
				Chinese_TW = (t.GetTranslation(4) ?? "")
			}).ToList() ?? new List<LocalizationElement>();
			TermEditor.SetDatas(datas);
		}
	}

	public override void ClearInfo()
	{
		TermEditor.Reset();
		base.ClearInfo();
	}

	public void SetTranslation(string TermKey, string Translation, string Language = "")
	{
		MainFile.AddTerm(TermKey).SetTranslation(MainFile.GetLanguageIndex(Language), Translation);
	}

	public void TermChange()
	{
		List<LocalizationElement> list = TermEditor.Get<LocalizationElement>();
		MainFile.ClearAllData();
		string cSVstring = "Key,Type,Desc,Korean,English,Japanese,Chinese,Chinese-TW [zh-tw]\n";
		MainFile.Import_CSV(string.Empty, cSVstring);
		foreach (LocalizationElement item in list)
		{
			SetTranslation(item.Key, item.Korean, MainFile.mLanguages[0].Name);
			SetTranslation(item.Key, item.English, MainFile.mLanguages[1].Name);
			SetTranslation(item.Key, item.Japanese, MainFile.mLanguages[2].Name);
			SetTranslation(item.Key, item.Chinese, MainFile.mLanguages[3].Name);
			SetTranslation(item.Key, item.Chinese_TW, MainFile.mLanguages[4].Name);
		}
		UpdateInfo();
	}

	public void TermAdd()
	{
		string text = TermNew.text;
		if (!text.IsNullOrEmpty())
		{
			if (MainFile.ContainsTerm(text))
			{
				base.confirmUI.Init("[" + text + "] Exsits", "", null);
			}
			else if (ModEditorUtil.IsValidClassName(text))
			{
				TermEditor.AddData(new LocalizationElement
				{
					Key = text
				});
				TermChange();
			}
			else
			{
				base.confirmUI.Init("[" + text + "] is Invalid", "", null);
			}
		}
	}

	public void OpenCSV()
	{
		string text = Path.Combine(base.info.DirectoryPath, "Localization", "LangSystemDB.csv");
		if (File.Exists(text))
		{
			Application.OpenURL("file:///" + text);
		}
		else
		{
			base.confirmUI.Init("Can't Find LangSystemDB.csv", "", null);
		}
	}

	public void OpenLocalizationfolder()
	{
		string text = Path.Combine(base.info.DirectoryPath, "Localization");
		Application.OpenURL("file:///" + text);
	}

	public static IEnumerable<string> KeyInfo(TermData term)
	{
		yield return "Korean:";
		yield return term.GetTranslation(0);
		yield return "English:";
		yield return term.GetTranslation(1);
		yield return "Japanese:";
		yield return term.GetTranslation(2);
		yield return "Chinese:";
		yield return term.GetTranslation(3);
		yield return "Chinese-TW:";
		yield return term.GetTranslation(4);
	}
}
