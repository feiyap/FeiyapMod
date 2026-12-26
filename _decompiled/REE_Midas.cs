using GameDataEditor;
using UnityEngine;
using UnityEngine.UI;

public class REE_Midas : MonoBehaviour
{
	public InventoryManager MainInven;

	public Button ApplyBtn;

	private void Start()
	{
		MainInven.CreateInven(1);
	}

	private void Update()
	{
		if (MainInven.InventoryItems[0] != null)
		{
			ApplyBtn.interactable = true;
		}
		else
		{
			ApplyBtn.interactable = false;
		}
	}

	public void Apply()
	{
		MainInven.DelItem(0);
		int stack = Random.Range(200, 1500);
		InventoryManager.Reward(ItemBase.GetItem(GDEItemKeys.Item_Misc_Gold, stack));
	}
}
