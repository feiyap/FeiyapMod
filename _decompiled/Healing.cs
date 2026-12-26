using UnityEngine;

public class Healing : BaseEventObject
{
	public GameObject WindowOB;

	public HealingEvent EventWindow;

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

	public HealingSave Save
	{
		get
		{
			return MainSaveData as HealingSave;
		}
		set
		{
			MainSaveData = value;
		}
	}

	public void WindowOpen()
	{
		EventWindow = UIManager.InstantiateActive(WindowOB).GetComponent<HealingEvent>();
		EventWindow.Init(MyEventObj, this);
	}

	private void Start()
	{
	}

	private void Update()
	{
	}

	public override void Init()
	{
		Save = new HealingSave();
		base.Init();
	}
}
