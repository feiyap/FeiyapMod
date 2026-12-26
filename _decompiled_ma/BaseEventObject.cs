using UnityEngine;

public class BaseEventObject : MonoBehaviour
{
	public EventObject MyEventObj;

	public BaseEventClass MainSaveData;

	public virtual void Init()
	{
		if (MainSaveData == null)
		{
			MainSaveData = new BaseEventClass();
		}
		if (MyEventObj == null)
		{
			MyEventObj = GetComponent<EventObject>();
		}
		if (MyEventObj.ObjectData != null)
		{
			MainSaveData.EventObjectKey = MyEventObj.ObjectData.Key;
		}
		MyEventObj.MainBaseEventObject = this;
	}
}
