using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class Record_Community : UI
{
	public ScrollRect Main;

	public Scrollbar TWScroll;

	public Scrollbar DCScroll;

	public List<GameObject> ObjList = new List<GameObject>();

	public Transform Align;

	private int PageIndex;

	private List<GameObject> ImageList = new List<GameObject>();

	public List<GameObject> FlipBtn;

	public RecordWindow RW;

	private bool KeyDelay;

	private float Delay;

	public float YOffset;

	private new void Start()
	{
		Init();
	}

	public void Init()
	{
		if (ObjList.Count <= 0)
		{
			return;
		}
		for (int i = 0; i < ObjList.Count; i++)
		{
			GameObject item = Object.Instantiate(ObjList[i], Align);
			ImageList.Add(item);
		}
		foreach (GameObject image in ImageList)
		{
			image.SetActive(value: false);
		}
		ImageList[0].SetActive(value: true);
		if (ImageList[0].name.Contains("DC"))
		{
			SetScroll(DCScroll);
		}
		else if (ImageList[0].name.Contains("TW"))
		{
			SetScroll(TWScroll);
		}
		if (ObjList.Count > 1)
		{
			foreach (GameObject item2 in FlipBtn)
			{
				item2.SetActive(value: true);
			}
		}
		else
		{
			foreach (GameObject item3 in FlipBtn)
			{
				item3.SetActive(value: false);
			}
		}
		FlipBtn[0].SetActive(value: false);
	}

	private void SetScroll(Scrollbar now)
	{
		Main.verticalScrollbar = now;
		TWScroll.gameObject.SetActive(value: false);
		DCScroll.gameObject.SetActive(value: false);
		now.gameObject.SetActive(value: true);
	}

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
			if (Input.GetKeyDown(KeyCode.LeftArrow) || Input.GetKeyDown(KeyCode.A))
			{
				PageFlipLeft();
			}
			else if (Input.GetKeyDown(KeyCode.RightArrow) || Input.GetKeyDown(KeyCode.D))
			{
				PageFlipRight();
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
			if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[2]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[2]))
			{
				PageFlipLeft();
			}
			else if (Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerMainKey[3]) || Input.GetKeyDown((KeyCode)SaveManager.NowData.GameOptions.PlayerSubKey[3]))
			{
				PageFlipRight();
			}
		}
		if (!GamepadManager.IsPad)
		{
			return;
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
		if (!GamepadManager.PadDelay)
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
			if (GamepadManager.XBOX_Y_ARROW == -1f)
			{
				if (Main.verticalScrollbar.value <= 0.02f)
				{
					return;
				}
				Delay = 0.45f;
				Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y + YOffset), 0.1f);
			}
			if (GamepadManager.XBOX_Y_ARROW == 1f)
			{
				if (Main.verticalScrollbar.value >= 0.98f)
				{
					return;
				}
				Delay = 0.45f;
				Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y - YOffset), 0.1f);
			}
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_LEFT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_LEFT))
		{
			PageFlipLeft();
		}
		if (GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_ARROW_RIGHT) || GamepadManager.GetAxisDown(GamepadManager.AxisKeyCode.XBOX_LSTICK_RIGHT))
		{
			PageFlipRight();
		}
	}

	public void MoveScroll(bool up)
	{
		if (up)
		{
			if (!(Main.verticalScrollbar.value >= 0.98f))
			{
				KeyDelay = true;
				Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y - YOffset), 0.1f);
			}
		}
		else if (!(Main.verticalScrollbar.value <= 0.02f))
		{
			KeyDelay = true;
			Main.content.DOAnchorPos(new Vector2(0f, Main.content.anchoredPosition.y + YOffset), 0.1f);
		}
	}

	public void PageFlipLeft()
	{
		PageIndex--;
		if (PageIndex < 0)
		{
			PageIndex = 0;
			return;
		}
		if (PageIndex == 0)
		{
			FlipBtn[0].SetActive(value: false);
		}
		else
		{
			FlipBtn[0].SetActive(value: true);
			FlipBtn[1].SetActive(value: true);
		}
		foreach (GameObject image in ImageList)
		{
			image.SetActive(value: false);
		}
		Main.verticalScrollbar.value = 1f;
		ImageList[PageIndex].GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
		ImageList[PageIndex].SetActive(value: true);
		ImageList[PageIndex].GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.5f);
		if (ImageList[PageIndex].name.Contains("DC"))
		{
			SetScroll(DCScroll);
		}
		else if (ImageList[PageIndex].name.Contains("TW"))
		{
			SetScroll(TWScroll);
		}
	}

	public void PageFlipRight()
	{
		PageIndex++;
		if (PageIndex > ImageList.Count - 1)
		{
			PageIndex = ImageList.Count - 1;
			return;
		}
		if (PageIndex == ImageList.Count - 1)
		{
			FlipBtn[1].SetActive(value: false);
		}
		else
		{
			FlipBtn[0].SetActive(value: true);
			FlipBtn[1].SetActive(value: true);
		}
		foreach (GameObject image in ImageList)
		{
			image.SetActive(value: false);
		}
		Main.verticalScrollbar.value = 1f;
		ImageList[PageIndex].GetComponent<Image>().color = new Color(1f, 1f, 1f, 0f);
		ImageList[PageIndex].SetActive(value: true);
		ImageList[PageIndex].GetComponent<Image>().DOColor(new Color(1f, 1f, 1f, 1f), 0.5f);
		if (ImageList[PageIndex].name.Contains("DC"))
		{
			SetScroll(DCScroll);
		}
		else if (ImageList[PageIndex].name.Contains("TW"))
		{
			SetScroll(TWScroll);
		}
	}

	public override void Delete()
	{
		if (GamepadManager.IsPad)
		{
			GamepadManager.LayoutStop = false;
			RW._IsOnPlaybtn = false;
			GamepadManager.IsLayoutMode = true;
		}
		RW.TimelineTr.SetActive(SaveManager.NowData.RecordTimelineOn);
		RW.IsRecordOn = false;
		Object.Destroy(base.gameObject);
	}
}
