using UnityEngine;

public class AnvilObject : BaseEventObject
{
	public GameObject WindowOB;

	public AnvilEvent EventWindow;

	public AnvilSave Save
	{
		get
		{
			return MainSaveData as AnvilSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public bool NotSale
	{
		get
		{
			return Save.NotSale;
		}
		set
		{
			Save.NotSale = value;
		}
	}

	public override void Init()
	{
		Save = new AnvilSave();
		base.Init();
	}

	public void WindowOpen()
	{
		EventWindow = UIManager.InstantiateActive(WindowOB).GetComponent<AnvilEvent>();
		EventWindow.Init(MyEventObj, this);
	}
}
