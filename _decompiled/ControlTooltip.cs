using System.Collections.Generic;
using I2.Loc;
using TMPro;
using UnityEngine;

public class ControlTooltip : MonoBehaviour
{
	[Tooltip("상(W)[0] 하(S)[1] 좌(A)[2] 우(D)[3] 점프(SPACE)[4] 상호작용(E)[5] 달리기(L_SHIFT)[6] 맵(M)[7] 캐릭터정보창(TAB)[8]턴 종료(Q)[9] 고정능력 1~4(F1-F4)[10~13] 스킬 1~10(1~0)[14~23]대화스킵(LCtrl)[24], ESC[25], 대기(R)[26]")]
	public int index;

	public LocalizedString ToolTipString_l2;

	private SimpleTooltip g;

	public Vector2 Pivot;

	public int MaxWidth;

	public Vector2 AnchorMin;

	public Vector2 AnchorMax;

	public bool IsTooltip;

	public TextMeshProUGUI MyText;

	public string PadKey;

	public static List<ControlTooltip> AllControlTooltip = new List<ControlTooltip>();

	private void OnEnable()
	{
		AllControlTooltip.Add(this);
		Init();
	}

	private void OnDisable()
	{
		AllControlTooltip.Remove(this);
	}

	private void Start()
	{
		if (IsTooltip)
		{
			if (GetComponent<SimpleTooltip>() != null)
			{
				g = GetComponent<SimpleTooltip>();
				g.ToolTipString_l2 = null;
			}
			else
			{
				g = base.gameObject.AddComponent<SimpleTooltip>();
				g.Pivot = Pivot;
				g.MaxWitdth = MaxWidth;
				g.AnchorMin = AnchorMin;
				g.AnchorMax = AnchorMax;
			}
		}
		else if (GetComponent<TextMeshProUGUI>() != null)
		{
			MyText = GetComponent<TextMeshProUGUI>();
		}
		ControlOption.SettingKeys.Add(base.gameObject);
		Init();
	}

	public void Init(int temp = -1)
	{
		string text = "";
		if (GamepadManager.IsPad)
		{
			text = string.Format(ToolTipString_l2, SpriteText(PadKey));
		}
		else if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (temp != -1)
			{
				index = temp;
			}
			switch (index)
			{
			case 0:
				text = string.Format(ToolTipString_l2, SpriteText("W"));
				break;
			case 1:
				text = string.Format(ToolTipString_l2, SpriteText("S"));
				break;
			case 2:
				text = string.Format(ToolTipString_l2, SpriteText("A"));
				break;
			case 3:
				text = string.Format(ToolTipString_l2, SpriteText("D"));
				break;
			case 4:
				text = string.Format(ToolTipString_l2, SpriteText("Space"));
				break;
			case 5:
				text = string.Format(ToolTipString_l2, SpriteText("E"));
				break;
			case 6:
				text = string.Format(ToolTipString_l2, SpriteText("LeftShift"));
				break;
			case 7:
				text = string.Format(ToolTipString_l2, SpriteText("M"));
				break;
			case 8:
				text = string.Format(ToolTipString_l2, SpriteText("Tab"));
				break;
			case 9:
				text = string.Format(ToolTipString_l2, SpriteText("Q"));
				break;
			case 10:
				text = string.Format(ToolTipString_l2, SpriteText("F1"));
				break;
			case 11:
				text = string.Format(ToolTipString_l2, SpriteText("F2"));
				break;
			case 12:
				text = string.Format(ToolTipString_l2, SpriteText("F3"));
				break;
			case 13:
				text = string.Format(ToolTipString_l2, SpriteText("F4"));
				break;
			case 14:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha1"));
				break;
			case 15:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha2"));
				break;
			case 16:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha3"));
				break;
			case 17:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha4"));
				break;
			case 18:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha5"));
				break;
			case 19:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha6"));
				break;
			case 20:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha7"));
				break;
			case 21:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha8"));
				break;
			case 22:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha9"));
				break;
			case 23:
				text = string.Format(ToolTipString_l2, SpriteText("Alpha0"));
				break;
			case 24:
				text = string.Format(ToolTipString_l2, SpriteText("LeftControl"));
				break;
			case 25:
				text = string.Format(ToolTipString_l2, SpriteText("Escape"));
				break;
			case 26:
				text = string.Format(ToolTipString_l2, SpriteText("R"));
				break;
			}
		}
		else
		{
			string text2 = ((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[index]/*cast due to constrained. prefix*/).ToString();
			text = ((!(text2 == "None")) ? string.Format(ToolTipString_l2, SpriteText(text2)) : string.Format(ToolTipString_l2, ""));
		}
		if (IsTooltip)
		{
			if (g != null)
			{
				g.TooltipString = text;
			}
		}
		else
		{
			MyText.text = text;
		}
	}

	public static string InitText(int _index, string text, string Padtext)
	{
		string result = "";
		if (GamepadManager.IsPad)
		{
			result = string.Format(text, SpriteText2(Padtext));
		}
		else if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			switch (_index)
			{
			case 0:
				result = string.Format(text, SpriteText2("W"));
				break;
			case 1:
				result = string.Format(text, SpriteText2("S"));
				break;
			case 2:
				result = string.Format(text, SpriteText2("A"));
				break;
			case 3:
				result = string.Format(text, SpriteText2("D"));
				break;
			case 4:
				result = string.Format(text, SpriteText2("Space"));
				break;
			case 5:
				result = string.Format(text, SpriteText2("E"));
				break;
			case 6:
				result = string.Format(text, SpriteText2("LeftShift"));
				break;
			case 7:
				result = string.Format(text, SpriteText2("M"));
				break;
			case 8:
				result = string.Format(text, SpriteText2("Tab"));
				break;
			case 9:
				result = string.Format(text, SpriteText2("Q"));
				break;
			case 10:
				result = string.Format(text, SpriteText2("F1"));
				break;
			case 11:
				result = string.Format(text, SpriteText2("F2"));
				break;
			case 12:
				result = string.Format(text, SpriteText2("F3"));
				break;
			case 13:
				result = string.Format(text, SpriteText2("F4"));
				break;
			case 14:
				result = string.Format(text, SpriteText2("Alpha1"));
				break;
			case 15:
				result = string.Format(text, SpriteText2("Alpha2"));
				break;
			case 16:
				result = string.Format(text, SpriteText2("Alpha3"));
				break;
			case 17:
				result = string.Format(text, SpriteText2("Alpha4"));
				break;
			case 18:
				result = string.Format(text, SpriteText2("Alpha5"));
				break;
			case 19:
				result = string.Format(text, SpriteText2("Alpha6"));
				break;
			case 20:
				result = string.Format(text, SpriteText2("Alpha7"));
				break;
			case 21:
				result = string.Format(text, SpriteText2("Alpha8"));
				break;
			case 22:
				result = string.Format(text, SpriteText2("Alpha9"));
				break;
			case 23:
				result = string.Format(text, SpriteText2("Alpha0"));
				break;
			case 24:
				result = string.Format(text, SpriteText2("LeftControl"));
				break;
			case 25:
				result = string.Format(text, SpriteText2("Escape"));
				break;
			case 26:
				result = string.Format(text, SpriteText2("R"));
				break;
			}
		}
		else
		{
			string text2 = ((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[_index]/*cast due to constrained. prefix*/).ToString();
			result = ((!(text2 == "None")) ? string.Format(text, SpriteText2(text2)) : string.Format(text, ""));
		}
		return result;
	}

	public static string[] ConvertToString(List<int> index)
	{
		List<string> list = new List<string>();
		for (int i = 0; i < index.Count; i++)
		{
			if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
			{
				switch (index[i])
				{
				case 0:
					list.Add(SpriteText2("W"));
					break;
				case 1:
					list.Add(SpriteText2("S"));
					break;
				case 2:
					list.Add(SpriteText2("A"));
					break;
				case 3:
					list.Add(SpriteText2("D"));
					break;
				case 4:
					list.Add(SpriteText2("Space"));
					break;
				case 5:
					list.Add(SpriteText2("E"));
					break;
				case 6:
					list.Add(SpriteText2("LeftShift"));
					break;
				case 7:
					list.Add(SpriteText2("M"));
					break;
				case 8:
					list.Add(SpriteText2("Tab"));
					break;
				case 9:
					list.Add(SpriteText2("Q"));
					break;
				case 10:
					list.Add(SpriteText2("F1"));
					break;
				case 11:
					list.Add(SpriteText2("F2"));
					break;
				case 12:
					list.Add(SpriteText2("F3"));
					break;
				case 13:
					list.Add(SpriteText2("F4"));
					break;
				case 14:
					list.Add(SpriteText2("Alpha1"));
					break;
				case 15:
					list.Add(SpriteText2("Alpha2"));
					break;
				case 16:
					list.Add(SpriteText2("Alpha3"));
					break;
				case 17:
					list.Add(SpriteText2("Alpha4"));
					break;
				case 18:
					list.Add(SpriteText2("Alpha5"));
					break;
				case 19:
					list.Add(SpriteText2("Alpha6"));
					break;
				case 20:
					list.Add(SpriteText2("Alpha7"));
					break;
				case 21:
					list.Add(SpriteText2("Alpha8"));
					break;
				case 22:
					list.Add(SpriteText2("Alpha9"));
					break;
				case 23:
					list.Add(SpriteText2("Alpha0"));
					break;
				case 24:
					list.Add(SpriteText2("LeftControl"));
					break;
				case 25:
					list.Add(SpriteText2("Escape"));
					break;
				case 26:
					list.Add(SpriteText2("R"));
					break;
				}
			}
			else
			{
				string text = ((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[index[i]]/*cast due to constrained. prefix*/).ToString();
				if (text == "None")
				{
					list.Add("");
				}
				else
				{
					list.Add(SpriteText2(text));
				}
			}
		}
		string[] array = new string[list.Count];
		for (int j = 0; j < list.Count; j++)
		{
			array[j] = list[j];
		}
		return array;
	}

	public static string[] ConvertToString(int index)
	{
		return ConvertToString(new List<int> { index });
	}

	private string SpriteText(string t)
	{
		return "<sprite name=" + t + ">";
	}

	public static string SpriteText2(string t)
	{
		return "<sprite name=" + t + ">";
	}

	public static string[] SpriteTextArray(string[] t)
	{
		List<string> list = new List<string>();
		foreach (string t2 in t)
		{
			list.Add(SpriteText2(t2));
		}
		return list.ToArray();
	}

	public static string[] SpriteTextArray(List<string> t)
	{
		List<string> list = new List<string>();
		foreach (string item in t)
		{
			if (string.IsNullOrEmpty(item))
			{
				list.Add("");
			}
			else
			{
				list.Add(SpriteText2(item));
			}
		}
		return list.ToArray();
	}
}
