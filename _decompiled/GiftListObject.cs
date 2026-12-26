using GameDataEditor;
using TMPro;
using UnityEngine;

public class GiftListObject : MonoBehaviour
{
	public TextMeshProUGUI Name;

	public TextMeshProUGUI Num;

	public TextMeshProUGUI Count;

	public int Index;

	private int ItemCount;

	[HideInInspector]
	public SelectGiftUI MainUI;

	public GDEItem_FriendshipData MyItem;

	private FriendShipItem FItem;

	private bool IsFound;

	private void Select()
	{
		MainUI.SelectGift(MyItem, Index, ItemCount, IsFound);
	}

	public void Init(GDEItem_FriendshipData item)
	{
		MyItem = item;
		foreach (FriendShipItem friendShipItem in SaveManager.NowData.FriendShipItems)
		{
			if (friendShipItem.Key == MyItem.Key)
			{
				FItem = friendShipItem;
				TextMeshProUGUI count = Count;
				int stack = friendShipItem.Stack;
				count.text = stack.ToString();
				ItemCount = friendShipItem.Stack;
				IsFound = true;
				break;
			}
		}
		if (SaveManager.savemanager._DebugMode)
		{
			IsFound = true;
		}
		Num.text = Index.ToString();
		if (IsFound)
		{
			Name.text = item.name;
			SetTextColor("FFFFFF");
		}
		else
		{
			Name.text = "???";
			SetTextColor("4B4B4B");
		}
	}

	private void SetTextColor(string code)
	{
		Name.color = Misc.HexColor(code);
		Num.color = Misc.HexColor(code);
		Count.color = Misc.HexColor(code);
	}

	public void MouseUP()
	{
		Select();
	}

	public void Click()
	{
		Select();
		if (IsFound && (SaveManager.savemanager._DebugMode || FItem.Stack > 0))
		{
			MainUI.SetGift();
		}
	}
}
