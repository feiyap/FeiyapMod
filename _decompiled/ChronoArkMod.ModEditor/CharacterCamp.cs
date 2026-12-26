using System.Collections.Generic;
using System.IO;
using ChronoArkMod.ModData;
using GameDataEditor;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace ChronoArkMod.ModEditor;

public class CharacterCamp : ModEditorSubPanel_Schema
{
	public Image[] CampImage = new Image[4];

	public string[] SavedCampImage = new string[4];

	public ImageDrag Pivot_L;

	public ImageDrag Pivot_R;

	public TMP_InputField CampSelectWordInputField;

	public override string SubPanelTitle => "Camp";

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
		CampSelectWordInputField.text = (base.Main_Schema.Get("CampSelectWord", includeGame: true) as JValue)?.Value<string>();
		Pivot_L.onValueChange = CampPositionChange;
		Pivot_R.onValueChange = CampPositionChange;
		List<string> list = new List<string>();
		if (base.Main_Schema.Get("CampSD", includeGame: true) is JArray jArray)
		{
			foreach (JToken item2 in jArray)
			{
				string item = "";
				if (item2 is JValue)
				{
					string text = (item2 as JValue).Value<string>();
					if (!text.IsNullOrEmpty())
					{
						item = text;
					}
				}
				list.Add(item);
			}
		}
		for (int i = 0; i < CampImage.Length; i++)
		{
			if (!(CampImage[i].sprite == null) || i >= list.Count)
			{
				continue;
			}
			string text2 = list[i];
			if (!text2.IsNullOrEmpty())
			{
				Sprite sprite = AddressableLoadManager.LoadAsyncCompletion<Sprite>(text2, AddressableLoadManager.ManageType.None);
				if (sprite != null)
				{
					SetCampImage(sprite, i);
				}
				else
				{
					SetCampImageFromFile(text2, i);
				}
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

	public void ResetPivot()
	{
		ModEditorChangeDel del = base.info.GetDel(base.NowKeyID, "CampSD");
		if (del != null)
		{
			del.myValues["pivot01"] = new Vector2(0.5f, 0.5f).ToDictValue();
			del.myValues["pivot23"] = new Vector2(0.5f, 0.5f).ToDictValue();
		}
		Pivot_L.m_rt.pivot = new Vector2(0.5f, 0.5f);
		Pivot_R.m_rt.pivot = new Vector2(0.5f, 0.5f);
		UpdateInfo();
	}

	public override void ClearInfo()
	{
		for (int i = 0; i < 4; i++)
		{
			SavedCampImage[i] = null;
			CampImage[i].sprite = null;
		}
		base.ClearInfo();
	}

	public void CampPositionChange(Vector2 offsetMax, Vector2 offsetMin, Vector2 pivot)
	{
		ModEditorChangeDel del = base.info.GetDel(base.NowKeyID, "CampSD");
		if (del != null)
		{
			del.myValues["pivot01"] = GetPivot(Pivot_L.m_rt, CampImage[0]).ToDictValue();
			del.myValues["pivot23"] = GetPivot(Pivot_R.m_rt, CampImage[2]).ToDictValue();
		}
		UpdateInfo();
	}

	public void SaveCamp(int index)
	{
		if (!SavedCampImage[index].IsNullOrEmpty())
		{
			string path = Path.Combine(ModEditorUtil.ValidFileName(base.NowKeyID) + $"CampSD{index}.png");
			string text = Path.Combine(base.info.DirectoryPath, "Assets", ModEditorUtil.ValidFolderName(base.NowKeyID));
			Directory.CreateDirectory(text);
			string dest = Path.Combine(text, path);
			ModEditorUtil.CopyFile(SavedCampImage[index], dest, overwrite: true);
		}
	}

	public void SaveCamp0()
	{
		SaveCamp(0);
	}

	public void SaveCamp1()
	{
		SaveCamp(1);
	}

	public void SaveCamp2()
	{
		SaveCamp(2);
	}

	public void SaveCamp3()
	{
		SaveCamp(3);
	}

	public UnityAction SaveCampDel(int index)
	{
		return index switch
		{
			0 => SaveCamp0, 
			1 => SaveCamp1, 
			2 => SaveCamp2, 
			3 => SaveCamp3, 
			_ => null, 
		};
	}

	public void CampChange(int index)
	{
		string text = ModEditorUtil.LoadImage("");
		if (text.IsNullOrEmpty())
		{
			return;
		}
		string text2 = Path.Combine(ModEditorUtil.ValidFolderName(base.NowKeyID), ModEditorUtil.ValidFileName(base.NowKeyID) + $"CampSD{index}.png");
		AddSaveTask("CampSD", text2, text);
		SetCampImageFromFile(text, index);
		SavedCampImage[index] = text;
		List<string> list = new List<string>();
		if (base.Main_Schema.Get("CampSD", includeGame: true) is JArray jArray)
		{
			foreach (JToken item2 in jArray)
			{
				string item = "";
				if (item2 is JValue)
				{
					string text3 = (item2 as JValue).Value<string>();
					if (!text3.IsNullOrEmpty())
					{
						item = text3;
					}
				}
				list.Add(item);
			}
		}
		for (int i = 0; i < 4; i++)
		{
			if (i >= list.Count)
			{
				list.Add("");
			}
		}
		list[index] = text2;
		ChangeField("CampSD", list);
	}

	public void CampDelete()
	{
		DeleteField("CampSD", DeleteCampAfter_NoConfirm);
	}

	public void DeleteCampAfter_NoConfirm()
	{
		ResetPivot();
		for (int i = 0; i < 4; i++)
		{
			SavedCampImage[i] = null;
			CampImage[i].sprite = null;
		}
	}

	public void ShowExamplePNG()
	{
		string text = Path.Combine(Application.streamingAssetsPath, "CampSDExample");
		Directory.CreateDirectory(text);
		Application.OpenURL("file:///" + text);
	}

	public void SetCampImage(Sprite sp, int i)
	{
		ModEditorChangeDel del = base.info.GetDel(base.NowKeyID, "CampSD", Create: true);
		del.MyChangeType = "CampSD";
		Vector2 vector = new Vector2(0.5f, 0.5f);
		if (del != null)
		{
			vector = del.GetCampPivot(i);
		}
		Texture2D texture = sp.texture;
		if (texture != null)
		{
			if (vector == new Vector2(0.5f, 0.5f))
			{
				vector = sp.pivot / sp.rect.size;
			}
			CampImage[i].sprite = Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), vector, 100f, 0u, SpriteMeshType.FullRect);
			CampImage[i].SetNativeSize();
		}
		CampImage[i].rectTransform.pivot = new Vector2(0.5f, 0.5f);
		if (i == 0)
		{
			SetPivot(Pivot_L.m_rt, vector, CampImage[i]);
		}
		if (i == 2)
		{
			SetPivot(Pivot_R.m_rt, vector, CampImage[i]);
		}
	}

	public void SetCampImageFromFile(string path, int i)
	{
		ModEditorChangeDel del = base.info.GetDel(base.NowKeyID, "CampSD", Create: true);
		del.MyChangeType = "CampSD";
		Vector2 pivot = new Vector2(0.5f, 0.5f);
		if (del != null)
		{
			pivot = del.GetCampPivot(i);
		}
		Texture2D texture2D = AssetGeneratingTools.LoadTexture(Path.Combine(base.info.DirectoryPath, "Assets", path));
		if (texture2D != null)
		{
			CampImage[i].sprite = Sprite.Create(texture2D, new Rect(0f, 0f, texture2D.width, texture2D.height), pivot, 100f, 0u, SpriteMeshType.FullRect);
			CampImage[i].SetNativeSize();
		}
		CampImage[i].rectTransform.pivot = new Vector2(0.5f, 0.5f);
		if (i == 0)
		{
			SetPivot(Pivot_L.m_rt, pivot, CampImage[i]);
		}
		if (i == 2)
		{
			SetPivot(Pivot_R.m_rt, pivot, CampImage[i]);
		}
	}

	public void CampSelectWordChange(string NewCampSelectWord)
	{
		ChangeField("CampSelectWord", NewCampSelectWord);
	}

	public void CampSelectWordDelete()
	{
		DeleteField("CampSelectWord");
	}
}
