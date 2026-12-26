using System.Collections.Generic;
using GameDataEditor;
using UnityEngine;

public class RandomEventObject : BaseEventObject
{
	public List<string> EventList = new List<string>();

	public Animator RandomEventAni;

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Event()
	{
		if (EventList == null)
		{
			EventList = new List<string>();
		}
		EventList.Clear();
		EventList = FieldEventSelect.GetEventList();
		if (PlayData.TSavedata.Passive_Itembase.Find((ItemBase a) => a != null && a.itemkey == GDEItemKeys.Item_Passive_Sign) != null)
		{
			FieldEventSelect.FieldEventSelectOpen(EventList.Random(RandomClassKey.Event, 3), MyEventObj, base.gameObject);
		}
		else
		{
			FieldEventSelect.FieldEventSelectOpen(EventList.Random(RandomClassKey.Event, 2), MyEventObj, base.gameObject);
		}
		MyEventObj.Useless();
		MyEventObj.Tile.Info.Type.Eventend = false;
	}

	public void TurnToSmoke()
	{
		RandomEventAni.Play("RandomEventSmoke");
		Object.Destroy(base.gameObject, 1f);
	}
}
