using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using GameDataEditor;
using I2.Loc;
using UnityEngine;

public static class Misc
{
	public static string ToRoman(int number)
	{
		if (number < 0)
		{
			return string.Empty;
		}
		if (number > 3999)
		{
			return number.ToString();
		}
		if (number < 1)
		{
			return string.Empty;
		}
		if (number >= 1000)
		{
			return "M" + ToRoman(number - 1000);
		}
		if (number >= 900)
		{
			return "CM" + ToRoman(number - 900);
		}
		if (number >= 500)
		{
			return "D" + ToRoman(number - 500);
		}
		if (number >= 400)
		{
			return "CD" + ToRoman(number - 400);
		}
		if (number >= 100)
		{
			return "C" + ToRoman(number - 100);
		}
		if (number >= 90)
		{
			return "XC" + ToRoman(number - 90);
		}
		if (number >= 50)
		{
			return "L" + ToRoman(number - 50);
		}
		if (number >= 40)
		{
			return "XL" + ToRoman(number - 40);
		}
		if (number >= 10)
		{
			return "X" + ToRoman(number - 10);
		}
		if (number >= 9)
		{
			return "IX" + ToRoman(number - 9);
		}
		if (number >= 5)
		{
			return "V" + ToRoman(number - 5);
		}
		if (number >= 4)
		{
			return "IV" + ToRoman(number - 4);
		}
		if (number >= 1)
		{
			return "I" + ToRoman(number - 1);
		}
		return string.Empty;
	}

	public static string SS(string st)
	{
		for (int i = 0; i < PlayData.TSavedata.Party.Count; i++)
		{
			st = st.Replace("&P" + (i + 1), PlayData.TSavedata.Party[i].Name);
		}
		st = st.Replace("&HuzGold", SaveManager.NowData.HuzUnlockGold.ToString());
		return st;
	}

	public static string StringFormat(string st, params object[] args)
	{
		StringBuilder stringBuilder = new StringBuilder(st);
		stringBuilder.AppendFormat(st, args);
		return stringBuilder.ToString();
	}

	public static void StringFormat(ref StringBuilder Builder, string st, params object[] args)
	{
		Builder.AppendFormat(st, args);
	}

	public static Vector3[] GetQuadraticBezierPointsRight(Vector3 startpoint, Vector3 endPoint, float curveRight)
	{
		Vector3 vector = startpoint + (endPoint - startpoint) / 2f + Vector3.right * curveRight;
		Vector3[] array = new Vector3[100];
		int num = 1;
		int num2 = 0;
		for (float num3 = 0f; num3 <= (float)num; num3 += 0.01f)
		{
			Vector3 vector2 = Mathf.Pow(1f - num3, 2f) * startpoint + 2f * (1f - num3) * num3 * vector + num3 * num3 * endPoint;
			try
			{
				array[num2++] = vector2;
			}
			catch
			{
				break;
			}
		}
		return array;
	}

	public static Vector3[] GetQuadraticBezierPointsHeight(Vector3 startpoint, Vector3 endPoint, float curveHeigh)
	{
		Vector3 vector = startpoint + (endPoint - startpoint) / 2f + Vector3.up * curveHeigh;
		Vector3[] array = new Vector3[100];
		int num = 1;
		int num2 = 0;
		for (float num3 = 0f; num3 <= (float)num; num3 += 0.01f)
		{
			Vector3 vector2 = Mathf.Pow(1f - num3, 2f) * startpoint + 2f * (1f - num3) * num3 * vector + num3 * num3 * endPoint;
			try
			{
				array[num2++] = vector2;
			}
			catch
			{
				break;
			}
		}
		return array;
	}

	public static GameObject UIInst(string Path)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate((GameObject)Resources.Load(Path)).GetComponent<PositionSave>().SetPerent();
		gameObject.transform.localRotation = Quaternion.identity;
		return gameObject;
	}

	public static GameObject UIInst(GameObject OB)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(OB).GetComponent<PositionSave>().SetPerent();
		gameObject.transform.localRotation = Quaternion.identity;
		return gameObject;
	}

	public static GameObject UIInst(GameObject OB, Transform Parent)
	{
		GameObject gameObject = UnityEngine.Object.Instantiate(OB);
		UIInit(gameObject, Parent);
		return gameObject;
	}

	public static GameObject UIInstAddressable(string OBPath, Transform Parent, AddressableLoadManager.ManageType MType)
	{
		GameObject gameObject = AddressableLoadManager.Instantiate(OBPath, MType);
		UIInit(gameObject, Parent);
		return gameObject;
	}

	public static GameObject UIInstAddressable(string OBPath, AddressableLoadManager.ManageType MType)
	{
		GameObject gameObject = AddressableLoadManager.Instantiate(OBPath, MType);
		gameObject.transform.SetParent(GameObject.FindWithTag("MainUICanvas").transform);
		gameObject.transform.localRotation = Quaternion.identity;
		UIInit(gameObject);
		return gameObject;
	}

	public static Sprite CreatSprite(Texture2D Texture)
	{
		if (Texture == null)
		{
			Debug.Log("Texture NotFound");
		}
		return Sprite.Create(Texture, new Rect(0f, 0f, Texture.width, Texture.height), new Vector2(0.5f, 0.5f), 100f, 0u, SpriteMeshType.FullRect);
	}

	public static T CopyComponent<T>(T original, GameObject destination) where T : Component
	{
		Type type = original.GetType();
		Component component = destination.AddComponent(type);
		FieldInfo[] fields = type.GetFields();
		foreach (FieldInfo fieldInfo in fields)
		{
			fieldInfo.SetValue(component, fieldInfo.GetValue(original));
		}
		return component as T;
	}

	public static void UIInit(GameObject OB)
	{
		OB.transform.localPosition = Vector3.zero;
		OB.transform.localScale = new Vector3(1f, 1f, 1f);
		OB.transform.localRotation = Quaternion.identity;
	}

	public static void UIInit(GameObject OB, Transform Parent)
	{
		OB.transform.SetParent(Parent);
		UIInit(OB);
	}

	public static bool NullCheck(MonoBehaviour OB)
	{
		if (OB == null || OB.Equals(null))
		{
			return true;
		}
		return false;
	}

	public static bool NullCheck(IGDEData Data)
	{
		if (Data == null || string.IsNullOrEmpty(Data.Key) || Data.Key == "null")
		{
			return true;
		}
		return false;
	}

	public static bool NullCheck(GameObject OB)
	{
		if (OB == null || OB.Equals(null))
		{
			return true;
		}
		return false;
	}

	public static bool NullCheck(this BattleChar bc)
	{
		if (BattleSystem.instance == null)
		{
			return true;
		}
		if (bc == null || bc.Equals(null) || bc.Dummy || bc.IsDead)
		{
			return true;
		}
		return false;
	}

	public static bool NullCheck(this string str)
	{
		if (string.IsNullOrEmpty(str) || str == "null")
		{
			return true;
		}
		return false;
	}

	public static GameObject FindCanvas(Transform transform)
	{
		Transform transform2 = transform;
		while (!(transform2.GetComponent<Canvas>() != null))
		{
			transform2 = transform2.parent;
		}
		return transform2.gameObject;
	}

	public static float NumToPer(float Full, float Num)
	{
		return Num / Full * 100f;
	}

	public static float PerToNum(float Full, float Per)
	{
		if (Per < 0f)
		{
			Per = 0f - Per;
			return 0f - Full * Per / 100f;
		}
		return Full * Per / 100f;
	}

	public static int AntiMinus(int num)
	{
		return (int)AntiMinus((float)num);
	}

	public static float AntiMinus(float num)
	{
		if (num < 0f)
		{
			num = 0f;
		}
		return num;
	}

	public static T GetInstance<T>(Type type)
	{
		return (T)Activator.CreateInstance(type);
	}

	public static Vector3 ColorToVector3(Color color)
	{
		return new Vector3(color.r, color.g, color.b);
	}

	public static Color Vector3ToColor(Vector3 vector)
	{
		return new Color(vector.x, vector.y, vector.z);
	}

	public static string InputColor(string st, string Hexcode)
	{
		return "<color=#" + Hexcode + ">" + st + "</color>";
	}

	public static string InputSize(string st, int Size)
	{
		return "<size=" + Size + ">" + st + "</size>";
	}

	public static string InputLine(int linehight)
	{
		return "<line-height=" + linehight + ">\n</line-height>";
	}

	[Obsolete]
	public static bool RandomPer(int MaxPer, int Per)
	{
		if (UnityEngine.Random.Range(0, MaxPer) < Per)
		{
			return true;
		}
		return false;
	}

	public static int RandomDropToClass(GDERandomDropData RandomData)
	{
		return RandomListPer(new List<int> { RandomData.NoItem, RandomData.Common, RandomData.UnCommon, RandomData.Rare, RandomData.Unique, RandomData.Legendary }) - 1;
	}

	public static int RandomListPer(List<int> PerList)
	{
		int num = 0;
		foreach (int Per in PerList)
		{
			int num2 = Per;
			if (num2 <= 0)
			{
				num2 = 0;
			}
			num += num2;
		}
		int num3 = UnityEngine.Random.Range(0, num);
		if (num > 1)
		{
			int num4 = 0;
			int num5 = 0;
			for (int i = 0; i < PerList.Count; i++)
			{
				if (PerList[i] > 0)
				{
					int num6 = PerList[i];
					if (num6 <= 0)
					{
						num6 = 0;
					}
					num5 += num6;
					if (num3 >= num4 && num3 < num5)
					{
						return i;
					}
					num4 += num6;
				}
			}
		}
		return 0;
	}

	public static string DesChar(string desstring, GDECharacterData character)
	{
		desstring = desstring.Replace("&d", character.name);
		desstring = desstring.Replace("&d1", character.NameAfter1);
		desstring = desstring.Replace("&d2", character.NameAfter2);
		return desstring;
	}

	public static string DesStrings(List<string> Strings)
	{
		string text = "";
		for (int i = 0; i < Strings.Count; i++)
		{
			text += Strings[i];
			if (i != Strings.Count - 1)
			{
				text += "\n";
			}
		}
		return text;
	}

	public static string DesStringsRest(List<string> Strings)
	{
		string text = "<b>";
		for (int i = 0; i < Strings.Count; i++)
		{
			text += Strings[i];
			if (i != Strings.Count - 1)
			{
				text += ". ";
			}
		}
		return text += "</b>";
	}

	public static List<T> Shuffle<T>(List<T> shuffle)
	{
		List<T> list = new List<T>();
		while (shuffle.Count > 0)
		{
			T item = shuffle.Random();
			list.Add(item);
			shuffle.Remove(item);
		}
		return list;
	}

	public static bool IsFemale(string Key)
	{
		if (new GDECharacterData(Key).Gender == 1)
		{
			return true;
		}
		return false;
	}

	public static bool IsOriginPlaybleChar(string key)
	{
		return new List<string>
		{
			GDEItemKeys.Character_Hein,
			GDEItemKeys.Character_Joey,
			GDEItemKeys.Character_Sizz,
			GDEItemKeys.Character_Trisha,
			GDEItemKeys.Character_MissChain,
			GDEItemKeys.Character_Azar,
			GDEItemKeys.Character_Lian,
			GDEItemKeys.Character_Phoenix,
			GDEItemKeys.Character_Priest,
			GDEItemKeys.Character_Prime,
			GDEItemKeys.Character_ShadowPriest,
			GDEItemKeys.Character_SilverStein,
			GDEItemKeys.Character_Queen,
			GDEItemKeys.Character_TW_Red,
			GDEItemKeys.Character_TW_Blue,
			GDEItemKeys.Character_Control,
			GDEItemKeys.Character_Mement,
			GDEItemKeys.Character_Ilya,
			GDEItemKeys.Character_Leryn,
			GDEItemKeys.Character_Momori,
			GDEItemKeys.Character_LucyC
		}.Contains(key);
	}

	public static bool IsStoryFriendShipCharacter(string key)
	{
		return new List<string>
		{
			GDEItemKeys.Character_Hein,
			GDEItemKeys.Character_Joey,
			GDEItemKeys.Character_Sizz,
			GDEItemKeys.Character_Trisha,
			GDEItemKeys.Character_MissChain,
			GDEItemKeys.Character_Lian,
			GDEItemKeys.Character_Phoenix,
			GDEItemKeys.Character_Priest,
			GDEItemKeys.Character_Prime,
			GDEItemKeys.Character_ShadowPriest,
			GDEItemKeys.Character_SilverStein,
			GDEItemKeys.Character_Queen,
			GDEItemKeys.Character_TW_Red,
			GDEItemKeys.Character_TW_Blue,
			GDEItemKeys.Character_Control,
			GDEItemKeys.Character_Mement,
			GDEItemKeys.Character_Ilya,
			GDEItemKeys.Character_Leryn,
			GDEItemKeys.Character_Momori
		}.Contains(key);
	}

	public static bool IsUseableCharacter(string key)
	{
		GDECharacterData gDECharacterData = new GDECharacterData(key);
		if (gDECharacterData.Off)
		{
			return false;
		}
		if (!gDECharacterData.Lock)
		{
			return true;
		}
		if (SaveManager.NowData.unlockList.UnlockCharacter.Contains(key))
		{
			return true;
		}
		return false;
	}

	public static bool IsNecklace(ItemBase item)
	{
		if (item.itemkey == GDEItemKeys.Item_Active_LucysNecklace || item.itemkey == GDEItemKeys.Item_Active_LucysNecklace2 || item.itemkey == GDEItemKeys.Item_Active_LucysNecklace3 || item.itemkey == GDEItemKeys.Item_Active_LucysNecklace4)
		{
			return true;
		}
		return false;
	}

	public static string StatString(Stat stat, PerStat Perstat)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (stat.invincibility)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.invincible);
		}
		if (stat.DMGTaken != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.DMGTaken, stat.DMGTaken.ToString("+0;-#"));
		}
		if (stat.HEALTaken != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.HEALTaken, stat.HEALTaken.ToString("+0;-#"));
		}
		if (stat.Penetration != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Penetration, stat.Penetration.ToString("+0;-#"));
		}
		if (Perstat.Damage != 0)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Damage, Perstat.Damage.ToString("+0;-#"));
		}
		if (stat.atk != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.atk, stat.atk.ToString("+0;-#"));
		}
		if (Perstat.Heal != 0)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Heal, Perstat.Heal.ToString("+0;-#"));
		}
		if (stat.reg != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.reg, stat.reg.ToString("+0;-#"));
		}
		if (Perstat.MaxHP != 0)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.MaxHPPer, Perstat.MaxHP.ToString("+0;-#"));
		}
		if (stat.maxhp != 0)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.maxhp, stat.maxhp.ToString("+0;-#"));
		}
		if (stat.def != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.def, stat.def.ToString("+0;-#"));
		}
		if (stat.MPR != 0)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.PlusMP, stat.MPR.ToString("+0;-#"));
		}
		if (stat.cri != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Cri, stat.cri.ToString("+0;-#"));
		}
		if (stat.PlusCriDmg != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.CriDMG, stat.PlusCriDmg.ToString("+0;-#"));
		}
		if (stat.CRIGetDMG != 0)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.PlusGetCri, stat.CRIGetDMG.ToString("+0;-#"));
		}
		if (stat.PlusCriHeal != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.CriHeal, stat.PlusCriHeal.ToString("+0;-#"));
		}
		if (stat.dod != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.dod, stat.dod.ToString("+0;-#"));
		}
		if (stat.hit != 0f)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Hit, stat.hit.ToString("+0;-#"));
		}
		if (stat.spd != 0)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Spd, stat.spd.ToString("+0;-#"));
		}
		if (stat.crihit != 0)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.CriHit, stat.crihit.ToString("+0;-#"));
		}
		if (stat.RES_CC != 0f && stat.RES_CC == stat.RES_DOT && stat.RES_CC == stat.RES_DEBUFF)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Allres, stat.RES_CC.ToString("+0;-#"));
		}
		else
		{
			if (stat.RES_CC != 0f)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Res_CC, stat.RES_CC.ToString("+0;-#"));
			}
			if (stat.RES_DOT != 0f)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Res_DOT, stat.RES_DOT.ToString("+0;-#"));
			}
			if (stat.RES_DEBUFF != 0f)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Res_DEBUFF, stat.RES_DEBUFF.ToString("+0;-#"));
			}
		}
		if (stat.HIT_CC != 0f && stat.HIT_CC == stat.HIT_DOT && stat.HIT_CC == stat.HIT_DEBUFF)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Allhit, stat.HIT_CC.ToString("+0;-#"));
		}
		else
		{
			if (stat.HIT_CC != 0f)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Hit_CC, stat.HIT_CC.ToString("+0;-#"));
			}
			if (stat.HIT_DOT != 0f)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Hit_DOT, stat.HIT_DOT.ToString("+0;-#"));
			}
			if (stat.HIT_DEBUFF != 0f)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Hit_DEBUFF, stat.HIT_DEBUFF.ToString("+0;-#"));
			}
		}
		if (stat.DeadImmune != 0)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.DeadImmune, stat.DeadImmune.ToString("+0;-#"));
		}
		if (stat.PerfectShield)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.PerfectShield);
		}
		if (stat.Strength)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Strength);
		}
		if (stat.Weak)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.Weak);
		}
		if (stat.HitMaximum)
		{
			stringBuilder.Append("\n");
			stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.HitMaximum);
		}
		if (stat.AggroPer != 0)
		{
			if (stat.AggroPer > 0 && stat.AggroPer <= 33)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.AggroPlus_Low);
			}
			else if (stat.AggroPer > 0 && stat.AggroPer <= 66)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.AggroPlus_Mid);
			}
			else if (stat.AggroPer > 0 && stat.AggroPer <= 100)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.AggroPlus_High);
			}
			if (stat.AggroPer < 0 && stat.AggroPer >= -33)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.AggroMinus_Low);
			}
			else if (stat.AggroPer < 0 && stat.AggroPer >= -66)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.AggroMinus_Mid);
			}
			else if (stat.AggroPer < 0 && stat.AggroPer >= -100)
			{
				stringBuilder.Append("\n");
				stringBuilder.AppendFormat(ScriptLocalization.System_StatDesc.AggroMinus_High);
			}
		}
		return stringBuilder.ToString();
	}

	public static Vector2 ChildsSizeHeight(GameObject GObject, int Space)
	{
		List<LayoutSize> list = GObject.transform.GetComponentsInChildren<LayoutSize>().ToList();
		Vector2 result = default(Vector2);
		foreach (LayoutSize item in list)
		{
			if (result.x < item.GetComponent<RectTransform>().sizeDelta.x)
			{
				result.x = item.GetComponent<RectTransform>().sizeDelta.x;
			}
			result.y += item.GetComponent<RectTransform>().sizeDelta.y + (float)Space;
		}
		return result;
	}

	public static float GetAngle(Vector3 vStart, Vector3 vEnd)
	{
		Vector3 vector = vEnd - vStart;
		return Mathf.Atan2(vector.y, vector.x) * 57.29578f;
	}

	public static Color HexColor(string hexstring)
	{
		Color color = default(Color);
		ColorUtility.TryParseHtmlString("#" + hexstring, out color);
		return color;
	}

	public static void ScreenDetect(RectTransform rectt)
	{
		Canvas.ForceUpdateCanvases();
		_ = rectt.parent;
		_ = rectt.anchoredPosition;
		_ = rectt.rect;
		SetAnchors(rectt, Vector2.zero, Vector2.zero, Vector2.zero);
		if (rectt.anchoredPosition.x <= 0f)
		{
			rectt.localPosition = new Vector3(rectt.localPosition.x + (0f - rectt.anchoredPosition.x), rectt.localPosition.y);
		}
		if (rectt.anchoredPosition.y <= 0f)
		{
			rectt.localPosition = new Vector3(rectt.localPosition.x, rectt.localPosition.y + (0f - rectt.anchoredPosition.y));
		}
		SetAnchors(rectt, new Vector2(1f, 1f), new Vector2(1f, 1f), new Vector2(1f, 1f));
		if (rectt.anchoredPosition.x >= 0f)
		{
			rectt.localPosition -= new Vector3(rectt.anchoredPosition.x, 0f);
		}
		if (rectt.anchoredPosition.y >= 0f)
		{
			rectt.localPosition -= new Vector3(0f, rectt.anchoredPosition.y);
		}
	}

	public static bool ScreenDetectcheck(RectTransform rectt)
	{
		if (UIManager.inst == null)
		{
			return true;
		}
		Transform parent = rectt.parent;
		rectt.SetParent(UIManager.inst.MainCanvas.transform);
		_ = rectt.anchoredPosition;
		_ = rectt.rect;
		bool result = false;
		SetAnchors(rectt, Vector2.zero, Vector2.zero, Vector2.zero);
		Canvas.ForceUpdateCanvases();
		if (rectt.anchoredPosition.x >= UIManager.inst.MainCanvas.GetComponent<RectTransform>().rect.width / 2f)
		{
			result = true;
		}
		rectt.SetParent(parent);
		return result;
	}

	public static void SetAnchors(RectTransform This, Vector2 AnchorMin, Vector2 AnchorMax, Vector2 Pivot)
	{
		Vector3 position = This.position;
		This.anchorMax = AnchorMax;
		This.anchorMin = AnchorMin;
		This.position = position;
		SetPivot(This, Pivot);
	}

	public static void SetPivot(RectTransform rectTransform, Vector2 pivot)
	{
		if (!(rectTransform == null))
		{
			Vector2 size = rectTransform.rect.size;
			Vector2 vector = rectTransform.pivot - pivot;
			Vector3 vector2 = new Vector3(vector.x * size.x, vector.y * size.y);
			rectTransform.pivot = pivot;
			rectTransform.localPosition -= vector2;
		}
	}

	public static IEnumerator Co_DelayUpdate(Action action)
	{
		yield return null;
		action?.Invoke();
	}

	public static IEnumerator Co_DelaySeconds(Action action, float seconds)
	{
		yield return new WaitForSeconds(seconds);
		action?.Invoke();
	}
}
