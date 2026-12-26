using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryDrop : MonoBehaviour, IDropHandler, IEventSystemHandler
{
	public InventoryManager Manager;

	public void OnDrop(PointerEventData eventData)
	{
		UI.Drop(Manager.gameObject);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}
}
