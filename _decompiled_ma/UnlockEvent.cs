using GameDataEditor;
using UnityEngine;

public class UnlockEvent : MonoBehaviour
{
	public EventObject MyEventObject;

	public Animator Ani;

	public void Unlock()
	{
		if (PartyInventory.InvenM.FindItem(GDEItemKeys.Item_Misc_Item_Key) >= 1)
		{
			PartyInventory.InvenM.DelItem(GDEItemKeys.Item_Misc_Item_Key, 1);
			Ani.Play("Unlock");
			MyEventObject.Lock = false;
		}
	}
}
