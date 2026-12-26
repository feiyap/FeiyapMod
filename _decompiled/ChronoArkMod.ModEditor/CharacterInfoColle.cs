using System.Collections.Generic;
using System.IO;
using ChronoArkMod.ModData;
using I2.Loc;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class CharacterInfoColle : ModEditorSubPanel_Schema
{
	public Image CollectionSprite_CoverImage;

	public string SavedCollectionSprite_Cover;

	public Image CollectionSprite_SkillFaceImage;

	public string SavedCollectionSprite_SkillFace;

	public GameObject CharacterColleStatChangePrefab;

	private List<CharacterColleStatChange> changes = new List<CharacterColleStatChange>();

	private static List<string> StatFields = new List<string> { "StatView_Atk", "StatView_Def", "StatView_Heal", "StatView_Sup", "StatView_Debuff", "StatView_CC", "StatView_Dot", "StatView_Difficult" };

	public TextMeshProUGUI DifficultyText;

	public override string SubPanelTitle => ScriptLocalization.UI_Pause.Collection;

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		if (CollectionSprite_CoverImage.sprite == null)
		{
			string text = (base.Main_Schema.Get("CollectionSprite_Cover", includeGame: true) as JValue)?.Value<string>();
			if (!text.IsNullOrEmpty())
			{
				Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text, AddressableLoadManager.ManageType.None);
				if (sprite != null)
				{
					CollectionSprite_CoverImage.sprite = sprite;
				}
				else
				{
					CollectionSprite_CoverImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text)));
				}
			}
		}
		if (CollectionSprite_SkillFaceImage.sprite == null)
		{
			string text2 = (base.Main_Schema.Get("CollectionSprite_SkillFace", includeGame: true) as JValue)?.Value<string>();
			if (!text2.IsNullOrEmpty())
			{
				Sprite sprite2 = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text2, AddressableLoadManager.ManageType.None);
				if (sprite2 != null)
				{
					CollectionSprite_SkillFaceImage.sprite = sprite2;
				}
				else
				{
					CollectionSprite_SkillFaceImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text2)));
				}
			}
		}
		if (changes.Count == 0)
		{
			CharacterStatGraph[] componentsInChildren = GetComponentsInChildren<CharacterStatGraph>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				GameObject obj = Object.Instantiate(CharacterColleStatChangePrefab, componentsInChildren[i].transform);
				obj.transform.localPosition = Vector3.zero;
				CharacterColleStatChange component = obj.GetComponent<CharacterColleStatChange>();
				if (component != null)
				{
					component.Graph = componentsInChildren[i];
					component.Main = this;
					component.Field = StatFields[i];
					changes.Add(component);
				}
			}
		}
		foreach (CharacterColleStatChange change in changes)
		{
			change.UpdateInfo();
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		CollectionSprite_CoverImage.sprite = null;
		SavedCollectionSprite_Cover = "";
		CollectionSprite_SkillFaceImage.sprite = null;
		SavedCollectionSprite_SkillFace = "";
	}

	public void CollectionSprite_CoverSave()
	{
		if (!SavedCollectionSprite_Cover.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "CollectionSprite_Cover.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedCollectionSprite_Cover, dest, overwrite: true);
		}
	}

	public void CollectionSprite_CoverChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "CollectionSprite_Cover.png");
			AddSaveTask("CollectionSprite_Cover", text2, text);
			CollectionSprite_CoverImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedCollectionSprite_Cover = text;
			ChangeField("CollectionSprite_Cover", text2);
		}
	}

	public void CollectionSprite_CoverDelete()
	{
		DeleteField("CollectionSprite_Cover", delegate
		{
			SavedCollectionSprite_Cover = "";
			CollectionSprite_CoverImage.sprite = null;
		});
	}

	public void CollectionSprite_SkillFaceSave()
	{
		if (!SavedCollectionSprite_SkillFace.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "CollectionSprite_SkillFace.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedCollectionSprite_SkillFace, dest, overwrite: true);
		}
	}

	public void CollectionSprite_SkillFaceChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "CollectionSprite_SkillFace.png");
			AddSaveTask("CollectionSprite_SkillFace", text2, text);
			CollectionSprite_SkillFaceImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedCollectionSprite_SkillFace = text;
			ChangeField("CollectionSprite_SkillFace", text2);
		}
	}

	public void CollectionSprite_SkillFaceDelete()
	{
		DeleteField("CollectionSprite_SkillFace", delegate
		{
			SavedCollectionSprite_SkillFace = "";
			CollectionSprite_SkillFaceImage.sprite = null;
		});
	}
}
