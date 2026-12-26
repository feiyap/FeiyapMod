using System;
using System.Collections.Generic;
using System.IO;
using ChronoArkMod.ModData;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class SkillSkinSmallPanel_Main : ModEditorPanel_SchemaSmall
{
	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadKeyIDInputField;

	public TMP_InputField MySkillInputfield;

	public Image FullImage;

	public string SavedFullImage;

	public Image HandImage;

	public string SavedHandImage;

	public Image BasicImage;

	public string SavedBasicImage;

	public TMP_InputField ParticleInputfield;

	public override string PanelTitle => "Skill Skin";

	public override string Schema => GDESchemaKeys.VFXSkill;

	public override bool interactable => base.info != null;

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
				KeyID.text = "";
				Detail.SetActive(value: false);
				return;
			}
			KeyID.text = base.NowKeyID;
			Detail.SetActive(value: true);
			MySkillInputfield.text = (Get("MySkill", includeGame: true) as JValue)?.Value<string>();
			ParticleInputfield.text = (Get("Particle", includeGame: true) as JValue)?.Value<string>();
			JArray jArray = Get("SkillImage", includeGame: true) as JArray;
			string text = "";
			string text2 = "";
			string text3 = "";
			if (jArray != null)
			{
				if (jArray.Count > 0)
				{
					text = (jArray[0] as JValue)?.Value<string>() ?? "";
				}
				if (jArray.Count > 1)
				{
					text2 = (jArray[1] as JValue)?.Value<string>() ?? "";
				}
				if (jArray.Count > 2)
				{
					text3 = (jArray[2] as JValue)?.Value<string>() ?? "";
				}
			}
			if (FullImage.sprite == null)
			{
				string text4 = text;
				if (!text4.IsNullOrEmpty())
				{
					Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text4, AddressableLoadManager.ManageType.None);
					if (sprite != null)
					{
						FullImage.sprite = sprite;
					}
					else
					{
						FullImage.sprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text4)));
					}
				}
			}
			if (HandImage.sprite == null)
			{
				string text5 = text2;
				if (!text5.IsNullOrEmpty())
				{
					Sprite sprite2 = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text5, AddressableLoadManager.ManageType.None);
					if (sprite2 != null)
					{
						HandImage.sprite = sprite2;
					}
					else
					{
						Texture2D texture2D = AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text5));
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
			string text6 = text3;
			if (text6.IsNullOrEmpty())
			{
				return;
			}
			Sprite sprite3 = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text6, AddressableLoadManager.ManageType.None);
			if (sprite3 != null)
			{
				BasicImage.sprite = sprite3;
				return;
			}
			Texture2D texture2D2 = AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", text6));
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
		catch (Exception exception3)
		{
			Debug.LogException(exception3);
		}
	}

	public override void ClearInfo()
	{
		base.ClearInfo();
		KeyID.text = "";
		Detail.SetActive(value: false);
		LoadKeyIDInputField.text = "";
		FullImage.sprite = null;
		SavedFullImage = "";
		HandImage.sprite = null;
		SavedHandImage = "";
		BasicImage.sprite = null;
		SavedBasicImage = "";
	}

	public void LoadButtonClick()
	{
		Load(LoadKeyIDInputField.text);
	}

	public void LoadSkin_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load Skin", GDESchemaKeys.VFXSkill, delegate(string s)
		{
			LoadKeyIDInputField.text = s;
		}, "Name", empty_option: false, null_option: false, onlygame: false, CantName: true);
	}

	public void MySkill_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Related Skill", GDESchemaKeys.Skill, delegate(string s)
		{
			MySkillInputfield.text = s;
			MySkillChange(s);
		});
	}

	public void MySkillChange(string NewMySkill)
	{
		ChangeField("MySkill", NewMySkill);
	}

	public void MySkillDelete()
	{
		DeleteField("MySkill");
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
			Image012ToList();
		}
	}

	public void FullImageDelete()
	{
		DeleteField("Image_0", delegate
		{
			SavedFullImage = "";
			FullImage.sprite = null;
			Image012ToList();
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
			Image012ToList();
		}
	}

	public void HandImageDelete()
	{
		DeleteField("Image_1", delegate
		{
			SavedHandImage = "";
			HandImage.sprite = null;
			Image012ToList();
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
			Image012ToList();
		}
	}

	public void BasicImageDelete()
	{
		DeleteField("Image_2", delegate
		{
			SavedBasicImage = "";
			BasicImage.sprite = null;
			Image012ToList();
		});
	}

	public void Image012ToList()
	{
		string item = (Get("Image_0", includeGame: true) as JValue)?.Value<string>() ?? "";
		string item2 = (Get("Image_1", includeGame: true) as JValue)?.Value<string>() ?? "";
		string item3 = (Get("Image_2", includeGame: true) as JValue)?.Value<string>() ?? "";
		ChangeField("SkillImage", new List<string> { item, item2, item3 });
	}

	public void Particle_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Particle of Skill", GDESchemaKeys.Skill, delegate(string s)
		{
			string text = ((!ModEditorInfo.GameData.ContainsKey(s)) ? "" : ModEditorInfo.GameData.gdataGet(s, "Particle")?.Value<string>());
			ParticleInputfield.text = text;
			ParticleChange(text);
		}, "Name", empty_option: false, null_option: false, onlygame: true);
	}

	public void ParticleChange(string NewParticle)
	{
		ChangeField("Particle", NewParticle);
	}

	public void ParticleDelete()
	{
		DeleteField("Particle");
	}
}
