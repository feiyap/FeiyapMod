using GameDataEditor;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FriendShipVendingObj : MonoBehaviour
{
	public Image ItemIcon;

	public TextMeshProUGUI ItemName;

	public GameObject ItemPriceObj;

	public GameObject ButtonLight;

	public GDEItem_FriendshipData MyItem;

	public GameObject SoldOutObj;

	public bool IsSoldOut;

	public Transform Window;

	public GameObject OverLine;

	public FriendShipVendingUI Main;

	public int Index;

	public void Init(GDEItem_FriendshipData item)
	{
		MyItem = item;
		AddressableLoadManager.LoadAsyncAction(item.Icon_Path, AddressableLoadManager.ManageType.Stage, ItemIcon);
		ItemName.text = item.name;
		Exit();
	}

	private void Update()
	{
		SoldOutObj.SetActive(IsSoldOut);
		ItemIcon.gameObject.SetActive(!IsSoldOut);
		ItemName.gameObject.SetActive(!IsSoldOut);
		ItemPriceObj.SetActive(!IsSoldOut);
		if (Main.ItemIndex == Index)
		{
			Enter();
		}
		if (IsSoldOut)
		{
			OverLine.SetActive(value: false);
			Window.localScale = Vector3.one;
		}
	}

	public void Enter()
	{
		if (!IsSoldOut)
		{
			OverLine.SetActive(value: true);
			Window.localScale = new Vector3(1.1f, 1.1f, 1.1f);
		}
	}

	public void Exit()
	{
		if (!IsSoldOut)
		{
			OverLine.SetActive(value: false);
			Window.localScale = Vector3.one;
		}
	}

	public void Click()
	{
		if (IsSoldOut)
		{
			return;
		}
		foreach (FriendShipVendingObj obj in Main.ObjList)
		{
			obj.Exit();
		}
		Main.ItemIndex = Index;
		Main.Play();
	}
}
