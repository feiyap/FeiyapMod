using System.IO;
using ChronoArkMod.ModData;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class RandomEventImage : ModEditorSubPanel_Schema
{
	public Image MainImageImage;

	public string SavedMainImage;

	public ImageDrag MainImagePivot;

	public Image MainImage_2StageImage;

	public string SavedMainImage_2Stage;

	public ImageDrag MainImage_2StagePivot;

	public Image MainImage_3StageImage;

	public string SavedMainImage_3Stage;

	public ImageDrag MainImage_3StagePivot;

	public override string SubPanelTitle => "Image";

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
		MainImagePivot.onValueChange = PositionChange;
		MainImage_2StagePivot.onValueChange = PositionChange2;
		MainImage_3StagePivot.onValueChange = PositionChange3;
		if (MainImageImage == null)
		{
			return;
		}
		if (MainImageImage.sprite == null)
		{
			string text = (base.Main_Schema.Get("MainImage", includeGame: true) as JValue)?.Value<string>();
			if (!text.IsNullOrEmpty())
			{
				Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text, AddressableLoadManager.ManageType.None);
				if (sprite != null)
				{
					SetImage(sprite, "MainImage", MainImageImage, MainImagePivot);
				}
				else
				{
					SetImageFromFile(text, "MainImage", MainImageImage, MainImagePivot);
				}
			}
		}
		if (MainImage_2StageImage == null)
		{
			return;
		}
		if (MainImage_2StageImage.sprite == null)
		{
			string text2 = (base.Main_Schema.Get("MainImage_2Stage", includeGame: true) as JValue)?.Value<string>();
			if (!text2.IsNullOrEmpty())
			{
				Sprite sprite2 = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text2, AddressableLoadManager.ManageType.None);
				if (sprite2 != null)
				{
					SetImage(sprite2, "MainImage_2Stage", MainImage_2StageImage, MainImage_2StagePivot);
				}
				else
				{
					SetImageFromFile(text2, "MainImage_2Stage", MainImage_2StageImage, MainImage_2StagePivot);
				}
			}
		}
		if (MainImage_3StageImage == null || !(MainImage_3StageImage.sprite == null))
		{
			return;
		}
		string text3 = (base.Main_Schema.Get("MainImage_3Stage", includeGame: true) as JValue)?.Value<string>();
		if (!text3.IsNullOrEmpty())
		{
			Sprite sprite3 = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text3, AddressableLoadManager.ManageType.None);
			if (sprite3 != null)
			{
				SetImage(sprite3, "MainImage_3Stage", MainImage_3StageImage, MainImage_3StagePivot);
			}
			else
			{
				SetImageFromFile(text3, "MainImage_3Stage", MainImage_3StageImage, MainImage_3StagePivot);
			}
		}
	}

	public static void SetPivot(RectTransform pRect, Vector2 pivot, Image CampSD)
	{
		pRect.pivot = -(pivot - new Vector2(0.5f, 0.5f)) * CampSD.rectTransform.sizeDelta / pRect.sizeDelta + new Vector2(0.5f, 0.5f);
	}

	public static Vector2 GetPivot(RectTransform pRect, Image CampSD)
	{
		return -(pRect.pivot - new Vector2(0.5f, 0.5f)) / CampSD.rectTransform.sizeDelta * pRect.sizeDelta + new Vector2(0.5f, 0.5f);
	}

	public ModEditorChangeDel GetDel(string Field)
	{
		ModEditorChangeDel del = base.info.GetDel(base.NowKeyID, Field, Create: true);
		del.MyChangeType = "RandomEventImage";
		return del;
	}

	public void PositionChange(Vector2 offsetMax, Vector2 offsetMin, Vector2 pivot)
	{
		ModEditorChangeDel del = GetDel("MainImage");
		if (del != null)
		{
			del.myValues["pivot01"] = GetPivot(MainImagePivot.m_rt, MainImageImage).ToDictValue();
		}
		UpdateInfo();
	}

	public void PositionChange2(Vector2 offsetMax, Vector2 offsetMin, Vector2 pivot)
	{
		ModEditorChangeDel del = GetDel("MainImage_2Stage");
		if (del != null)
		{
			del.myValues["pivot01"] = GetPivot(MainImage_2StagePivot.m_rt, MainImage_2StageImage).ToDictValue();
		}
		UpdateInfo();
	}

	public void PositionChange3(Vector2 offsetMax, Vector2 offsetMin, Vector2 pivot)
	{
		ModEditorChangeDel del = GetDel("MainImage_3Stage");
		if (del != null)
		{
			del.myValues["pivot01"] = GetPivot(MainImage_3StagePivot.m_rt, MainImage_3StageImage).ToDictValue();
		}
		UpdateInfo();
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		MainImageImage.sprite = null;
		SavedMainImage = "";
		MainImage_2StageImage.sprite = null;
		SavedMainImage_2Stage = "";
		MainImage_3StageImage.sprite = null;
		SavedMainImage_3Stage = "";
	}

	public void MainImageSave()
	{
		if (!SavedMainImage.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "MainImage.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedMainImage, dest, overwrite: true);
		}
	}

	public void MainImageChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "MainImage.png");
			AddSaveTask("MainImage", text2, text);
			SetImageFromFile(text, "MainImage", MainImageImage, MainImagePivot);
			MainImageImage.SetNativeSize();
			SavedMainImage = text;
			ChangeField("MainImage", text2);
		}
	}

	public void MainImageDelete()
	{
		DeleteField("MainImage", delegate
		{
			ResetPivot("MainImage", MainImagePivot);
			SavedMainImage = "";
			MainImageImage.sprite = null;
		});
	}

	public void MainImage_2StageSave()
	{
		if (!SavedMainImage_2Stage.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "MainImage_2Stage.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedMainImage_2Stage, dest, overwrite: true);
		}
	}

	public void MainImage_2StageChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "MainImage_2Stage.png");
			AddSaveTask("MainImage_2Stage", text2, text);
			SetImageFromFile(text, "MainImage_2Stage", MainImage_2StageImage, MainImage_2StagePivot);
			MainImage_2StageImage.SetNativeSize();
			SavedMainImage_2Stage = text;
			ChangeField("MainImage_2Stage", text2);
		}
	}

	public void MainImage_2StageDelete()
	{
		DeleteField("MainImage_2Stage", delegate
		{
			ResetPivot("MainImage_2Stage", MainImage_2StagePivot);
			SavedMainImage_2Stage = "";
			MainImage_2StageImage.sprite = null;
		});
	}

	public void MainImage_3StageSave()
	{
		if (!SavedMainImage_3Stage.IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + "MainImage_3Stage.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedMainImage_3Stage, dest, overwrite: true);
		}
	}

	public void MainImage_3StageChange()
	{
		string text = ModEditorUtil.LoadImage("");
		if (!text.IsNullOrEmpty())
		{
			string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + "MainImage_3Stage.png");
			AddSaveTask("MainImage_3Stage", text2, text);
			SetImageFromFile(text, "MainImage_3Stage", MainImage_3StageImage, MainImage_3StagePivot);
			MainImage_3StageImage.SetNativeSize();
			SavedMainImage_3Stage = text;
			ChangeField("MainImage_3Stage", text2);
		}
	}

	public void MainImage_3StageDelete()
	{
		DeleteField("MainImage_3Stage", delegate
		{
			ResetPivot("MainImage_3Stage", MainImage_3StagePivot);
			SavedMainImage_3Stage = "";
			MainImage_3StageImage.sprite = null;
		});
	}

	public void SetImage(Sprite sp, string Field, Image image, ImageDrag rect)
	{
		ModEditorChangeDel del = GetDel(Field);
		Vector2 vector = new Vector2(0.5f, 0.5f);
		if (del != null)
		{
			vector = del.GetCampPivot(0);
		}
		Texture2D texture = sp.texture;
		if (texture != null)
		{
			if (vector == new Vector2(0.5f, 0.5f))
			{
				vector = sp.pivot / sp.rect.size;
			}
			image.sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), vector, 100f, 0u, SpriteMeshType.FullRect);
			image.SetNativeSize();
		}
		image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		SetPivot(rect.m_rt, vector, image);
	}

	public void SetImageFromFile(string path, string Field, Image image, ImageDrag rect)
	{
		ModEditorChangeDel del = GetDel(Field);
		Vector2 pivot = new Vector2(0.5f, 0.5f);
		if (del != null)
		{
			pivot = del.GetCampPivot(0);
		}
		Texture2D texture2D = AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", path));
		if (texture2D != null)
		{
			image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), pivot, 100f, 0u, SpriteMeshType.FullRect);
			image.SetNativeSize();
		}
		image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		SetPivot(rect.m_rt, pivot, image);
	}

	public void ResetPivot(string Field, ImageDrag rect)
	{
		ModEditorChangeDel del = GetDel(Field);
		if (del != null)
		{
			del.myValues["pivot01"] = new Vector2(0.5f, 0.5f).ToDictValue();
		}
		rect.m_rt.pivot = new Vector2(0.5f, 0.5f);
		UpdateInfo();
	}
}
