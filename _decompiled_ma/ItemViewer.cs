using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemViewer : MonoBehaviour
{
	public Image Icon;

	public Text desc;

	public ItemBase NowItem;

	public List<ItemBase> Items = new List<ItemBase>();

	public int Index;

	private void Start()
	{
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.RightArrow))
		{
			Index++;
		}
		if (Input.GetKeyDown(KeyCode.LeftArrow))
		{
			Index--;
		}
		if (Index <= 0)
		{
			Index = 0;
		}
		if (Index > Items.Count)
		{
			Index = Items.Count;
		}
		ItemChange(Items[Index]);
	}

	public void ItemChange(ItemBase item)
	{
		Icon.sprite = item.GetSprite;
		desc.text = item.ToolTip();
	}
}
