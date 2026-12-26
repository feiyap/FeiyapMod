using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class PadScrollView : MonoBehaviour
{
	private int MinScroll;

	private int MaxScroll = 13;

	[Tooltip("한 화면에 보이는 세로 갯수")]
	public int MaxCount;

	private int Padding;

	private int PadIndex;

	public ScrollRect Main;

	public List<object> MainList;

	public GameObject SizePrefab;

	public bool Horizontal;

	public int HorizonCount;

	public bool OnlyHorizontal;

	[Tooltip("SizePrefab을 안쓰고 따로 수치로 계산할때 사용")]
	public float X;

	[Tooltip("SizePrefab을 안쓰고 따로 수치로 계산할때 사용")]
	public float Y;

	public void SetPadIndex(int index, bool horizontal)
	{
		PadIndex = index;
		if (horizontal)
		{
			ChangeScrollXMinMax();
		}
		else
		{
			ChangeScrollYMinMax();
		}
	}

	private void Update()
	{
		if (GamepadManager.IsLayoutMode)
		{
			if (Horizontal)
			{
				PadIndex = GamepadManager.GetTargetIndex() / HorizonCount;
			}
			else
			{
				PadIndex = GamepadManager.GetTargetIndex();
			}
			if (OnlyHorizontal)
			{
				ChangeScrollXMinMax();
			}
			else
			{
				ChangeScrollYMinMax();
			}
		}
		if ((bool)SizePrefab)
		{
			X = SizePrefab.GetComponent<RectTransform>().sizeDelta.x;
			Y = SizePrefab.GetComponent<RectTransform>().sizeDelta.y;
		}
	}

	private void ChangeScrollYMinMax()
	{
		Padding = MaxScroll - MinScroll;
		if (PadIndex == 0)
		{
			MaxScroll = MaxCount;
			MinScroll = 0;
			Main.verticalScrollbar.value = 1f;
		}
		else
		{
			if (MainList == null)
			{
				return;
			}
			if (PadIndex == MainList.Count - 1)
			{
				MaxScroll = MainList.Count - 1;
				MinScroll = MaxScroll - MaxCount;
				Main.verticalScrollbar.value = 0f;
			}
			else if (PadIndex <= MinScroll)
			{
				MinScroll--;
				MaxScroll--;
				if (MinScroll < 0)
				{
					MinScroll = 0;
				}
				if (MaxScroll < MaxCount)
				{
					MaxScroll = MaxCount;
				}
				float y = Main.content.localPosition.y;
				Main.content.anchoredPosition = new Vector2(0f, y - Y);
			}
			else if (PadIndex >= MaxScroll)
			{
				MinScroll++;
				MaxScroll++;
				if (MaxScroll >= MainList.Count - 1)
				{
					MaxScroll = MainList.Count - 1;
				}
				if (MinScroll >= MaxScroll - MaxCount)
				{
					MinScroll = MaxScroll - MaxCount;
				}
				float y2 = Main.content.localPosition.y;
				Main.content.anchoredPosition = new Vector2(0f, y2 + Y);
			}
		}
	}

	private void ChangeScrollXMinMax()
	{
		Padding = MaxScroll - MinScroll;
		if (PadIndex == 0)
		{
			MaxScroll = MaxCount;
			MinScroll = 0;
			Main.horizontalScrollbar.value = 0f;
		}
		else
		{
			if (MainList == null)
			{
				return;
			}
			if (PadIndex == MainList.Count - 1)
			{
				MaxScroll = MainList.Count - 1;
				MinScroll = MaxScroll - MaxCount;
				Main.horizontalScrollbar.value = 1f;
			}
			else if (PadIndex <= MinScroll)
			{
				MinScroll--;
				MaxScroll--;
				if (MinScroll < 0)
				{
					MinScroll = 0;
				}
				if (MaxScroll < MaxCount)
				{
					MaxScroll = MaxCount;
				}
				float x = Main.content.anchoredPosition.x;
				Main.content.anchoredPosition = new Vector2(x + X, 0f);
			}
			else if (PadIndex >= MaxScroll)
			{
				MinScroll++;
				MaxScroll++;
				if (MaxScroll >= MainList.Count - 1)
				{
					MaxScroll = MainList.Count - 1;
				}
				if (MinScroll >= MaxScroll - MaxCount)
				{
					MinScroll = MaxScroll - MaxCount;
				}
				float x2 = Main.content.anchoredPosition.x;
				Main.content.anchoredPosition = new Vector2(x2 - X, 0f);
			}
		}
	}
}
