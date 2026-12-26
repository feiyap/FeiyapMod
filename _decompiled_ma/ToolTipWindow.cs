using System.Collections.Generic;
using ChronoArkMod;
using I2.Loc;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ToolTipWindow : MonoBehaviour
{
	public struct SkillTooltipValues
	{
		public Transform ParentTransform;

		public Skill SkillData;

		public BattleChar data;

		public int pivotx;

		public int pivoty;

		public bool tooltipdestroy;

		public bool ViewSkill;
	}

	public TextMeshProUGUI Description;

	public static GameObject TooltipParant;

	public static GameObject ToolTip;

	public Transform PlusTooltip;

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetMouseButton(0))
		{
			ToolTipDestroy();
		}
		if (ToolTip != null && TooltipParant == null)
		{
			ToolTipDestroy();
		}
	}

	public static void ToolTipDestroy()
	{
		if (ToolTip != null)
		{
			if (ToolTip.GetComponent<UI>() != null)
			{
				ToolTip.GetComponent<UI>().Delete();
			}
			else
			{
				Object.Destroy(ToolTip);
			}
			ToolTip = null;
		}
	}

	public static GameObject WindowToolTip(GameObject UI)
	{
		ToolTip = Object.Instantiate(UI, UIManager.inst.MainCanvas.transform);
		ToolTip.GetComponent<UI>().NonUICheck = true;
		if (ToolTip.GetComponent<CanvasGroup>() != null)
		{
			ToolTip.GetComponent<CanvasGroup>().blocksRaycasts = false;
		}
		return ToolTip;
	}

	public static GameObject NewToolTip(Transform ParentTransform, string ToolTipString)
	{
		return NewToolTip(ParentTransform, ToolTipString, 300, Vector2.zero, Vector2.zero, Vector2.zero);
	}

	public static GameObject NewToolTip(Transform ParentTransform, string ToolTipString, int MaxWidth, Vector2 AnchorMin, Vector2 AnchorMax, Vector2 Pivot)
	{
		ToolTipDestroy();
		ToolTip = (GameObject)Object.Instantiate(Resources.Load("Prefebs/ToolTipWindow"));
		TooltipParant = ParentTransform.gameObject;
		ToolTip.transform.SetParent(ParentTransform);
		Misc.UIInit(ToolTip);
		if (SaveManager.Difficalty != 2 && ToolTipString.Contains("<Hard>"))
		{
			if (ToolTipString.Contains("</Hard>"))
			{
				string oldValue = ToolTipString.Substring(ToolTipString.IndexOf("<Hard>"), ToolTipString.IndexOf("</Hard>") - ToolTipString.IndexOf("<Hard>") + 7);
				ToolTipString = ToolTipString.Replace(oldValue, "");
			}
			else
			{
				ToolTipString = ToolTipString.Substring(0, ToolTipString.IndexOf("<Hard>"));
			}
		}
		else if (SaveManager.Difficalty == 2 && ToolTipString.Contains("<Hard>"))
		{
			ToolTipString = ToolTipString.Replace("<Hard>", "<color=#FF0000><sprite=4>");
			ToolTipString = ToolTipString.Replace("</Hard>", "</color>");
		}
		ToolTip.GetComponent<RectTransform>().anchorMin = AnchorMin;
		ToolTip.GetComponent<RectTransform>().anchorMax = AnchorMax;
		ToolTip.GetComponent<RectTransform>().pivot = Pivot;
		ToolTip.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		ToolTip.transform.SetParent(Misc.FindCanvas(ParentTransform).transform);
		ToolTip.GetComponent<ToolTipWindow>().Description.text = ToolTipString;
		int num = (int)ToolTip.GetComponent<ToolTipWindow>().Description.preferredWidth;
		num = ((num <= MaxWidth) ? (num + 30) : MaxWidth);
		ToolTip.GetComponent<ToolTipWindow>().Description.rectTransform.sizeDelta = new Vector2(num, 0f);
		ToolTip.transform.localScale = new Vector3(1f, 1f, 1f);
		Canvas.ForceUpdateCanvases();
		ToolTip.GetComponent<ToolTipWindow>().Description.enabled = false;
		ToolTip.GetComponent<ToolTipWindow>().Description.enabled = true;
		Misc.ScreenDetect(ToolTip.GetComponent<RectTransform>());
		if (string.IsNullOrEmpty(ToolTipString))
		{
			ToolTip.gameObject.SetActive(value: false);
		}
		return ToolTip;
	}

	public static GameObject BuffToolTip(Transform ParentTransform, Buff BuffData, int pivotx = 0, int pivoty = 0)
	{
		ToolTipDestroy();
		ToolTip = (GameObject)Object.Instantiate(Resources.Load("Prefebs/BuffToolTip"));
		TooltipParant = ParentTransform.gameObject;
		ToolTip.transform.SetParent(ParentTransform);
		if (BuffData.Itemviews == null)
		{
			ToolTip.GetComponent<BuffTooltip>().Input(BuffData);
		}
		else
		{
			ToolTip.GetComponent<BuffTooltip>().Input(BuffData, 0, BuffData.Itemviews);
		}
		Misc.UIInit(ToolTip);
		ToolTip.GetComponent<RectTransform>().anchorMin = new Vector2(1f, 1f);
		ToolTip.GetComponent<RectTransform>().anchorMax = new Vector2(1f, 1f);
		ToolTip.GetComponent<RectTransform>().pivot = new Vector2(pivotx, pivoty);
		ToolTip.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		ToolTip.transform.SetParent(Misc.FindCanvas(ParentTransform).transform);
		ToolTip.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		Canvas.ForceUpdateCanvases();
		ToolTip.GetComponent<BuffTooltip>().Desc.enabled = false;
		ToolTip.GetComponent<BuffTooltip>().Desc.enabled = true;
		Misc.ScreenDetect(ToolTip.GetComponent<RectTransform>());
		return ToolTip;
	}

	public static GameObject BuffToolTip(Transform ParentTransform, List<Buff> BuffDatas, float pivotx = 0f, float pivoty = 0f)
	{
		ToolTipDestroy();
		ToolTip = (GameObject)Object.Instantiate(Resources.Load("Prefebs/BuffToolTip"));
		ToolTip.transform.SetParent(ParentTransform);
		foreach (Transform item in ToolTip.transform)
		{
			item.gameObject.SetActive(value: false);
		}
		ToolTip.GetComponent<Image>().enabled = false;
		foreach (Buff BuffData in BuffDatas)
		{
			GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefebs/BuffToolTip"));
			TooltipParant = ToolTip;
			gameObject.transform.SetParent(ToolTip.transform);
			if (BuffData.Itemviews == null)
			{
				gameObject.GetComponent<BuffTooltip>().Input(BuffData);
			}
			else
			{
				gameObject.GetComponent<BuffTooltip>().Input(BuffData, 0, BuffData.Itemviews);
			}
			Misc.UIInit(gameObject);
			gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(1f, 1f);
			gameObject.GetComponent<RectTransform>().anchorMax = new Vector2(1f, 1f);
			gameObject.GetComponent<RectTransform>().pivot = new Vector2(0f, 0f);
			gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
			gameObject.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
			gameObject.GetComponent<BuffTooltip>().Desc.enabled = false;
			gameObject.GetComponent<BuffTooltip>().Desc.enabled = true;
		}
		Canvas.ForceUpdateCanvases();
		Misc.UIInit(ToolTip);
		Misc.ScreenDetect(ToolTip.GetComponent<RectTransform>());
		ToolTip.GetComponent<RectTransform>().anchorMin = new Vector2(1f, 1f);
		ToolTip.GetComponent<RectTransform>().anchorMax = new Vector2(1f, 1f);
		ToolTip.GetComponent<RectTransform>().pivot = new Vector2(pivotx, pivoty);
		ToolTip.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		ToolTip.transform.SetParent(Misc.FindCanvas(ParentTransform).transform);
		ToolTip.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		return ToolTip;
	}

	public static GameObject SkillExTooltip(Transform ParentTransform, List<Skill_Extended> exList, int MaxWidth, Vector2 AnchorMin, Vector2 AnchorMax, Vector2 Pivot)
	{
		ToolTipDestroy();
		ToolTip = (GameObject)Object.Instantiate(Resources.Load("Prefebs/ToolTipWindow"));
		TooltipParant = ParentTransform.gameObject;
		ToolTip.transform.SetParent(ParentTransform);
		foreach (Transform item in ToolTip.transform)
		{
			item.gameObject.SetActive(value: false);
		}
		ToolTip.GetComponent<Image>().enabled = false;
		foreach (Skill_Extended ex in exList)
		{
			string text = ex.ExtendedName();
			string text2 = ex.DescExtended(ex.ExtendedDes());
			if (!string.IsNullOrEmpty(text2))
			{
				text2 = "\n\n" + ex.DescExtended(ex.ExtendedDes());
			}
			string text3 = text + text2;
			GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefebs/ToolTipWindow"));
			TooltipParant = ToolTip;
			gameObject.transform.SetParent(ToolTip.transform);
			if (SaveManager.Difficalty != 2 && text3.Contains("<Hard>"))
			{
				if (text3.Contains("</Hard>"))
				{
					string oldValue = text3.Substring(text3.IndexOf("<Hard>"), text3.IndexOf("</Hard>") - text3.IndexOf("<Hard>") + 7);
					text3 = text3.Replace(oldValue, "");
				}
				else
				{
					text3 = text3.Substring(0, text3.IndexOf("<Hard>"));
				}
			}
			else if (SaveManager.Difficalty == 2 && text3.Contains("<Hard>"))
			{
				text3 = text3.Replace("<Hard>", "<color=#FF0000><sprite=4>");
				text3 = text3.Replace("</Hard>", "</color>");
			}
			gameObject.GetComponent<RectTransform>().anchorMin = AnchorMin;
			gameObject.GetComponent<RectTransform>().anchorMax = AnchorMax;
			gameObject.GetComponent<RectTransform>().pivot = Pivot;
			gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
			gameObject.GetComponent<ToolTipWindow>().Description.text = text3;
			int num = (int)gameObject.GetComponent<ToolTipWindow>().Description.preferredWidth;
			num = ((num <= MaxWidth) ? (num + 30) : MaxWidth);
			gameObject.GetComponent<ToolTipWindow>().Description.rectTransform.sizeDelta = new Vector2(num, 0f);
			gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
			Canvas.ForceUpdateCanvases();
			gameObject.GetComponent<ToolTipWindow>().Description.enabled = false;
			gameObject.GetComponent<ToolTipWindow>().Description.enabled = true;
			if (string.IsNullOrEmpty(text3))
			{
				gameObject.gameObject.SetActive(value: false);
			}
			Misc.UIInit(gameObject);
		}
		Misc.UIInit(ToolTip);
		Misc.ScreenDetect(ToolTip.GetComponent<RectTransform>());
		ToolTip.GetComponent<RectTransform>().anchorMin = new Vector2(1f, 1f);
		ToolTip.GetComponent<RectTransform>().anchorMax = new Vector2(1f, 1f);
		ToolTip.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
		ToolTip.GetComponent<RectTransform>().anchoredPosition = new Vector3(0f, 0f, 0f);
		ToolTip.GetComponent<RectTransform>().localScale = new Vector3(1f, 1f, 1f);
		return ToolTip;
	}

	public static GameObject itemTooltip(Transform trans, ItemBase Item)
	{
		GameObject gameObject = NewToolTip(trans, Item.ToolTip(), 350, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(0f, 1f));
		if (Item.IsBattleTempItem)
		{
			TextMeshProUGUI description = gameObject.GetComponent<ToolTipWindow>().Description;
			description.text = description.text + "\n" + ScriptLocalization.UI_Battle_Tooltip.TempItemAlarm;
		}
		if (ModInfoCheck(Item.itemkey))
		{
			ModInfoToolTip(Item.itemkey, gameObject.transform.Find("PlusTooltip"), "Item");
		}
		return gameObject;
	}

	public static GameObject SkillToolTip(Transform ParentTransform, Skill SkillData, BattleChar data, int pivotx = 0, int pivoty = 1, bool tooltipdestroy = true, bool ViewSkill = false, bool ForceManaView = false)
	{
		SkillTooltipValues skillvalues = new SkillTooltipValues
		{
			ParentTransform = ParentTransform,
			SkillData = SkillData,
			data = data,
			pivotx = pivotx,
			pivoty = pivoty,
			tooltipdestroy = tooltipdestroy,
			ViewSkill = ViewSkill
		};
		if (tooltipdestroy)
		{
			ToolTipDestroy();
		}
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefebs/SkillToolTip"));
		TooltipParant = ParentTransform.gameObject;
		gameObject.transform.SetParent(ParentTransform);
		Misc.UIInit(gameObject);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		if (ForceManaView)
		{
			gameObject.GetComponent<SkillToolTip>().ForceManaView = true;
		}
		gameObject.GetComponent<SkillToolTip>().Input(SkillData, data.GetStat, skillvalues);
		gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(1f, 1f);
		gameObject.GetComponent<RectTransform>().anchorMax = new Vector2(1f, 1f);
		gameObject.GetComponent<RectTransform>().pivot = new Vector2(pivotx, pivoty);
		gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		gameObject.transform.SetParent(Misc.FindCanvas(ParentTransform).transform);
		Canvas.ForceUpdateCanvases();
		gameObject.GetComponent<SkillToolTip>().MainString.enabled = false;
		gameObject.GetComponent<SkillToolTip>().MainString.enabled = true;
		if (ModInfoCheck(SkillData.MySkill.KeyID))
		{
			ModInfoToolTip(SkillData.MySkill.KeyID, gameObject.GetComponent<SkillToolTip>().PlusTooltip, "Skill");
		}
		Misc.ScreenDetect(gameObject.GetComponent<RectTransform>());
		gameObject.transform.SetParent(UIManager.inst.MainCanvas.transform);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		if (ViewSkill)
		{
			return gameObject;
		}
		ToolTip = gameObject;
		return ToolTip;
	}

	public static GameObject SkillToolTip_Collection(Transform ParentTransform, Skill SkillData, BattleChar data, SkillPrefab sp, int pivotx = 0, int pivoty = 1, bool tooltipdestroy = true, bool ViewSkill = false, bool ForceManaView = true)
	{
		SkillTooltipValues skillvalues = new SkillTooltipValues
		{
			ParentTransform = ParentTransform,
			SkillData = SkillData,
			data = data,
			pivotx = pivotx,
			pivoty = pivoty,
			tooltipdestroy = tooltipdestroy,
			ViewSkill = ViewSkill
		};
		if (tooltipdestroy)
		{
			ToolTipDestroy();
		}
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefebs/SkillToolTip"));
		TooltipParant = ParentTransform.gameObject;
		gameObject.transform.SetParent(ParentTransform);
		Misc.UIInit(gameObject);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		if (ForceManaView)
		{
			gameObject.GetComponent<SkillToolTip>().ForceManaView = true;
		}
		gameObject.GetComponent<SkillToolTip>().Input(SkillData, data.GetStat, skillvalues, View: false, sp);
		gameObject.GetComponent<RectTransform>().anchorMin = new Vector2(1f, 1f);
		gameObject.GetComponent<RectTransform>().anchorMax = new Vector2(1f, 1f);
		gameObject.GetComponent<RectTransform>().pivot = new Vector2(pivotx, pivoty);
		gameObject.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		gameObject.transform.SetParent(Misc.FindCanvas(ParentTransform).transform);
		Canvas.ForceUpdateCanvases();
		gameObject.GetComponent<SkillToolTip>().MainString.enabled = false;
		gameObject.GetComponent<SkillToolTip>().MainString.enabled = true;
		if (ModInfoCheck(SkillData.MySkill.KeyID))
		{
			ModInfoToolTip(SkillData.MySkill.KeyID, gameObject.GetComponent<SkillToolTip>().PlusTooltip, "Skill");
		}
		Misc.ScreenDetect(gameObject.GetComponent<RectTransform>());
		gameObject.transform.SetParent(UIManager.inst.MainCanvas.transform);
		gameObject.transform.localScale = new Vector3(1f, 1f, 1f);
		if (ViewSkill)
		{
			return gameObject;
		}
		ToolTip = gameObject;
		return ToolTip;
	}

	public static void PlusTooltipsView_Mod(string Name, string Desc, Transform transform)
	{
		Name = "<b>" + Name + "</b>";
		GameObject gameObject = (GameObject)Object.Instantiate(Resources.Load("Prefebs/ToolTipWindow"), transform);
		gameObject.GetComponent<ToolTipWindow>().Description.text = Name + "\n" + Desc;
		gameObject.GetComponent<RectTransform>().pivot = new Vector2(0f, 1f);
		gameObject.GetComponent<ToolTipWindow>().Description.GetComponent<RectTransform>().sizeDelta = new Vector2(200f, gameObject.GetComponent<ToolTipWindow>().Description.GetComponent<RectTransform>().sizeDelta.y);
		gameObject.GetComponent<ToolTipWindow>().Description.fontSize = 19f;
		gameObject.transform.localPosition = Vector3.zero;
		ContentSizeFitter component = gameObject.GetComponent<ContentSizeFitter>();
		component.enabled = false;
		component.SetLayoutVertical();
		component.enabled = true;
		RectTransform component2 = transform.GetComponent<RectTransform>();
		component2.anchorMin = new Vector2(0f, 1f);
		component2.anchorMax = new Vector2(0f, 1f);
		component2.anchoredPosition = new Vector3(transform.parent.GetComponent<RectTransform>().sizeDelta.x + 1f, 1f, 0f);
		if (Misc.ScreenDetectcheck(gameObject.transform.GetComponent<RectTransform>()))
		{
			component2.anchorMin = new Vector2(0f, 1f);
			component2.anchorMax = new Vector2(0f, 1f);
			component2.anchoredPosition = new Vector3(-240f, 1f, 0f);
		}
	}

	public static void ModInfoToolTip(string key, Transform transform, string tipClass)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			if (ModManager.getModInfo(loadedMod).gdeinfo.Added.Contains(key))
			{
				PlusTooltipsView_Mod("Mod " + tipClass, "Name: " + ModManager.getModInfo(loadedMod).Title + "\nAuthor: " + ModManager.getModInfo(loadedMod).Author, transform);
			}
		}
	}

	public static bool ModInfoCheck(string key)
	{
		foreach (string loadedMod in ModManager.LoadedMods)
		{
			if (ModManager.getModInfo(loadedMod).gdeinfo.Added.Contains(key))
			{
				return true;
			}
		}
		return false;
	}
}
