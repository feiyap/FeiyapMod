using System;
using System.Collections;
using System.Globalization;
using DarkTonic.MasterAudio;
using I2.Loc;
using TMPro;
using UnityEngine;

public class StoryGlitchCodeV2 : MonoBehaviour
{
	public TextMeshProUGUI MainText;

	private int TextIndex;

	private string MaxText;

	public Animator Fade;

	private string StringFirst;

	private string String1;

	private string String2;

	private string Recorver;

	private string FileName;

	private string Finish;

	private string Finish2;

	private void Start()
	{
		string text = "[&1]Ark System Version 14.12\n\n";
		string @string = ScriptLocalization.StoryGlitch.String1;
		string string2 = ScriptLocalization.StoryGlitch.String2;
		string string3 = ScriptLocalization.StoryGlitch.String3;
		string text2 = "ArkEngine/World_New/ChronoArk/SkillData/Default_Attack";
		string string4 = ScriptLocalization.StoryGlitch.String4;
		string string5 = ScriptLocalization.StoryGlitch.String5;
		MasterAudio.PauseEverything();
		MaxText = "";
		MaxText = MaxText + text + @string + text2 + "\n\n" + string2 + "\n\n";
		float num = 0f;
		while (num < 100f)
		{
			num += 2.5f;
			if (num >= 100f)
			{
				num = 100f;
			}
			MaxText = MaxText + "[long0]" + text2 + " " + string3 + (int)num + "%\n[t0.025]";
		}
		MaxText = MaxText + string4 + "\n" + string5 + "[t2]";
		StartCoroutine(Print());
	}

	private void Update()
	{
		if (MainText.isTextOverflowing)
		{
			MainText.alignment = TextAlignmentOptions.BottomLeft;
		}
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = true;
		}
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.ActWindow.On = false;
		}
	}

	public IEnumerator Print()
	{
		MainText.text = "";
		Fade.Play("StoryGlitchBlack");
		yield return new WaitForSecondsRealtime(1f);
		WaitForFixedUpdate waitForFixedUpdate = new WaitForFixedUpdate();
		TextIndex = 0;
		float Next = Time.time;
		float delay = 0.015f;
		float Delaytime = delay;
		bool DelayTimeUse = false;
		bool lend = false;
		float DelayTimeChange = 0f;
		while (MaxText != MainText.text && TextIndex != -1)
		{
			if (Time.time >= Next)
			{
				bool flag = false;
				bool flag2;
				do
				{
					flag2 = true;
					if (MaxText.IndexOf('[', TextIndex) != TextIndex || MaxText.IndexOf(']', TextIndex) == -1)
					{
						continue;
					}
					string[] separator = new string[2] { "[", "]" };
					string text = MaxText;
					if (TextIndex != 0)
					{
						text = MaxText.Replace(MaxText.Remove(TextIndex), "");
					}
					string text2 = text.Split(separator, 4, StringSplitOptions.None)[1];
					if (text2[0] == 't')
					{
						char[] separator2 = new char[2] { 't', ']' };
						string[] array = text2.Split(separator2, 3);
						Delaytime = float.Parse(array[1], CultureInfo.InvariantCulture);
						flag = true;
					}
					if (text2.Contains("long"))
					{
						string[] separator3 = new string[2] { "long", "]" };
						string[] array2 = text2.Split(separator3, 3, StringSplitOptions.None);
						DelayTimeUse = true;
						DelayTimeChange = float.Parse(array2[1], CultureInfo.InvariantCulture);
						if (DelayTimeChange == 0f)
						{
							lend = true;
						}
					}
					if (text2.Contains("lend"))
					{
						string[] separator4 = new string[2] { "lend", "]" };
						text2.Split(separator4, 3, StringSplitOptions.None);
						DelayTimeUse = false;
					}
					if (text2.Contains("next"))
					{
						string[] separator5 = new string[2] { "next", "]" };
						text2.Split(separator5, 3, StringSplitOptions.None);
						Fade.Play("FirstEnding_FadeOut");
					}
					if (text2.Contains("&1"))
					{
						string[] separator6 = new string[2] { "&1", "]" };
						text2.Split(separator6, 3, StringSplitOptions.None);
						MasterAudio.PlaySound("EndingText_Apply");
					}
					if (text2.Contains("&2"))
					{
						string[] separator7 = new string[2] { "&2", "]" };
						text2.Split(separator7, 3, StringSplitOptions.None);
						MasterAudio.PlaySound("EndingText_Alert");
					}
					int num = MaxText.IndexOf(']', TextIndex);
					MaxText = MaxText.Remove(TextIndex, num - TextIndex + 1);
					flag2 = false;
				}
				while (!flag2);
				if (!flag)
				{
					Delaytime = ((!DelayTimeUse) ? delay : DelayTimeChange);
				}
				Next = ((lend || TextIndex < 1 || MaxText[TextIndex] != '\n') ? (Next + Delaytime) : (Next + 0.5f));
				while (!(Time.time >= Next))
				{
					yield return waitForFixedUpdate;
				}
				if (MaxText.Length < TextIndex + 1 || TextIndex == -1)
				{
					break;
				}
				MainText.text = MainText.text.Insert(TextIndex, MaxText[TextIndex].ToString());
				if (MaxText[TextIndex].ToString() != " " && MaxText[TextIndex].ToString() != "\n")
				{
					MasterAudio.PlaySound("EndingText_Text");
				}
				TextIndex++;
			}
			else
			{
				yield return waitForFixedUpdate;
			}
		}
		yield return new WaitForSecondsRealtime(0.2f);
		UIManager.inst.UIcameraAni.Play("UI_VoiceRecordEnd");
		yield return new WaitForSecondsRealtime(0.1f);
		MasterAudio.UnpauseEverything();
		GamepadManager.LayoutStop = false;
		UnityEngine.Object.Destroy(base.gameObject);
	}

	private void OnDestroy()
	{
		if (BattleSystem.instance != null)
		{
			BattleSystem.instance.ActWindow.On = true;
		}
	}
}
