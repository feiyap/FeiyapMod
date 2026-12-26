using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class StoreSellUI : MonoBehaviour, IDropHandler, IEventSystemHandler
{
	public GameObject ItemSellGold;

	public Text SellText;

	public void OnDrop(PointerEventData eventData)
	{
		if (ItemObject.itemBeingDragged != null && ItemObject.itemBeingDragged.DragItemData != null)
		{
			PlayData.Gold += ItemObject.itemBeingDragged.DragItemData.Item.Price() / 2;
			ItemObject.itemBeingDragged.DragItemData.Item.StackCount--;
			if (ItemObject.itemBeingDragged.DragItemData.Item.StackCount <= 0)
			{
				Object.Destroy(ItemObject.itemBeingDragged.DragObject);
				ItemObject.itemBeingDragged = null;
			}
			ItemSellGold.SetActive(value: false);
		}
	}

	private void Start()
	{
	}

	private void Update()
	{
		if (ItemObject.itemBeingDragged != null && ItemObject.itemBeingDragged.DragItemData != null)
		{
			ItemSellGold.SetActive(value: true);
		}
		else
		{
			ItemSellGold.SetActive(value: false);
		}
	}
}
