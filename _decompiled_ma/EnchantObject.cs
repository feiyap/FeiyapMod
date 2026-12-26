using UnityEngine;

public class EnchantObject : BaseEventObject
{
	public GameObject WindowOB;

	public EnchantEvent EventWindow;

	public EnchantSave Save
	{
		get
		{
			return MainSaveData as EnchantSave;
		}
		set
		{
			MainSaveData = value;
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

	public override void Init()
	{
		Save = new EnchantSave();
		base.Init();
	}

	public void WindowOpen()
	{
		EventWindow = UIManager.InstantiateActive(WindowOB).GetComponent<EnchantEvent>();
		EventWindow.Init(MyEventObj, this);
	}
}
