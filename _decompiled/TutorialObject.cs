using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

public class TutorialObject : UI
{
	public GameObject ButtonObject;

	public GameObject BlockRay;

	public RectTransform Window;

	public RawImage MyImage;

	private Tutorial Setting;

	private TextMeshProUGUI TextUI;

	private Animator MyAni;

	private VideoPlayer MyVideo;

	public GameObject Effect;

	private int SetNum;

	public void Init(Tutorial Tuto, int num = -1)
	{
		TextUI = GetComponentInChildren<TextMeshProUGUI>();
		MyAni = GetComponent<Animator>();
		MyVideo = GetComponentInChildren<VideoPlayer>();
		Setting = Tuto;
		if (!Tuto.ClickSkip)
		{
			ButtonObject.SetActive(value: false);
			BlockRay.SetActive(value: false);
		}
		else
		{
			base.gameObject.AddComponent<PlayerStop>();
			BlockRay.SetActive(value: true);
		}
		if (Setting.ClearType == TUTORIALCLEARTYPE.OPENSTAT)
		{
			base.gameObject.AddComponent<PlayerStop>();
			ButtonObject.SetActive(value: false);
			BlockRay.SetActive(value: false);
		}
		Out();
	}

	public void Out()
	{
		if (SetNum >= Setting.Contents.Count)
		{
			MyAni.Play("Tutorial_Off");
			return;
		}
		MyAni.Rebind();
		MyAni.Play("Tutorial_On");
		float num = 0f;
		if (GamepadManager.IsPad)
		{
			string format = Setting.Contents[SetNum].Text_I2;
			TextMeshProUGUI textUI = TextUI;
			object[] args = ControlTooltip.SpriteTextArray(Setting.Contents[SetNum].PadKeyText);
			textUI.text = string.Format(format, args);
		}
		else if (Setting.Contents[SetNum].ControlTextIndexList != null && Setting.Contents[SetNum].ControlTextIndexList.Count > 0)
		{
			string format2 = Setting.Contents[SetNum].Text_I2;
			TextMeshProUGUI textUI2 = TextUI;
			object[] args = ControlTooltip.ConvertToString(Setting.Contents[SetNum].ControlTextIndexList);
			textUI2.text = string.Format(format2, args);
		}
		else
		{
			TextUI.text = Setting.Contents[SetNum].Text_I2;
		}
		num = TextUI.preferredHeight;
		if (Setting.Contents[SetNum].UseVideo != null)
		{
			MyAni.Rebind();
			MyAni.Play("Tutorial_VideoOn");
			num += 625f;
			MyVideo.clip = Setting.Contents[SetNum].UseVideo;
			MyVideo.gameObject.SetActive(value: true);
			MyVideo.Play();
			Effect.SetActive(value: true);
		}
		else if (Setting.Contents[SetNum].UseSprite != null)
		{
			num += 625f;
			MyImage.texture = Setting.Contents[SetNum].UseSprite;
			MyVideo.gameObject.SetActive(value: true);
			Effect.SetActive(value: true);
		}
		else
		{
			MyVideo.gameObject.SetActive(value: false);
			Effect.SetActive(value: false);
		}
		Window.sizeDelta = new Vector2(Window.sizeDelta.x, num + 80f);
		SetNum++;
		Canvas.ForceUpdateCanvases();
	}

	public void Update()
	{
		switch (Setting.ClearType)
		{
		case TUTORIALCLEARTYPE.MOVE:
			if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.D) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_DOWN) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_UP) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_DOWN) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_UP) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT))
			{
				Out();
				GamepadManager.IsLayoutMode = false;
			}
			break;
		case TUTORIALCLEARTYPE.INTERECT:
			if (Input.GetKeyDown(KeyCode.E) || Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
			{
				Out();
			}
			break;
		case TUTORIALCLEARTYPE.OPENSTAT:
			if (Input.GetKeyDown(KeyCode.Tab) || Input.GetKeyDown(GamepadManager.XBOX_VIEW_KEY))
			{
				UIManager.CharstatOpen();
				Out();
			}
			break;
		}
		if (Input.GetKeyDown(GamepadManager.XBOX_B_KEY) || Input.GetKeyDown(GamepadManager.XBOX_A_KEY))
		{
			Out();
		}
	}

	private int GetIndex(int num)
	{
		int result = 0;
		if (num == 1)
		{
			result = 0;
		}
		return result;
	}
}
