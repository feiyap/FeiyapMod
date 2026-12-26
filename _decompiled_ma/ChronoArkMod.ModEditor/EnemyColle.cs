using System.Collections.Generic;
using System.IO;
using ChronoArkMod.ModData;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class EnemyColle : ModEditorSubPanel_Schema
{
	public Image CollactionSprite_CoverImage;

	public string SavedCollactionSprite_Cover;

	public TMP_Dropdown CollectionCategory;

	public TMP_InputField SubNameInputField;

	public TMP_InputField EnemyStoryInputField;

	public override string SubPanelTitle => ScriptLocalization.UI_Pause.Collection;

	public override bool interactable
	{
		get
		{
			if (!base.NowKeyID.IsNullOrEmpty())
			{
				return base.info != null;
			}
			return false;
		}
	}

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		CollectionCategory.options.Clear();
		List<string> options = new List<string>
		{
			"None",
			ScriptLocalization.UI_Collections_MonsterInfo.Stage1,
			ScriptLocalization.UI_Collections_MonsterInfo.Stage2,
			ScriptLocalization.UI_Collections_MonsterInfo.Stage3,
			ScriptLocalization.UI_Collections_MonsterInfo.Stage4,
			ScriptLocalization.UI_Collections_MonsterInfo.StageCrimson
		};
		CollectionCategory.AddOptions(options);
		CollectionCategory.SetValueWithoutNotify((base.Main_Schema.Get("CollactionEnemy", includeGame: true) as JValue)?.Value<int>() ?? 0);
		if (CollactionSprite_CoverImage.sprite == null)
		{
			string text = (base.Main_Schema.Get("CollactionSprite_Cover", includeGame: true) as JValue)?.Value<string>();
			if (!text.IsNullOrEmpty())
			{
				Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text, AddressableLoadManager.ManageType.None);
				if (sprite != null)
				{
					CollactionSprite_CoverImage.sprite = sprite;
				}
				else
				{
					CollactionSprite_CoverImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text)));
				}
			}
		}
		SubNameInputField.text = (base.Main_Schema.Get("SubName", includeGame: true) as JValue)?.Value<string>();
		EnemyStoryInputField.text = (base.Main_Schema.Get("EnemyStory", includeGame: true) as JValue)?.Value<string>();
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		CollactionSprite_CoverImage.sprite = null;
		SavedCollactionSprite_Cover = "";
	}

	public void CollactionSprite_CoverSave()
	{
		if (!SavedCollactionSprite_Cover.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "CollactionSprite_Cover.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedCollactionSprite_Cover, dest, overwrite: true);
		}
	}

	public void CollactionSprite_CoverChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "CollactionSprite_Cover.png");
			AddSaveTask("CollactionSprite_Cover", text2, text);
			CollactionSprite_CoverImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedCollactionSprite_Cover = text;
			ChangeField("CollactionSprite_Cover", text2);
		}
	}

	public void CollactionSprite_CoverDelete()
	{
		DeleteField("CollactionSprite_Cover", delegate
		{
			SavedCollactionSprite_Cover = "";
			CollactionSprite_CoverImage.sprite = null;
		});
	}

	public void CollectionCategoryChange(int index)
	{
		ChangeField("CollactionEnemy", index);
	}

	public void CollectionCategoryDelete()
	{
		DeleteField("CollactionEnemy");
	}

	public void SubNameChange(string NewSubName)
	{
		ChangeField("SubName", NewSubName);
	}

	public void SubNameDelete()
	{
		DeleteField("SubName");
	}

	public void EnemyStoryChange(string NewEnemyStory)
	{
		ChangeField("EnemyStory", NewEnemyStory);
	}

	public void EnemyStoryDelete()
	{
		DeleteField("EnemyStory");
	}
}
