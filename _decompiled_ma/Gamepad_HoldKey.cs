using System.Collections;
using DG.Tweening;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Gamepad_HoldKey : MonoBehaviour
{
	public enum EKey
	{
		A = 330,
		B,
		X,
		Y
	}

	public EKey Key;

	private bool KeyDelay;

	private float Delay;

	private float HoldValue;

	private bool Punch;

	private bool Punch_GetKeyDown;

	public Image MyImage;

	public TextMeshProUGUI KeyText;

	public bool Disable;

	private void Update()
	{
		KeyText.text = KeyString(Key);
		if (Disable)
		{
			HoldValue = 0f;
			MyImage.fillAmount = 0f;
			return;
		}
		if (Input.GetKeyDown((KeyCode)Key))
		{
			KeyDelay = true;
		}
		if (Input.GetKeyUp((KeyCode)Key))
		{
			KeyDelay = false;
			Delay = 0f;
			HoldValue = 0f;
			Punch = false;
			Punch_GetKeyDown = false;
		}
		if (KeyDelay && Input.GetKey((KeyCode)Key))
		{
			HoldValue += Time.deltaTime;
		}
		MyImage.fillAmount = HoldValue;
	}

	public bool GetHoldKeyDown()
	{
		if (HoldValue >= 1f && !Punch_GetKeyDown)
		{
			Punch_GetKeyDown = true;
			HoldValue = 0f;
			base.transform.DOPunchScale(new Vector3(0.1f, 0.1f, 0.1f), 0.2f, 1, 0f).OnComplete(delegate
			{
				Punch_GetKeyDown = false;
			});
			return true;
		}
		return false;
	}

	private IEnumerator Co_DelaySetup()
	{
		yield return null;
		Punch_GetKeyDown = false;
	}

	private string KeyString(EKey key)
	{
		string t = "";
		if (key == EKey.A)
		{
			t = "XBOX_A_KEY";
		}
		if (key == EKey.B)
		{
			t = "XBOX_B_KEY";
		}
		if (key == EKey.X)
		{
			t = "XBOX_X_KEY";
		}
		if (key == EKey.Y)
		{
			t = "XBOX_Y_KEY";
		}
		return ControlTooltip.SpriteText2(t);
	}
}
