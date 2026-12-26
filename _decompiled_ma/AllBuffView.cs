using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class AllBuffView : MonoBehaviour
{
	public Transform Align;

	private GameObject Buffob;

	private void Start()
	{
		List<string> dataKeys = new List<string>();
		GDEDataManager.GetAllDataKeysBySchema(GDESchemaKeys.Buff, out dataKeys);
		List<Buff> list = new List<Buff>();
		BattleAlly battleAlly = PlayData.TempBattleChar(new GDECharacterData("Azar"));
		foreach (string item in dataKeys)
		{
			list.Add(Buff.DataToBuff(new GDEBuffData(item), battleAlly, battleAlly, -1, view: true));
		}
		foreach (Buff item2 in list)
		{
			item2.Set(Align);
		}
	}

	private void Update()
	{
	}
}
