using UnityEngine;

public class Greed : BaseEventObject
{
	public GameObject WindowOB;

	public GreedEventWindow Eventwindow;

	public GreedSave Save
	{
		get
		{
			return MainSaveData as GreedSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public int DestroyPer
	{
		get
		{
			return Save.DestroyPer;
		}
		set
		{
			Save.DestroyPer = value;
		}
	}

	public bool Destroyed
	{
		get
		{
			return Save.Destroyed;
		}
		set
		{
			Save.Destroyed = value;
		}
	}

	public int Fail
	{
		get
		{
			return Save.Fail;
		}
		set
		{
			Save.Fail = value;
		}
	}

	public bool First
	{
		get
		{
			return Save.First;
		}
		set
		{
			Save.First = value;
		}
	}

	public void WindowOpen()
	{
		Eventwindow = UIManager.InstantiateActive(WindowOB).GetComponent<GreedEventWindow>();
		Eventwindow.Init(MyEventObj, this);
	}

	public override void Init()
	{
		Save = new GreedSave();
		base.Init();
	}
}
