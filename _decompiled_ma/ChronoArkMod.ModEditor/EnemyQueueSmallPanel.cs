using System;
using System.Collections.Generic;
using System.Linq;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;

namespace ChronoArkMod.ModEditor;

public class EnemyQueueSmallPanel : ModEditorPanel_SchemaSmall
{
	public ListEditorV2 Enemys_ListEditor;

	public TMP_InputField Enemys_InputField;

	public override string PanelTitle => "EnemyQueue";

	public override string Schema => GDESchemaKeys.EnemyQueue;

	public override bool IsDirty => true;

	public override IEnumerable<string> KeyInfo(string Key)
	{
		return new string[0];
	}

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		try
		{
			if (base.NowKeyID.IsNullOrEmpty())
			{
				QuickLoad(GDEItemKeys.EnemyQueue_TestQueue);
				return;
			}
			List<string> list = new List<string>();
			foreach (JToken item in (Get("Enemys", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
			{
				if (item is JValue)
				{
					string text = (item as JValue).Value<string>();
					if (!text.IsNullOrEmpty())
					{
						list.Add(text);
					}
				}
			}
			Enemys_ListEditor.SetDatas(list);
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public void ChangeEnemys()
	{
		List<string> list = Enemys_ListEditor.Get<string>();
		ChangeField("Enemys", list);
	}

	public void AddEnemys()
	{
		string text = Enemys_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			Enemys_ListEditor.AddData(text);
			ChangeEnemys();
		}
	}

	public void Choose_Enemys()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(ScriptLocalization.UI_Collections.Monster, GDESchemaKeys.Enemy, delegate(string s)
		{
			Enemys_InputField.text = s;
		}, "name");
	}
}
