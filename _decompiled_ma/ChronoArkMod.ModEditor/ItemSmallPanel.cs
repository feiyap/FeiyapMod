using System;
using System.Collections.Generic;
using System.IO;
using ChronoArkMod.ModData;
using GameDataEditor;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class ItemSmallPanel : ModEditorPanel_SchemaSmall
{
	public string Item_Schema;

	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadInputfield;

	public TextMeshProUGUI LoadBtnLabel;

	public TMP_InputField NameInputField;

	public TMP_InputField DescInputField;

	public Image IconImage;

	public string SavedIconImage;

	public override string PanelTitle => Schema_Text[Schema];

	public static Dictionary<string, string> Schema_Text => new Dictionary<string, string>
	{
		[GDESchemaKeys.Item_Consume] = ScriptLocalization.System_ItemCategory.Consume,
		[GDESchemaKeys.Item_Equip] = ScriptLocalization.System_ItemCategory.Equip,
		[GDESchemaKeys.Item_Misc] = "Misc Item",
		[GDESchemaKeys.Item_Passive] = ScriptLocalization.System_ItemCategory.Passive,
		[GDESchemaKeys.Item_Potions] = ScriptLocalization.System_ItemCategory.Potion
	};

	public override string Schema => "Item_" + Item_Schema;

	public ItemSubPanel SubPanel => GetComponent<ItemSubPanel>();

	public override IEnumerable<string> KeyInfo(string Key)
	{
		yield return Get("name", includeGame: false, Key)?.Value<string>();
		yield return Get("Description", includeGame: false, Key)?.Value<string>();
	}

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		try
		{
			if (base.NowKeyID.IsNullOrEmpty())
			{
				KeyID.text = "";
				Detail.SetActive(value: false);
			}
			else
			{
				KeyID.text = base.NowKeyID;
				Detail.SetActive(value: true);
				NameInputField.text = (Get("name", includeGame: true) as JValue)?.Value<string>();
				DescInputField.text = (Get("Description", includeGame: true) as JValue)?.Value<string>();
				if (IconImage.sprite == null)
				{
					string text = (Get("image", includeGame: true) as JValue)?.Value<string>();
					if (!text.IsNullOrEmpty())
					{
						Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text, AddressableLoadManager.ManageType.None);
						if (sprite != null)
						{
							IconImage.sprite = sprite;
						}
						else
						{
							IconImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text)));
						}
					}
				}
				SubPanel?.UpdateItemInfo();
			}
			LoadInputfield.text = "";
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
		LoadBtnLabel.text = "Load " + PanelTitle;
		KeyID.rectTransform.sizeDelta = new Vector2(500f, 50f);
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		KeyID.text = "";
		Detail.SetActive(value: false);
		LoadInputfield.text = "";
		IconImage.sprite = null;
		SavedIconImage = "";
	}

	public void LoadButtonClick()
	{
		Load(LoadInputfield.text);
	}

	public void Load_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load " + Schema_Text[Schema], Schema, delegate(string s)
		{
			LoadInputfield.text = s;
		}, "name");
	}

	public void NameChange(string NewName)
	{
		ChangeField("name", NewName);
	}

	public void NameDelete()
	{
		DeleteField("name");
	}

	public void DescriptionChange(string NewDesc)
	{
		ChangeField("Description", NewDesc);
	}

	public void DescriptionDelete()
	{
		DeleteField("Description");
	}

	public void IconImageSave()
	{
		if (!SavedIconImage.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "_image.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", "Item");
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedIconImage, dest, overwrite: true);
		}
	}

	public void IconImageChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine("Item", ModEditorUtil.ValidFileName(base.NowKeyID) + "_image.png");
			AddSaveTask("image", text2, text);
			IconImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedIconImage = text;
			ChangeField("image", text2);
		}
	}

	public void IconImageDelete()
	{
		DeleteField("image", delegate
		{
			SavedIconImage = "";
			IconImage.sprite = null;
		});
	}

	public void ChooseGameIcon()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init(Schema_Text[Schema] + " Image", Schema, delegate(string s)
		{
			string text = ((!ModEditorInfo.GameData.ContainsKey(s)) ? "" : ModEditorInfo.GameData.gdataGet(s, "image")?.Value<string>());
			if (text != Get("image", includeGame: true)?.Value<string>())
			{
				RemoveSaveTask("image");
				IconImage.sprite = null;
				SavedIconImage = "";
				ChangeField("image", text);
			}
		}, "name", empty_option: false, null_option: false, onlygame: true);
	}
}
