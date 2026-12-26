using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using ChronoArkMod.ModData;
using ChronoArkMod.ModEditor.CSProject;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class EnemyInit : ModEditorSubPanel_Schema
{
	public TextMeshProUGUI KeyID;

	public GameObject Detail;

	public TMP_InputField LoadKeyIDInputField;

	public TMP_InputField NameInputField;

	public Image MainImageImage;

	public string SavedMainImage;

	public ImageDrag MainImageDrag;

	public TMP_Dropdown EnemyAnimation;

	public TMP_Dropdown NowChangingPos;

	public RectTransform[] NowChangingTransform;

	public ListEditorV2 Passives_ListEditor;

	public TMP_InputField Passives_InputField;

	public ListEditorV2 Skills_ListEditor;

	public TMP_InputField Skills_InputField;

	public Transform FaceShow;

	private GameObject FaceGameObject;

	public ImageDrag FaceDrag;

	private Sprite FaceSprite;

	public string SavedFace;

	public TMP_Dropdown AIDropDown;

	public Toggle BossToggle;

	public Toggle NotCursedToggle;

	public override string SubPanelTitle => "Basic";

	public override bool interactable => base.info != null;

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
				NameInputField.text = (base.Main_Schema.Get("name", includeGame: true) as JValue)?.Value<string>();
				MainImageDrag.onValueChange = PositionChange;
				NowChangingPos.options.Clear();
				NowChangingPos.AddOptions(new List<string> { "Pivot", "Head", "Center", "UI" });
				NowChangingPosChange(NowChangingPos.value);
				EnemyAnimation.options.Clear();
				EnemyAnimation.AddOptions(new List<string> { "None", "Move Up and Down" });
				if (GetDel().myValues.TryGetValue("Animation", out var value) && value.ToString() == "Move Up and Down")
				{
					EnemyAnimation.SetValueWithoutNotify(1);
				}
				else
				{
					EnemyAnimation.SetValueWithoutNotify(0);
					GetDel().myValues["Animation"] = "None";
				}
				if (MainImageImage == null)
				{
					return;
				}
				if (MainImageImage.sprite == null)
				{
					string text = GetDel().myValues["path"].ToString();
					if (!text.IsNullOrEmpty())
					{
						SetImageFromFile(text, MainImageImage);
					}
				}
				List<string> list = new List<string>();
				foreach (JToken item in (base.Main_Schema.Get("Passives", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
				{
					if (item is JValue)
					{
						string text2 = (item as JValue).Value<string>();
						if (!text2.IsNullOrEmpty())
						{
							list.Add(text2);
						}
					}
				}
				Passives_ListEditor.SetDatas(list);
				List<string> list2 = new List<string>();
				foreach (JToken item2 in (base.Main_Schema.Get("Skills", includeGame: true) as JArray)?.ToList() ?? new List<JToken>())
				{
					if (item2 is JValue)
					{
						string text3 = (item2 as JValue).Value<string>();
						if (!text3.IsNullOrEmpty())
						{
							list2.Add(text3);
						}
					}
				}
				Skills_ListEditor.SetDatas(list2);
				if (FaceGameObject == null || FaceSprite == null)
				{
					if (FaceGameObject != null)
					{
						UnityEngine.Object.Destroy(FaceGameObject);
					}
					string text4 = (base.Main_Schema.Get("Face", includeGame: true) as JValue)?.Value<string>();
					string text5 = "";
					ModEditorChangeDel del = base.info.GetDel(base.NowKeyID, "Face");
					if (del != null)
					{
						text5 = del.DelApply(text4);
					}
					if (!text5.IsNullOrEmpty())
					{
						text4 = text5;
					}
					if (!text4.IsNullOrEmpty())
					{
						FaceGameObject = UnityEngine.Object.Instantiate(AddressableLoadManager.LoadAsyncCompletion<GameObject>(text4, AddressableLoadManager.ManageType.None));
						FaceGameObject.transform.SetParent(FaceShow, worldPositionStays: false);
						FaceDrag.m_rt = FaceGameObject?.GetComponent<RectTransform>();
						if (FaceSprite != null)
						{
							FaceGameObject.GetComponent<Image>().sprite = FaceSprite;
						}
						FaceGameObject.GetComponent<Image>().SetNativeSize();
						FaceSprite = FaceGameObject.GetComponent<Image>().sprite;
					}
				}
				base.info.GetDel(base.NowKeyID, "Face")?.GetPos(FaceGameObject);
				AIDropDown.ClearOptions();
				string text6 = base.Main_Schema.GetFromGameData("AI")?.Value<string>();
				List<string> list3 = new List<string> { "" };
				if (!text6.IsNullOrEmpty())
				{
					list3.Add(text6);
				}
				list3.AddRange(from t in base.info.GetScripts<AI>()
					select t.FullName);
				AIDropDown.AddOptions(list3);
				int valueWithoutNotify = AIDropDown.options.FindIndex((TMP_Dropdown.OptionData o) => o.text == (base.Main_Schema.Get("AI", includeGame: true) as JValue)?.Value<string>());
				AIDropDown.SetValueWithoutNotify(valueWithoutNotify);
				BossToggle.SetNoCallback((base.Main_Schema.Get("Boss", includeGame: true) as JValue)?.Value<bool>() ?? false);
				NotCursedToggle.SetNoCallback((base.Main_Schema.Get("NotCursed", includeGame: true) as JValue)?.Value<bool>() ?? false);
			}
			LoadKeyIDInputField.text = "";
			FaceDrag.onValueChange = FacePositionChange;
		}
		catch (Exception exception)
		{
			Debug.LogException(exception);
		}
	}

	public override void ClearInfo()
	{
		Skills_ListEditor.Reset();
		Passives_ListEditor.Reset();
		base.ClearInfo();
		KeyID.text = "";
		Detail.SetActive(value: false);
		NameInputField.text = "";
		MainImageImage.sprite = null;
		SavedMainImage = "";
		UnityEngine.Object.Destroy(FaceGameObject);
		FaceGameObject = null;
		FaceSprite = null;
		SavedFace = "";
	}

	public void LoadButtonClick()
	{
		Load(LoadKeyIDInputField.text);
	}

	public void LoadEnemy_Choose()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Load Enemy", GDESchemaKeys.Enemy, delegate(string s)
		{
			LoadKeyIDInputField.text = s;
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

	public static void SetPivot(RectTransform pRect, Vector2 pivot, Image CampSD)
	{
		pRect.pivot = -(pivot - new Vector2(0.5f, 0.5f)) * CampSD.rectTransform.sizeDelta / pRect.sizeDelta + new Vector2(0.5f, 0.5f);
	}

	public static Vector2 GetPivot(RectTransform pRect, Image CampSD)
	{
		return -(pRect.pivot - new Vector2(0.5f, 0.5f)) / CampSD.rectTransform.sizeDelta * pRect.sizeDelta + new Vector2(0.5f, 0.5f);
	}

	public ModEditorChangeDel GetDel()
	{
		ModEditorChangeDel del = base.info.GetDel(base.NowKeyID, "BattleObject", Create: true);
		del.MyChangeType = "EnemyBattleObject";
		if (!del.myValues.ContainsKey("path"))
		{
			del.myValues["path"] = "";
		}
		return del;
	}

	public void EnemyAnimationChange(int index)
	{
		GetDel().myValues["Animation"] = EnemyAnimation.options[index].text;
	}

	public void NowChangingPosChange(int index)
	{
		RectTransform[] nowChangingTransform = NowChangingTransform;
		for (int i = 0; i < nowChangingTransform.Length; i++)
		{
			nowChangingTransform[i].gameObject.SetActive(value: false);
		}
		NowChangingTransform[index].gameObject.SetActive(value: true);
		MainImageDrag.m_rt = NowChangingTransform[index];
	}

	public void PositionChange(Vector2 offsetMax, Vector2 offsetMin, Vector2 pivot)
	{
		ModEditorChangeDel del = GetDel();
		if (del != null)
		{
			del.myValues[NowChangingPos.options[NowChangingPos.value].text] = GetPivot(MainImageDrag.m_rt, MainImageImage).ToDictValue();
		}
		UpdateInfo();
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
			AddSaveTask("BattleObject", text2, text);
			SetImageFromFile(text, MainImageImage);
			MainImageImage.SetNativeSize();
			SavedMainImage = text;
			GetDel().myValues["path"] = text2;
		}
	}

	public void MainImageDelete()
	{
		DeleteField("BattleObject", delegate
		{
			GetDel().myValues["path"] = "";
			ResetPivot();
			SavedMainImage = "";
			MainImageImage.sprite = null;
		});
	}

	public void SetImageFromFile(string path, Image image)
	{
		ModEditorChangeDel del = GetDel();
		Vector2 pivot = new Vector2(0.5f, 0.5f);
		if (del != null)
		{
			pivot = del.GetEnemyBattleObjectPosition("Pivot");
		}
		Texture2D texture2D = AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", path));
		if (texture2D != null)
		{
			image.sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), pivot, 100f, 0u, SpriteMeshType.FullRect);
			image.SetNativeSize();
		}
		image.rectTransform.pivot = new Vector2(0.5f, 0.5f);
		for (int i = 0; i < 4; i++)
		{
			Vector2 pivot2 = new Vector2(0.5f, 0.5f);
			string text = NowChangingPos.options[i].text;
			if (del != null)
			{
				pivot2 = del.GetEnemyBattleObjectPosition(text);
			}
			SetPivot(NowChangingTransform[i], pivot2, image);
		}
	}

	public void ResetPivot()
	{
		ModEditorChangeDel del = GetDel();
		if (del != null)
		{
			foreach (TMP_Dropdown.OptionData option in NowChangingPos.options)
			{
				del.myValues[option.text] = new Vector2(0.5f, 0.5f).ToDictValue();
			}
		}
		RectTransform[] nowChangingTransform = NowChangingTransform;
		for (int i = 0; i < nowChangingTransform.Length; i++)
		{
			nowChangingTransform[i].pivot = new Vector2(0.5f, 0.5f);
		}
		UpdateInfo();
	}

	public void ChangePassives()
	{
		List<string> list = Passives_ListEditor.Get<string>();
		ChangeField("Passives", list);
	}

	public void AddPassives()
	{
		string text = Passives_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			Passives_ListEditor.AddData(text);
			ChangePassives();
		}
	}

	public void PassivesDelete()
	{
		DeleteField("Passives");
	}

	public void Choose_Passives()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Passive Buff", GDESchemaKeys.Buff, delegate(string s)
		{
			Passives_InputField.text = s;
		});
	}

	public void ChangeSkills()
	{
		List<string> list = Skills_ListEditor.Get<string>();
		ChangeField("Skills", list);
	}

	public void AddSkills()
	{
		string text = Skills_InputField.text;
		if (!text.IsNullOrEmpty())
		{
			Skills_ListEditor.AddData(text);
			ChangeSkills();
		}
	}

	public void SkillsDelete()
	{
		DeleteField("Skills");
	}

	public void Choose_Skills()
	{
		ModEditorV2.instance.ChooseKeyIDUI.Init("Skills", GDESchemaKeys.Skill, delegate(string s)
		{
			Skills_InputField.text = s;
		});
	}

	public void SaveFace(string SavedFace, string NowKeyID, ModEditorInfo info)
	{
		if (!SavedFace.IsNullOrEmpty())
		{
			ModEditorChangeDel del = info.GetDel(NowKeyID, "Face");
			if (del != null)
			{
				string text = Path.Combine(info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(NowKeyID));
				Directory.CreateDirectory(text);
				string path = Path.Combine(ModEditorUtil.ValidFileName(NowKeyID) + "Face.png");
				string dest = Path.Combine(text, path);
				ModEditorUtil.CopyFile(SavedFace, dest, overwrite: true);
				del.myValues["path"] = Path.Combine(ModEditorUtil.ValidFolderName(NowKeyID), path);
			}
		}
	}

	public void FaceImageChange()
	{
		string ImagePath = ModEditorUtil.LoadImage("");
		if (!ImagePath.IsNullOrEmpty())
		{
			ModEditorChangeDel del = base.info.GetDel(base.NowKeyID, "Face", Create: true);
			del.MyChangeType = "Face";
			del.myValues.Remove("offsetMax");
			del.myValues.Remove("offsetMin");
			del.myValues.Remove("pivot");
			del.PrePare();
			AddSaveTask("Face", delegate
			{
				SaveFace(ImagePath, base.NowKeyID, base.info);
			});
			del.myValues["path"] = "";
			UnityEngine.Object.Destroy(FaceGameObject);
			FaceGameObject = null;
			FaceSprite = Misc.CreatSprite(AssetGeneratingTools.LoadTexture(ImagePath));
			SavedFace = ImagePath;
			UpdateInfo();
		}
	}

	public void FacePositionChange(Vector2 offsetMax, Vector2 offsetMin, Vector2 pivot)
	{
		ModEditorChangeDel del = base.info.GetDel(base.NowKeyID, "Face");
		if (del != null)
		{
			del.myValues["offsetMax"] = offsetMax.ToDictValue();
			del.myValues["offsetMin"] = offsetMin.ToDictValue();
			del.myValues["pivot"] = pivot.ToDictValue();
		}
		UpdateInfo();
	}

	public void FaceDelete()
	{
		base.confirmUI.Init("Delete [" + base.NowKeyID + "] [Face]?", "", delegate
		{
			UnityEngine.Object.Destroy(FaceGameObject);
			FaceGameObject = null;
			FaceSprite = null;
			SavedFace = "";
			base.info.DeleteDel(base.NowKeyID, "Face");
			UpdateInfo();
		});
	}

	public void AIChange(int index)
	{
		string text = AIDropDown.options[index].text;
		ChangeField("AI", text);
	}

	public void AIDelete()
	{
		DeleteField("AI");
	}

	public void CreateScriptTemplate()
	{
		CSProjectManager.CreateTemplateFile(base.info.ModID, base.Main_Schema.KeyInfo(base.NowKeyID), base.NowKeyID, "AI", GDESchemaKeys.Enemy);
	}

	public void BossChange(bool NewBoss)
	{
		ChangeField("Boss", NewBoss);
	}

	public void BossDelete()
	{
		DeleteField("Boss");
	}

	public void NotCursedChange(bool NewNotCursed)
	{
		ChangeField("NotCursed", NewNotCursed);
	}

	public void NotCursedDelete()
	{
		DeleteField("NotCursed");
	}
}
