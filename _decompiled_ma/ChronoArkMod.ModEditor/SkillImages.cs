using System;
using System.IO;
using ChronoArkMod.ModData;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class SkillImages : ModEditorSubPanel_Schema
{
	public Image FullImage;

	public string SavedFullImage;

	public Image HandImage;

	public string SavedHandImage;

	public Image BasicImage;

	public string SavedBasicImage;

	public override string SubPanelTitle => "Images";

	public override void UpdateInfo()
	{
		base.UpdateInfo();
		if (!interactable)
		{
			return;
		}
		if (FullImage.sprite == null)
		{
			string text = (base.Main_Schema.Get("Image_0", includeGame: true) as JValue)?.Value<string>();
			if (!text.IsNullOrEmpty())
			{
				Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text, AddressableLoadManager.ManageType.None);
				if (sprite != null)
				{
					FullImage.sprite = sprite;
				}
				else
				{
					FullImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text)));
				}
			}
		}
		if (HandImage.sprite == null)
		{
			string text2 = (base.Main_Schema.Get("Image_1", includeGame: true) as JValue)?.Value<string>();
			if (!text2.IsNullOrEmpty())
			{
				Sprite sprite2 = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text2, AddressableLoadManager.ManageType.None);
				if (sprite2 != null)
				{
					HandImage.sprite = sprite2;
				}
				else
				{
					Texture2D texture2D = AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text2));
					if (texture2D != null)
					{
						try
						{
							texture2D = AssetGeneratingTools.SkillImageResizeTexture2D(texture2D);
						}
						catch (Exception exception)
						{
							Debug.LogException(exception);
						}
					}
					HandImage.sprite = Misc.CreatSprite(texture2D);
				}
			}
		}
		if (!(BasicImage.sprite == null))
		{
			return;
		}
		string text3 = (base.Main_Schema.Get("Image_2", includeGame: true) as JValue)?.Value<string>();
		if (text3.IsNullOrEmpty())
		{
			return;
		}
		Sprite sprite3 = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text3, AddressableLoadManager.ManageType.None);
		if (sprite3 != null)
		{
			BasicImage.sprite = sprite3;
			return;
		}
		Texture2D texture2D2 = AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text3));
		if (texture2D2 != null)
		{
			try
			{
				texture2D2 = AssetGeneratingTools.SkillImageResizeTexture2D(texture2D2);
			}
			catch (Exception exception2)
			{
				Debug.LogException(exception2);
			}
		}
		BasicImage.sprite = Misc.CreatSprite(texture2D2);
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		FullImage.sprite = null;
		SavedFullImage = "";
		HandImage.sprite = null;
		SavedHandImage = "";
		BasicImage.sprite = null;
		SavedBasicImage = "";
	}

	public void FullImageSave()
	{
		if (!SavedFullImage.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "_Image_0.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedFullImage, dest, overwrite: true);
		}
	}

	public void FullImageChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "_Image_0.png");
			AddSaveTask("Image_0", text2, text);
			FullImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedFullImage = text;
			ChangeField("Image_0", text2);
		}
	}

	public void FullImageDelete()
	{
		DeleteField("Image_0", delegate
		{
			SavedFullImage = "";
			FullImage.sprite = null;
		});
	}

	public void HandImageSave()
	{
		if (!SavedHandImage.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "_Image_1.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedHandImage, dest, overwrite: true);
		}
	}

	public void HandImageChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "_Image_1.png");
			AddSaveTask("Image_1", text2, text);
			HandImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedHandImage = text;
			ChangeField("Image_1", text2);
		}
	}

	public void HandImageDelete()
	{
		DeleteField("Image_1", delegate
		{
			SavedHandImage = "";
			HandImage.sprite = null;
		});
	}

	public void BasicImageSave()
	{
		if (!SavedBasicImage.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "_Image_2.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedBasicImage, dest, overwrite: true);
		}
	}

	public void BasicImageChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "_Image_2.png");
			AddSaveTask("Image_2", text2, text);
			BasicImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(text));
			SavedBasicImage = text;
			ChangeField("Image_2", text2);
		}
	}

	public void BasicImageDelete()
	{
		DeleteField("Image_2", delegate
		{
			SavedBasicImage = "";
			BasicImage.sprite = null;
		});
	}
}
