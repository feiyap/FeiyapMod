using UnityEngine;

public class InventoryUI : MonoBehaviour
{
	public GameObject InventoryWindow;

	public GameObject SlotsParant;

	private void Start()
	{
		InventoryWindow.SetActive(value: false);
		InventoryWindow.GetComponent<InventoryManager>().InventoryItems = PlayData.TSavedata.Inventory;
	}

	private void Update()
	{
	}

	public void ButtonClick()
	{
		InventoryWindow.SetActive(!InventoryWindow.activeSelf);
	}
}
