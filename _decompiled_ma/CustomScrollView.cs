using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class CustomScrollView : MonoBehaviour
{
	public ScrollRect Main;

	private bool KeyDelay;

	private float Delay;

	public float YOffset;

	private void Update()
	{
		if (SaveManager.NowData.GameOptions.PlayerMainKey == null || SaveManager.NowData.GameOptions.PlayerMainKey.Count == 0)
		{
			if (Input.GetKeyDown(KeyCode.DownArrow) || Input.GetKeyDown(KeyCode.S))
			{
				if (Main.verticalScrollbar.value <= 0.02f)
				{
					return;
				}
				KeyDelay = true;
				Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y + YOffset), 0.1f);
			}
			else if (Input.GetKeyDown(KeyCode.UpArrow) || Input.GetKeyDown(KeyCode.W))
			{
				if (Main.verticalScrollbar.value >= 0.98f)
				{
					return;
				}
				KeyDelay = true;
				Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y - YOffset), 0.1f);
			}
			if (Input.GetKeyUp(KeyCode.DownArrow) || Input.GetKeyUp(KeyCode.S) || Input.GetKeyUp(KeyCode.UpArrow) || Input.GetKeyUp(KeyCode.W))
			{
				KeyDelay = false;
				Delay = 0f;
			}
			if (KeyDelay)
			{
				Delay += Time.deltaTime;
			}
			if (Delay >= 0.5f)
			{
				if (Input.GetKey(KeyCode.DownArrow) || Input.GetKey(KeyCode.S))
				{
					if (Main.verticalScrollbar.value <= 0.02f)
					{
						return;
					}
					Delay = 0.45f;
					Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y + YOffset), 0.1f);
				}
				if (Input.GetKey(KeyCode.UpArrow) || Input.GetKey(KeyCode.W))
				{
					if (Main.verticalScrollbar.value >= 0.98f)
					{
						return;
					}
					Delay = 0.45f;
					Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y - YOffset), 0.1f);
				}
			}
		}
		else
		{
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[1]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[1]))
			{
				if (Main.verticalScrollbar.value <= 0.02f)
				{
					return;
				}
				KeyDelay = true;
				Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y + YOffset), 0.1f);
			}
			else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[0]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[0]))
			{
				if (Main.verticalScrollbar.value >= 0.98f)
				{
					return;
				}
				KeyDelay = true;
				Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y - YOffset), 0.1f);
			}
			if (Input.GetKeyUp((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[1]) || Input.GetKeyUp((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[1]) || Input.GetKeyUp((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[0]) || Input.GetKeyUp((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[0]))
			{
				KeyDelay = false;
				Delay = 0f;
			}
			if (KeyDelay)
			{
				Delay += Time.deltaTime;
			}
			if (Delay >= 0.5f)
			{
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[1]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[1]))
				{
					if (Main.verticalScrollbar.value <= 0.02f)
					{
						return;
					}
					Delay = 0.45f;
					Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y + YOffset), 0.1f);
				}
				if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[0]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[0]))
				{
					if (Main.verticalScrollbar.value >= 0.98f)
					{
						return;
					}
					Delay = 0.45f;
					Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y - YOffset), 0.1f);
				}
			}
		}
		if (GamepadManager.XBOX_Y_ARROW == -1f)
		{
			if (Main.verticalScrollbar.value <= 0.02f)
			{
				return;
			}
			KeyDelay = true;
			Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y + YOffset), 0.1f);
		}
		else if (GamepadManager.XBOX_Y_ARROW == 1f)
		{
			if (Main.verticalScrollbar.value >= 0.98f)
			{
				return;
			}
			KeyDelay = true;
			Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y - YOffset), 0.1f);
		}
		if (GamepadManager.XBOX_Y_ARROW == -1f || GamepadManager.XBOX_Y_ARROW == 1f)
		{
			KeyDelay = false;
			Delay = 0f;
		}
		if (KeyDelay)
		{
			Delay += Time.deltaTime;
		}
		if (!(Delay >= 0.5f))
		{
			return;
		}
		if (GamepadManager.XBOX_Y_ARROW == -1f)
		{
			if (Main.verticalScrollbar.value <= 0.02f)
			{
				return;
			}
			Delay = 0.45f;
			Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y + YOffset), 0.1f);
		}
		if (GamepadManager.XBOX_Y_ARROW == 1f && !(Main.verticalScrollbar.value >= 0.98f))
		{
			Delay = 0.45f;
			Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y - YOffset), 0.1f);
		}
	}
}
