using System.IO;
using UnityEngine;

public class UI_DebugLoadWindow : UI
{
	public GameObject DebugLoadBoxs;

	public Transform LoadBoxPos;

	private new void Start()
	{
		string[] files = Directory.GetFiles(Application.persistentDataPath + "/Debug", "*.sav");
		for (int i = 0; i < files.Length; i++)
		{
			files[i] = files[i].Replace("\\", "/");
			Object.Instantiate(DebugLoadBoxs, LoadBoxPos).GetComponent<DebugLoadBox>().Init(files[i]);
		}
	}

	private void Update()
	{
	}
}
