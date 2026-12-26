using UnityEngine;

public class TimeVault : BaseEventObject
{
	public GameObject WindowOB;

	public TimeVaultEvent EventWindow;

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

	public TimeVaultSave Save
	{
		get
		{
			return MainSaveData as TimeVaultSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public void WindowOpen()
	{
		EventWindow = UIManager.InstantiateActive(WindowOB).GetComponent<TimeVaultEvent>();
		EventWindow.Init(MyEventObj, this);
	}

	public override void Init()
	{
		Save = new TimeVaultSave();
		base.Init();
	}
}
