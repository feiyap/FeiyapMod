using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;

public class UI : MonoBehaviour, IDropHandler, IEventSystemHandler
{
	public bool DisableBack;

	public bool ActiveWait;

	public bool OnInven;

	public bool NonUICheck;

	public bool EventUI;

	public bool IgnorPause;

	public bool DontDestroy;

	public bool FadeUp;

	public bool Destoryed;

	public UnityEvent ESCEvent;

	public bool GetThisActive
	{
		get
		{
			if (UIManager.NowActiveUI == this)
			{
				return true;
			}
			return false;
		}
	}

	public bool GetThisActive_NonUI
	{
		get
		{
			if (UIManager.NoneUICheckLIst.Count > 0 && UIManager.NoneUICheckLIst[0] == this)
			{
				return true;
			}
			return false;
		}
	}

	public void DeleteOnly()
	{
		ESCEvent.Invoke();
		if (!DontDestroy)
		{
			SelfDestroy();
		}
	}

	public virtual void InputKeyAction()
	{
	}

	public virtual void Start()
	{
		if (!NonUICheck)
		{
			UIManager.NewUI(this);
		}
	}

	public virtual void Delete()
	{
		DeleteOnly();
	}

	public virtual void SelfDestroy()
	{
		if (!Misc.NullCheck(base.gameObject))
		{
			Object.Destroy(base.gameObject);
		}
	}

	public virtual void OnDestroy()
	{
		Destoryed = true;
		UIManager.UICheck();
		for (int i = 0; i < UIManager.NoneUICheckLIst.Count; i++)
		{
			if (UIManager.NoneUICheckLIst[i] == this)
			{
				UIManager.NoneUICheckLIst.RemoveAt(i);
				i--;
			}
		}
		UIManager.AllUI.Remove(this);
	}

	public void InstantiateInsp()
	{
		UIManager.InstantiateActive(base.gameObject);
	}

	public virtual void EscTigger()
	{
	}

	public virtual void OnDrop(PointerEventData eventData)
	{
		Drop(base.gameObject);
	}

	public static void Drop(GameObject MainOb)
	{
		if (ItemObject.itemBeingDragged == null || (ItemObject.itemBeingDragged == null && !(ItemObject.itemBeingDragged.DragItemData != null) && ItemObject.itemBeingDragged.DragItemData.Item == null) || !(MainOb.GetComponentInChildren<InventoryManager>() != null))
		{
			return;
		}
		ItemSlot[] componentsInChildren = MainOb.GetComponentInChildren<InventoryManager>().GetComponentsInChildren<ItemSlot>();
		for (int i = 0; i < componentsInChildren.Length; i++)
		{
			componentsInChildren[i].OnDrop(null);
			if (ItemObject.itemBeingDragged == null || ItemObject.itemBeingDragged.DragItemData == null || ItemObject.itemBeingDragged.DragItemData.Item == null)
			{
				break;
			}
		}
	}
}
