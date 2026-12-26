using System.Collections.Generic;
using System.IO;
using TMPro;
using UnityEngine;

public class DebugLoadBox : MonoBehaviour
{
	public List<TextMeshProUGUI> Partys = new List<TextMeshProUGUI>();

	public TextMeshProUGUI Mapname = new TextMeshProUGUI();

	public string Filename;

	public TempSaveData Tempsaved;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(string fileName)
	{
		Filename = fileName;
		Tempsaved = SaveManager.savemanager.XMLDeserialize_TempData(fileName, NonCrypto: true);
		if (Tempsaved != null)
		{
			for (int i = 0; i < Tempsaved.Party.Count; i++)
			{
				Partys[i].text = Tempsaved.Party[i].Name;
			}
			Mapname.text = Tempsaved.StageNum.ToString();
		}
	}

	public void Load()
	{
		Tempsaved.Load();
		PlayData.TSavedata.IsLoaded = true;
		FieldSystem.LoadOneSaveMap();
		PlayData.TSavedata.IsLoaded = false;
		StartCoroutine(UIManager.inst.FadeBlack_In());
		SaveManager.savemanager.TempSave = new TempSaveData();
	}

	public void Delete()
	{
		File.Delete(Filename);
		Object.Destroy(base.gameObject);
	}
}
