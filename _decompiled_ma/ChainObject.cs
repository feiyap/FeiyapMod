using System.Collections.Generic;
using UnityEngine;

public class ChainObject : MonoBehaviour
{
	public List<EventObject> MainObjectEvent = new List<EventObject>();

	private void Start()
	{
	}

	private void Update()
	{
	}

	public void Init(EventObject Object1, EventObject Object2)
	{
		MainObjectEvent.Add(Object1);
		MainObjectEvent.Add(Object2);
		Object1.MainChain = this;
		Object2.MainChain = this;
		if (PlayData.TSavedata.IsLoaded)
		{
			if (Object1.Monster)
			{
				Object1.MonsterInit();
				StageSystem.instance.MonsterTileEffect(Object1.Tile);
			}
			if (Object2.Monster)
			{
				Object2.MonsterInit();
				StageSystem.instance.MonsterTileEffect(Object2.Tile);
			}
		}
		else
		{
			if (!Object1.Monster)
			{
				Object1.MonsterInit();
				StageSystem.instance.MonsterTileEffect(Object1.Tile);
			}
			if (!Object2.Monster)
			{
				Object2.MonsterInit();
				StageSystem.instance.MonsterTileEffect(Object2.Tile);
			}
		}
	}

	public void UseObject(EventObject Myobject)
	{
		foreach (EventObject item in MainObjectEvent)
		{
			if (item != Myobject)
			{
				item.Useless();
			}
		}
	}
}
